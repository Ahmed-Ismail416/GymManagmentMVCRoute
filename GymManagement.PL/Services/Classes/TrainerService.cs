using AutoMapper;
using GymManagement.PL.Services.Interfaces;
using GymManagement.PL.ViewModels;
using GymManagment.DAL.Data.Enums;
using GymManagment.DAL.Data.Models;
using GymManagment.DAL.Repositories.Interface;
using GymManagment.DAL.UnitOfWork.Interfaces;
using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace GymManagement.PL.Services.Classes
{
    public class TrainerService : ITrainerService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public TrainerService(IUnitOfWork unitOfWork,IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(bool tracking = false, CancellationToken ct = default)
        {
            var trainers = await _unitOfWork.Repository<Trainer>().GetAllAsync(tracking, ct);
            if (!trainers.Any()) return [];

            return trainers.Select(t => new TrainerViewModel
            {
                Id = t.Id,
                Name = t.Name,
                Email = t.Email,
                Phone = t.Phone,
                Specialization = GetSpecialtyDisplayName(t.Specialty),
                Gender = t.Gender.ToString(),
                DateOfBirth = t.DateOfBirth.ToString(),
                BuildingNumber = t.Address.BuildingNumber,
                Street = t.Address.Street,
                City = t.Address.City,
                Address = $"{t.Address.BuildingNumber} {t.Address.Street}, {t.Address.City}"
            });
        }

        public async Task<bool> CreateTrainerAsync(CreateTrainerViewModel model, CancellationToken ct)
        {
            // uniqueness checked across trainers
            var emailExist = await _unitOfWork.Repository<Trainer>().AnyAsync(x => x.Email == model.Email, ct);
            var phoneExist = await _unitOfWork.Repository<Trainer>().AnyAsync(x => x.Phone == model.Phone, ct);

            if (emailExist || phoneExist)
            {
                return false;
            }

            var trainer = new Trainer
            {
                Name = model.Name,
                Email = model.Email,
                Phone = model.Phone,
                Gender = model.Gender,
                DateOfBirth = model.DateOfBirth,
                Specialty = model.Specialty,
                Address = new Address
                {
                    BuildingNumber = model.BuildingNumber,
                    Street = model.Street,
                    City = model.City
                }
            };

            _unitOfWork.Repository<Trainer>().AddAsync(trainer);
            var result = await _unitOfWork.SaveChangesAsync(ct);
            return result > 0;
        }

        public async Task<TrainerViewModel?> GetTrainerDetailsAsync(int id, CancellationToken ct)
        {
            var trainer = await _unitOfWork.Repository<Trainer>().GetByIdAsync(id, ct);
            if (trainer == null) return null;

            return new TrainerViewModel
            {
                Id = trainer.Id,
                Name = trainer.Name,
                Email = trainer.Email,
                Phone = trainer.Phone,
                Specialization = GetSpecialtyDisplayName(trainer.Specialty),
                Gender = trainer.Gender.ToString(),
                DateOfBirth = trainer.DateOfBirth.ToString(),
                BuildingNumber = trainer.Address.BuildingNumber,
                Street = trainer.Address.Street,
                City = trainer.Address.City,
                Address = $"{trainer.Address.BuildingNumber} {trainer.Address.Street}, {trainer.Address.City}"
            };
        }

        public async Task<TrainerToUpdateViewModel?> GetTrainerToUpdateAsync(int id, CancellationToken ct)
        {
            var trainer = await _unitOfWork.Repository<Trainer>().GetByIdAsync(id, ct);
            if (trainer == null) return null;

            return new TrainerToUpdateViewModel
            {
                Name = trainer.Name,
                DateOfBirth = trainer.DateOfBirth,
                Gender = trainer.Gender,
                Email = trainer.Email,
                Phone = trainer.Phone,
                BuildingNumber = trainer.Address.BuildingNumber,
                Street = trainer.Address.Street,
                City = trainer.Address.City,
                Specialty = trainer.Specialty
            };
        }

        public async Task<int> UpdateTrainerAsync(int id, TrainerToUpdateViewModel model, CancellationToken ct)
        {
            var trainer = await _unitOfWork.Repository<Trainer>().GetByIdAsync(id, ct);
            if (trainer == null) return 0;

            var emailExist = await _unitOfWork.Repository<Trainer>().AnyAsync(x => x.Email == model.Email && x.Id != id, ct);
            var phoneExist = await _unitOfWork.Repository<Trainer>().AnyAsync(x => x.Phone == model.Phone && x.Id != id, ct);

            if (emailExist || phoneExist)
            {
                return -1; // Uniqueness validation failure
            }

            trainer.Email = model.Email;
            trainer.Phone = model.Phone;
            trainer.Address.BuildingNumber = model.BuildingNumber;
            trainer.Address.Street = model.Street;
            trainer.Address.City = model.City;
            trainer.Specialty = model.Specialty;

            _unitOfWork.Repository<Trainer>().UpdateAsync(trainer);
            return await _unitOfWork.SaveChangesAsync(ct);
        }

        public async Task<int> DeleteTrainerAsync(int id, CancellationToken ct)
        {
            var trainer = await _unitOfWork.Repository<Trainer>().GetByIdAsync(id, ct);
            if (trainer == null) return 0;

            if (await HasActiveSessionsAsync(id, ct))
            {
                return -2; // Cannot delete, has active sessions
            }

            _unitOfWork.Repository<Trainer>().DeleteAsync(trainer);
            return await _unitOfWork.SaveChangesAsync(ct);
        }

        public async Task<bool> IsEmailUniqueAsync(string email, int? excludeId, CancellationToken ct)
        {
            if (excludeId.HasValue)
                return !await _unitOfWork.Repository<Trainer>().AnyAsync(x => x.Email == email && x.Id != excludeId.Value, ct);
            return !await _unitOfWork.Repository<Trainer>().AnyAsync(x => x.Email == email, ct);
        }

        public async Task<bool> IsPhoneUniqueAsync(string phone, int? excludeId, CancellationToken ct)
        {
            if (excludeId.HasValue)
                return !await _unitOfWork.Repository<Trainer>().AnyAsync(x => x.Phone == phone && x.Id != excludeId.Value, ct);
            return !await _unitOfWork.Repository<Trainer>().AnyAsync(x => x.Phone == phone, ct);
        }

        public async Task<bool> HasActiveSessionsAsync(int id, CancellationToken ct)
        {
            return await _unitOfWork.Repository<Session>().AnyAsync(s => s.TrainerId == id && s.EndDate > DateTime.Now, ct);
        }

        private static string GetSpecialtyDisplayName(Specialty specialty)
        {
            return specialty switch
            {
                Specialty.GeneralFitness => "General Fitness",
                Specialty.Yoga => "Yoga",
                Specialty.Boxing => "Boxing",
                Specialty.CrossFit => "CrossFit",
                _ => specialty.ToString()
            };
        }

    
    }
}
