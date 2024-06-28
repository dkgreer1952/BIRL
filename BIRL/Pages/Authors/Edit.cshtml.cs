using BIRL_Lib;
using Oracle.ManagedDataAccess.Client;

namespace BIRL.Pages.Authors;
public class EditModel : BaseAuthorsPageModel
{
    public EditModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService, IOptionsValues options) 
        : base(context, configuration, authorizationService, options) { }
    public async Task<IActionResult> OnGetAsync(int AuthorId, string OwnerId)
    {
        if ((Author = await _context.Authors.FindAsync(AuthorId, OwnerId)) is null)
        {
            ReportError($"Author with id: {AuthorId} was not found!");
            return Page();
        }

        var isAuthorized = await _authorizationService.AuthorizeAsync(
                                        User, Author,
                                        BIRLOperations.Update);
        if (!isAuthorized.Succeeded)
        {
            return RedirectToPage("/Errors/Forbid");
        }

        return Page();
    }

    public async Task<IActionResult> OnPostSave()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        Author.Authorname = StringOps.Process(Author.Authorname);
        Author.Moddate = DateTime.Now;

        try
        {
            _context.Attach(Author).State = EntityState.Modified;

            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException ex)
        {
            ReportError($"Author with id: {Author.Authorid} was deleted by another process.", ex.Message);
            return Page();
        }
        catch (DbUpdateException ex)
        {
            if (ex.GetBaseException() is OracleException exInner)
            {
                if (exInner.Number == 1)
                {
                    ModelState.AddModelError("Author.Authorname", "Author already exists");
                    SetDirty();
                    return Page();
                }
                else
                {
                    ReportError(ex.Message, ex.InnerException.Message);
                }
            }
            else
            {
                ReportError(ex.Message, ex.InnerException.Message);
            }

            return Page();
        }

        return RedirectToPage("/ConfirmDatabaseOperation", new { Item = DataItems.Author, Action = DataActions.Updated });

    }

}



