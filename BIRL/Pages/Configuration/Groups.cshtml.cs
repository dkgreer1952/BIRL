using BIRL.Pages.Books;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BIRL.Pages.Configuration
{
    public class GroupsModel : BasePageModel
    {
        public GroupsModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService)
        : base(context, configuration, authorizationService)
        {
        }

        public List<FilterGroup> FilterGroups { get; set; }
        public string FormOwner { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            FormOwner = ConfigOwner;

            var qryFilter = from s in _context.Birlconfigs
                          where s.Ownerid.Equals(FormOwner)
                          && s.Configcategory.Equals("FILTER")
                          orderby s.ConfigKey
                          select s;

            var configRec = qryFilter.AsNoTracking().FirstOrDefault();

            var isAuthorized = await AuthorizationService.AuthorizeAsync(
                                            User, configRec,
                                            BIRLOperations.Update);
            if (!isAuthorized.Succeeded)
            {
                return RedirectToPage("/Errors/Forbid",
                    new
                    {
                        Message = "Set Data Owner to your ID before attempting to access Configuration"
                    });
            }

            IQueryable<FilterGroup> qryFilterGroups = from g in _context.FilterGroups
                                                      where g.Ownerid.Equals(FormOwner)
                                                      orderby g.SortOrder
                                                      select g;

            FilterGroups = qryFilterGroups.ToList();

            return Page();
        }
    }
}
