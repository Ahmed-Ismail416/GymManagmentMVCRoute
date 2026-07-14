using GymManagement.PL.Services.Interfaces;
using GymManagement.PL.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace GymManagment.BLL.Controllers
{
    [Authorize(Roles = "Admin")]
    public class MemberController : Controller
    {
        //Get /member/index
        //Get : List All Members
        public MemberController(IMemberService memberService, IAttachmentService attachmentService)
        {
            _memberService = memberService;
            _attachmentService = attachmentService;
        }

        public IMemberService _memberService { get; }
        public IAttachmentService _attachmentService { get; }

        public async Task< IActionResult> index()
        {
            var members = await  _memberService.GetAllMemebersAsync();
            return View(members);
        }

        #region Health Record
        //Get: member/healthrecord/{id}
        //member record
        [HttpGet]
        public async Task<IActionResult> HealthRecordDetails(int id, CancellationToken ct)
        {
            var exist = await _memberService.GetMemberHealthRecordAsync(id, ct);
            if (exist == null)
            {
                TempData["Error"] = "Member Not Found";
                return RedirectToAction(nameof(index));
            }
            return View(exist);
        }

        #endregion

        #region Update Member
        [HttpGet]
        public async Task<IActionResult?> EditMember (int id , CancellationToken ct)
        {
            var memberToUpdate = await _memberService.GetMemberToUpdateAsync(id, ct);
            if(memberToUpdate == null)
            {
                TempData["Error"] = "Member Not Found";
                return RedirectToAction(nameof(index));
            }
            return View(memberToUpdate);
                                                                                                                                                                                                                                                                                                                                                                                                                         
        }
        [HttpPost]
        public async Task<IActionResult> EditMember([FromRoute] int id, MemberToUpdateViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _memberService.UpdateMemberAsync(id ,model, ct);
            if (result > 0)
                TempData["Success"] = "Member Updated Successfully";
            else
                TempData["Error"] = "Member Update Failed";
            return RedirectToAction(nameof(index));
        }

        #endregion

        #region Member Details
        //Get /member/details/{id}
        //Get : Member Details

        public async Task<IActionResult> MemberDetails(int id , CancellationToken ct)
        {
            var member = await _memberService.GetMemberDetails(id ,ct);
            if(member == null)
            {
                TempData["Error"] = "Member Not Found";
                return RedirectToAction(nameof(index));
            }
            return View(member);
        }


        #endregion

        #region Create
        //Get /member/create
        //Get : Create Member
        [HttpGet]
        public IActionResult Create() => View();
        [HttpPost]
        public async Task<IActionResult> CreateMember(CreateMemberViewModel model, CancellationToken ct)
        {
            if(!ModelState.IsValid)
                return View(nameof(Create),model);

            var result = await _memberService.CreateMemberAsync(model, ct);
            if (result.success)
                TempData["Success"] = "Member Created Successfully";
            else
                TempData["Error"] = $"Member Creation Failed: {result.error}";
            return RedirectToAction(nameof(index)); 


        }
        #endregion

        #region Get Member Photo
        [HttpGet]
        public async Task<IActionResult> Picture(int id, CancellationToken ct)
        {
            var member = await _memberService.GetMemberDetails(id,ct);
            if (member == null || string.IsNullOrWhiteSpace(member.photo))
                return NotFound();

            var result = _attachmentService.GetFile(member.photo, "MembersPhoto");
            if (result == null) return NotFound();
            return File(result.Value.stream, result.Value.contentType);
        }
        #endregion

        #region Delete
        [HttpGet]
        public async Task<IActionResult> DeleteMemberConfirmation([FromRoute] int id, CancellationToken ct)
        {
            var member = await _memberService.GetMemberDetails(id, ct);
            if (member == null)
            {
                TempData["Error"] = "Member Not Found";
                return RedirectToAction(nameof(index));
            }
       
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed([FromRoute] int id, CancellationToken ct)
        {
            var result = await _memberService.DeleteMemberAsync(id, ct);
            if (result > 0)
                TempData["Success"] = "Member Deleted Successfully";
            else
                TempData["Error"] = "Member Deletion Failed";
            return RedirectToAction(nameof(index));
        }

        #endregion
    }
}
