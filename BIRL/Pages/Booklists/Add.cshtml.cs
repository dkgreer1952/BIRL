using System.Threading.Tasks;
using BIRL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Oracle.ManagedDataAccess.Client;

namespace BIRL.Pages.Booklists
{
    public class AddModel : BasePageModel
    {
        public AddModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) : base(context, configuration, authorizationService)
        {
        }

        [BindProperty(SupportsGet = true)]
        public Lists booklist { get; set; }
        public void OnGet()
        {
        }
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            booklist.Ownerid = ConfigOwner;

            try
            {
                _context.Lists.Add(booklist);

                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                if (ex.GetBaseException() is OracleException exInner)
                {
                    if (exInner.Number == 1)
                    {
                        ReportError("This list name already exists.", exInner.Message);
                    }
                    else if (exInner.Number == 12899)
                    {
                        ReportError("Name must not be empty.", exInner.Message);
                    }
                    else
                    {
                        ReportError(ex.Message, exInner.Message);
                    }
                }

                return Page();
            }

            return RedirectToPage("/ConfirmDatabaseOperation", new { Action = "Booklist Added" });
        }

    }
}
