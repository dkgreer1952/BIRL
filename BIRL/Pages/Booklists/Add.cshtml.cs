using System.Threading.Tasks;
using Oracle.ManagedDataAccess.Client;

namespace BIRL.Pages.Booklists;

public class AddModel : BooklistBasePageModel
{
    public AddModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) : base(context, configuration, authorizationService)
    {
        Mode = "Add";
    }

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

        var qryBooklists = from l in _context.Lists
                           where l.Listname.Equals(booklist.Listname) && l.Ownerid.Equals(booklist.Ownerid)
                           select l;

        if (await qryBooklists.AnyAsync())
        {
            ModelState.AddModelError("booklist.Listname", "Booklist name already exists");
            SetDirty();

            return Page();
        }

        try
        {
            await _context.Lists.AddAsync(booklist);

            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            ReportError(ex.Message, ex.InnerException.Message);

            return Page();
        }

        return RedirectToPage("/ConfirmDatabaseOperation", new { Item = "Booklist", Action = "Added" });
    }

}

