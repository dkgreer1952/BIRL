using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.RegularExpressions;

namespace BIRL.Pages.Configuration
{
    [BindProperties]
    public class DeleteGroupModel : BasePageModel
    {
        public DeleteGroupModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService)
        : base(context, configuration, authorizationService)
        {
        }

        public FilterGroup Group { get; set; }
        public string Ownerid { get; set; }
        public int Groupid { get; set; }
        public void OnGet(string OwnerId, int GroupId)
        {
            Ownerid = OwnerId;
            Groupid = GroupId;

            Group = _context.FilterGroups.Where(g => g.Ownerid == OwnerId && g.Groupid == GroupId).FirstOrDefault();

        }

        public async Task<IActionResult> OnPostAsync()
        {
            Group = await _context.FilterGroups.Where(g => g.Ownerid == Ownerid && g.Groupid == Groupid).FirstOrDefaultAsync();

            if (Group != null )
            {
                _context.FilterGroups.Remove(Group);

                await _context.SaveChangesAsync();
            }

            return RedirectToPage("/ConfirmDatabaseOperation", new { Item = DataItems.Configuration, Action = "Deleted" });
        }
    }
}
