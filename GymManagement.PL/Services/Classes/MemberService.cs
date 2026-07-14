using GymManagement.PL.Services.Interfaces;
using GymManagement.PL.ViewModels;
using GymManagment.DAL.Data.Models;
using GymManagment.DAL.Repositories.Classes;
using GymManagment.DAL.Repositories.Interface;
using GymManagment.DAL.UnitOfWork.Interfaces;
using GymManagement.PL.Cmmon;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.PL.Services.Classes
{
    public class MemberService : IMemberService
    {
        public IUnitOfWork _unitOfWork { get; }
        public IAttachmentService _attachmentService { get; }
        private readonly ILogger<MemberService> _logger;

        public MemberService(IUnitOfWork UnitOfWork , IAttachmentService attachmentService, ILogger<MemberService> logger)
        {
            _unitOfWork = UnitOfWork;
            _attachmentService = attachmentService;
            _logger = logger;
        }


        public async Task<Result> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct)
        {
            //email check
            var emailExist = await _unitOfWork.Repository<Member>().AnyAsync(x => x.Email == model.Email, ct);
            // phone check
            var phoneExist = await _unitOfWork.Repository<Member>().AnyAsync(x => x.Phone == model.Phone, ct);
            if (emailExist || phoneExist)
            {
                var errorMsg = $"Email exists: {emailExist}, Phone exists: {phoneExist}";
                _logger.LogWarning("Member creation failed: {ErrorMessage}", errorMsg);
                return Result.Fail(errorMsg);
            }

            //upload image to server
            var photoPath = await _attachmentService.UploadAsync(model.PhotoFile.OpenReadStream(), model.PhotoFile.FileName, "MembersPhoto");
            if(!photoPath.success || string.IsNullOrEmpty(photoPath.data))
            {
                var errorMsg = photoPath.error ?? "Photo upload failed.";
                _logger.LogWarning("Member creation failed: {ErrorMessage}", errorMsg);
                return Result.Fail(errorMsg);
            }

            //return to member entity
            var member = new Member
            {
                Name = model.Name,
                Email = model.Email,
                Phone = model.Phone,
                Gender = model.Gender,
                DateOfBirth = model.DateOfBirth,
                Address = new Address
                {
                    City = model.City,
                    Street = model.Street,
                    BuildingNumber = model.BuildingNumber,

                },
                HealthRecord = new HealthRecord
                {
                    BloodType = model.HealthRecordViewModel.BloodType,
                    Height = model.HealthRecordViewModel.Height,
                    Weight = model.HealthRecordViewModel.Weight
                }


            };
            member.Photo = photoPath.data;
            _unitOfWork.Repository<Member>().AddAsync(member);
            
            try
            {
                var result = await _unitOfWork.SaveChangesAsync(ct);
                if(result > 0)
                {
                    return Result.Ok();
                }
                
                _logger.LogWarning("Member creation failed: SaveChangesAsync returned 0.");
                //delete  image from server
                await _attachmentService.DeleteAsync(photoPath.data, "MembersPhoto", ct);
                return Result.Fail("Database save returned 0 changes.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception occurred during member creation database save.");
                //delete  image from server
                await _attachmentService.DeleteAsync(photoPath.data, "MembersPhoto", ct);
                return Result.Fail($"Database save exception: {ex.Message}");
            }
        }

        public async Task<IEnumerable<MemberViewModels>> GetAllMemebersAsync(bool tracking = false, CancellationToken ct = default)
        {
            IEnumerable<Member>? members = await _unitOfWork.Repository<Member>().GetAllAsync(tracking, ct);
            if (!members.Any()) return [];

            var memberViewModels = members.Select(m => new MemberViewModels
            {
                Id = m.Id,
                photo = m.Photo,
                Name = m.Name,
                Email = m.Email,
                Phone = m.Phone,
                Gender = m.Gender.ToString()
            });
            return memberViewModels;
        }

        public async Task<MemberViewModels?> GetMemberDetails(int id, CancellationToken ct)
        {
            var member = await _unitOfWork.Repository<Member>().GetByIdAsync(id, ct);
            if (member == null) return null;
            var model = new MemberViewModels
            {
                Id = member.Id,
                photo = member.Photo,
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                Gender = member.Gender.ToString(),
                Address = $"{member.Address.City}-{member.Address.Street}-{member.Address.BuildingNumber}",
                DateOfBirth = member.DateOfBirth.ToString()
            };

            var activeMembership = await _unitOfWork.Repository<MemberShip>().FirstOrDefaultAsync(x => x.MemberId == member.Id && x.EndDate > DateTime.Now, ct: ct);
            if (activeMembership != null)
            {
                var plan = await _unitOfWork.Repository<Plan>().GetByIdAsync(activeMembership.PlanId, ct);
                model.PlanName = plan?.Name;
                model.MemberShipStartDate = activeMembership.CreatedAt.ToString();
                model.MemberShipEndDate = activeMembership.EndDate.ToString();
            }

            return model;



        }

        public async Task<HealthRecordViewModel?> GetMemberHealthRecordAsync(int id, CancellationToken ct)
        {
            var member = await _unitOfWork.Repository<Member>().GetByIdAsync(id, ct);
            if (member == null) return null;
            var healthRecord = await _unitOfWork.Repository<HealthRecord>().FirstOrDefaultAsync(x => x.MemberId == member.Id, ct: ct);
            if (healthRecord == null) return null;
            var healthRecordViewModel = new HealthRecordViewModel
            {
                BloodType = healthRecord.BloodType,
                Height = healthRecord.Height,
                Weight = healthRecord.Weight,
                Note = healthRecord.Note
            };

            return healthRecordViewModel;
        }

        public async Task<MemberToUpdateViewModel?> GetMemberToUpdateAsync(int id, CancellationToken ct)
        {
            var member = await _unitOfWork.Repository<Member>().GetByIdAsync(id, ct);
            if (member == null) return null;
            var model = new MemberToUpdateViewModel
            {

                Name = member.Name,
                Photo = member.Photo,
                Email = member.Email,
                Phone = member.Phone,
                BuildingNumber = member.Address.BuildingNumber,
                City = member.Address.City,
                Street = member.Address.Street

            };
            return model;
        }


        public async Task<int> UpdateMemberAsync(int id, MemberToUpdateViewModel model, CancellationToken ct)
        {
            var member = await _unitOfWork.Repository<Member>().GetByIdAsync(id, ct);
            if (member == null) return 0;


            member.Email = model.Email;
            member.Phone = model.Phone;
            member.Photo = model.Photo;
            member.Address.City = model.City;
            member.Address.Street = model.Street;
            member.Address.BuildingNumber = model.BuildingNumber;
            _unitOfWork.Repository<Member>().UpdateAsync(member);
            var result = await _unitOfWork.SaveChangesAsync(ct);
            return result;
        }

        public async Task<int> DeleteMemberAsync(int id, CancellationToken ct)
        {
            var member = await _unitOfWork.Repository<Member>().GetByIdAsync(id, ct);
            if (member == null) return 0;
            var activeMembership = await _unitOfWork.Repository<Booking>().FirstOrDefaultAsync(x => x.MemberId == member.Id, ct: ct);
            if (activeMembership != null) return 0;


             _unitOfWork.Repository<Member>().DeleteAsync(member);
            var result = await _unitOfWork.SaveChangesAsync(ct);
            return result;
        }
    }
}
