namespace BIRL.Pages.Booklists;

public class DeleteModel : BasePageModel
{
    public DeleteModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService, ILogger<DeleteModel> logger)
        : base(context, configuration, authorizationService, logger) { }

    [BindProperty(SupportsGet = true)]
    public List booklist { get; set; }

    public async Task<IActionResult> OnGetAsync(string OwnerId, int Listid)
    {
        if (Listid == 0 || OwnerId == null)
        {
            ShowError("No Booklist or OwnerId name passed");
            return Page();
        }

        if ((booklist = await _context.Lists.FindAsync(Listid, OwnerId)) is null)
        {
            ShowError($"Booklist with Listid: {Listid} was deleted by another process.");
            return Page();
        }

        var isAuthorized = await _authorizationService.AuthorizeAsync(
                                                    User, booklist,
                                                    BIRLOperations.Delete);
        if (!isAuthorized.Succeeded)
        {
            return StatusCode(StatusCodes.Status403Forbidden);
        }

        return Page();
    }
    public async Task<IActionResult> OnPostAsync()
    {
        try
        {
            booklist = await _context.Lists.FindAsync(booklist.Listid, booklist.Ownerid);

            _context.Lists.Remove(booklist);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException exConcurrency)
        {
            ShowError($"Booklist with Id: {booklist.Listid} already deleted");
            _logger.LogError(BIRLEventId.DbUpdateConcurrencyException, exConcurrency, exConcurrency.Message + " Details: {details}", exConcurrency.InnerException?.Message);
            return Page();
        }
        catch (Exception ex)
        {
            ShowError(ex.Message, ex.InnerException?.Message);
            _logger.LogError(ex, ex.Message + " Details: {details}", ex.InnerException?.Message);
            return Page();
        }

        return RedirectToPage("/ConfirmDatabaseOperation", new BCMessage { Item = DataItems.Booklist, Action = DataActions.Deleted, Id = booklist.Listid, Owner = booklist.Ownerid, Message = booklist.Listname });
    }
}

