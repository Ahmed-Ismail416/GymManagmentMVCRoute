        using GymManagement.PL.ViewModels;
        using Microsoft.Identity.Client;
        using System;
        using System.Collections.Generic;
        using System.Linq;
        using System.Text;
        using System.Threading.Tasks;

        using GymManagement.PL.Cmmon;

        namespace GymManagement.PL.Services.Interfaces
        {
            public interface IMemberService
            {
                public Task<IEnumerable<MemberViewModels>> GetAllMemebersAsync(bool tracking = false, CancellationToken ct = default);

                public Task<Result> CreateMemberAsync(CreateMemberViewModel model,CancellationToken ct);
                public Task<MemberViewModels?> GetMemberDetails(int id, CancellationToken ct);

                public Task<HealthRecordViewModel?> GetMemberHealthRecordAsync(int id, CancellationToken ct);
                public Task<MemberToUpdateViewModel?> GetMemberToUpdateAsync(int id, CancellationToken ct);

                public Task<int> UpdateMemberAsync(int id, MemberToUpdateViewModel model, CancellationToken ct);

                public Task<int> DeleteMemberAsync(int id, CancellationToken ct);
            }
        }
