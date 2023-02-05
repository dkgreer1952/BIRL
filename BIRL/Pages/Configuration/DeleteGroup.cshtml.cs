using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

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
    }
}
