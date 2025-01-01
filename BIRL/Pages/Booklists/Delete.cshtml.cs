namespace BIRL.Pages.Booklists;

public class DeleteModel : BasePageModel
{
    public DeleteModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService)
        : base(context, configuration, authorizationService) { }

    [BindProperty(SupportsGet = true)]
    public List booklist { get; set; }

    public async Task<IActionResult> OnGetAsync(string OwnerId, int Listid)
    {
        if (Listid == 0 || OwnerId == null)
        {
            ReportError("No Booklist or OwnerId name passed");
            return Page();
        }

        if ((booklist = await _context.Lists.FindAsync(Listid, OwnerId)) is null)
        {
            ReportError($"Booklist with Listid: {Listid} was deleted by another process.");
            return Page();
        }

        var isAuthorized = await _authorizationService.AuthorizeAsync(
                                                    User, booklist,
                                                    BIRLOperations.Delete);
        if (!isAuthorized.Succeeded)
        {
            return RedirectToPage("/Errors/Forbid");
        }

        return Page();
    }
    public async Task<IActionResult> OnPostAsync()
    {
        try
        {
            _context.Lists.Remove(booklist);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException exConcurrency)
        {
            ReportError($"Booklist with Id: {booklist.Listid} already deleted", typeof(DeleteModel).ToString(),
                BIRLEventId.DbUpdateConcurrencyException, exConcurrency, exConcurrency.Message);
            return Page();
        }
        catch (Exception ex)
        {
            ReportError(ex.Message, typeof(DeleteModel).ToString(), BIRLEventId.None, ex, ex.StackTrace);
            return Page();
        }

        return RedirectToPage("/ConfirmDatabaseOperation", new { Item = DataItems.Booklist, Action = DataActions.Deleted, Id = booklist.Listid, Owner = booklist.Ownerid, Message = booklist.Listname });
    }
}

