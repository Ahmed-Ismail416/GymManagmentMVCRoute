using GymManagement.PL.Services.Interfaces;
using GymManagement.PL.ViewModels;
using GymManagment.DAL.UnitOfWork.Interfaces;
using GymManagment.DAL.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using GymManagment.DAL.Data.Enums;
using GymManagement.PL.Cmmon;

namespace GymManagement.PL.Services.Classes
{
    public class SessionService : ISessionService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public SessionService(IUnitOfWork unitOfWork , IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<Result> CreateSessionAsync(CreateSessionViewModel model, CancellationToken ct = default)
        {
            if(model.EndDate <= model.StartDate) return Result.Validation("End date must be greater than start date");
            if(model.StartDate <= DateTime.Now) return Result.Validation("Start date must be greater than current date");
            if(model.Capacity <=1 || model.Capacity > 30 ) return Result.Validation("Capacity must be between 2 and 30");
           
            
            var traineExist = await _unitOfWork.Repository<Trainer>().GetByIdAsync(model.TrainerId, ct);
            if(traineExist == null) return Result.NotFound("Trainer not found");
            var categoryExist = await _unitOfWork.Repository<Category>().GetByIdAsync(model.CategoryId, ct);
            if (categoryExist == null) return Result.NotFound("Category not found");


            var isValid = Enum.TryParse<Specialty>(categoryExist.CategoryName, out var specialty);
            if(!isValid || traineExist.Specialty != specialty) return Result.Validation("Trainer is not specialized in this category");


            var session = _mapper.Map<CreateSessionViewModel, Session>(model);
            _unitOfWork.SessionRepo.AddAsync(session);
            var result = await _unitOfWork.SaveChangesAsync(ct);
            return result > 0 ? Result.Ok() : Result.Fail("Failed to create session");
        }

        public async Task<IEnumerable<SessionViewModel>?> GetAllSessionsAsync( CancellationToken ct = default)
        {
            var sessions = await _unitOfWork.SessionRepo.GetAllSessionsWithTrainerAndCategoryAsync( ct);
            if (sessions == null || !sessions.Any()) return null;

           var result = sessions.Select(s => _mapper.Map<Session, SessionViewModel>(s));
            foreach (var session in result)
            {
                session.AvailableSlots = session.Capacity - await _unitOfWork.SessionRepo.GetSessionBookingsCountAsync(session.Id);
            }
            return result;
        }

        public async Task<IEnumerable<CategorySelectViewModel>> GetCategoriesForDropDownAsync(CancellationToken ct = default)
        {
            var result = await  _unitOfWork.Repository<Category>().GetAllAsync(ct:ct);
            return _mapper.Map<IEnumerable<CategorySelectViewModel>>(result);
        }

        public async Task<Result<SessionDetailsViewModel?>> GetSessionDetailsAsync(int id, CancellationToken ct = default)
        {
            var session = await _unitOfWork.SessionRepo.GetSessionWithTrainerAndCategoryAsync(id, ct);
            if (session == null) return Result<SessionDetailsViewModel?>.NotFound("Session not found");
            else
            { 
                var result =  _mapper.Map<Session, SessionDetailsViewModel>(session);
                result.BookedSlots = session.Capacity -  await _unitOfWork.SessionRepo.GetSessionBookingsCountAsync(id);
                return Result<SessionDetailsViewModel?>.Ok(result);
            }
        }

        public async Task<Result<UpdateSessionViewModel>> GetSessionToUpdate(int id, CancellationToken ct = default)
        {
            var session = await _unitOfWork.SessionRepo.GetSessionWithTrainerAndCategoryAsync(id, ct);
            if (session == null) return Result<UpdateSessionViewModel>.NotFound("Session not found");

            if (session.StartDate <= DateTime.Now)
                return Result<UpdateSessionViewModel>.Validation("You can't update a session that has already started");

            return Result<UpdateSessionViewModel>.Ok(_mapper.Map<UpdateSessionViewModel>(session));
        }

        public async Task<IEnumerable<TrainerSelectViewModel>> GetTrainerForDropDownAsync(CancellationToken ct = default)
        {
            var result = await _unitOfWork.Repository<Trainer>().GetAllAsync(ct: ct);
            return _mapper.Map<IEnumerable<TrainerSelectViewModel>>(result);
        }

        public async Task<Result> UpdateSessionAsync(int id, UpdateSessionViewModel model, CancellationToken ct = default)
        {
            var session = await _unitOfWork.Repository<Session>().GetByIdAsync(id, ct);
            if (session == null) return Result.NotFound("Session not found");

            // 1. Cannot edit Ongoing or Completed session
            if (session.StartDate <= DateTime.Now)
            {
                return Result.Validation("Cannot edit an Ongoing or Completed session — only Upcoming sessions are mutable");
            }

            // 2. Start < End
            if (model.EndDate <= model.StartDate)
            {
                return Result.Validation("End date must be greater than start date");
            }

            // 3. Start must be in the future
            if (model.StartDate <= DateTime.Now)
            {
                return Result.Validation("Start date must be greater than current date");
            }

            // 4. Trainer specialty must match Category
            var trainer = await _unitOfWork.Repository<Trainer>().GetByIdAsync(model.TrainerId, ct);
            if (trainer == null) return Result.NotFound("Trainer not found");

            var category = await _unitOfWork.Repository<Category>().GetByIdAsync(session.CategoryId, ct);
            if (category == null) return Result.NotFound("Category not found");

            var isValid = Enum.TryParse<Specialty>(category.CategoryName, out var specialty);
            if (!isValid || trainer.Specialty != specialty)
            {
                return Result.Validation("Trainer is not specialized in this category");
            }

            // 5. Trainer double-booking check
            var isTrainerDoubleBooked = await _unitOfWork.Repository<Session>().AnyAsync(s =>
                s.TrainerId == model.TrainerId &&
                s.Id != id &&
                s.StartDate < model.EndDate &&
                s.EndDate > model.StartDate,
                ct);

            if (isTrainerDoubleBooked)
            {
                return Result.Validation("Trainer is double-booked during this time slot.");
            }

            session.TrainerId = model.TrainerId;
            session.Description = model.Description;
            session.StartDate = model.StartDate;
            session.EndDate = model.EndDate;
            session.UpdatedAt = DateTime.Now;

             _unitOfWork.Repository<Session>().UpdateAsync(session);
            return Result.Ok();
        }

        public async Task<Result> DeleteSessionAsync(int id, CancellationToken ct = default)
        {
            var session = await _unitOfWork.Repository<Session>().GetByIdAsync(id, ct);
            if (session == null) return Result.NotFound("Session not found");

            var isOngoing = session.StartDate <= DateTime.Now && session.EndDate >= DateTime.Now;
            if (isOngoing)
            {
                return Result.Validation("Cannot delete an Ongoing session — members are training right now");
            }
            var BookedCount = await _unitOfWork.SessionRepo.GetSessionBookingsCountAsync(id);
            if(BookedCount > 0 )
                return Result.Fail("Cannot delete a session that has bookings. Please cancel all bookings first."); 

            _unitOfWork.Repository<Session>().DeleteAsync(session);
            return Result.Ok();
        }
    }
}
