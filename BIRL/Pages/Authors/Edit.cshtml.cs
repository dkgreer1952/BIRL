using Oracle.ManagedDataAccess.Client;

namespace BIRL.Pages.Authors;
public class EditModel : BaseAuthorsPageModel
{
    public EditModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService)
        : base(context, configuration, authorizationService) { }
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
            ReportError($"Author with id: {Author.Authorid} was deleted by another process.",
                typeof(EditModel).ToString(), BIRLEventId.DbUpdateConcurrencyException, ex, ex.Message);
            return Page();
        }
        catch (DbUpdateException ex)
        {
            if (ex.GetBaseException() is OracleException exInner)
            {
                if (exInner.Number == 1)
                {
                    ModelState.AddModelError("Author.Authorname", "Author already exists");
                }
                else
                {
                    ReportError(exInner.Message, typeof(EditModel).ToString(), BIRLEventId.DbUpdateException, exInner, exInner.StackTrace);
                }
            }
            else
            {
                ReportError(ex.Message, typeof(EditModel).ToString(), BIRLEventId.DbUpdateException, ex, ex.StackTrace);
            }

            return Page();
        }

        return RedirectToPage("/ConfirmDatabaseOperation", new { Item = DataItems.Author, Action = DataActions.Updated, Id = Author.Authorid, Owner = Author.Ownerid, Message = Author.Authorname });

    }

}



