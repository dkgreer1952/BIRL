using System.Threading.Tasks;

namespace BIRL.Pages.Booklists;

public class EditModel : BooklistBasePageModel
{
    public EditModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) : base(context, configuration, authorizationService)
    {
        Mode = "Edit";
    }

    public async Task<IActionResult> OnGetAsync(int Listid, string OwnerId)
    {
        booklist = await _context.Lists.FindAsync(Listid, OwnerId);

        if (booklist == null)
        {
            ReportError($"Booklist with Listid {Listid} not found.");
            return Page();
        }

        var isAuthorized = await AuthorizationService.AuthorizeAsync(
                                        User, booklist,
                                        BIRLOperations.Update);
        if (!isAuthorized.Succeeded)
        {
            return RedirectToPage("/Errors/Forbid");
        }

        return Page();
    }
    public async Task<IActionResult> OnPostAsync()
    {
        var qryLists = from l in _context.Lists
                       where l.Listname.Equals(booklist.Listname) &&
                       !l.Listid.Equals(booklist.Listid) &&
                       l.Ownerid.Equals(booklist.Ownerid)
                       select l;

        if (!ModelState.IsValid)
        {
            return Page();
        }

        if (await qryLists.AnyAsync())
        {
            ModelState.AddModelError("booklist.Listname", "Booklist name already exists");
            SetDirty();
            return Page();
        }

        try
        {
            _context.Attach(booklist).State = EntityState.Modified;

            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException ex)
        {
            ReportError($"Booklist: {booklist.Listname} was deleted by another process.", ex.Message);
            return Page();
        }
        catch (DbUpdateException ex)
        {
            ReportError(ex.Message, ex.InnerException.Message);

            return Page();
        }

        return RedirectToPage("/ConfirmDatabaseOperation", new { Item = "Booklist", Action = "Updated" });

    }
}

