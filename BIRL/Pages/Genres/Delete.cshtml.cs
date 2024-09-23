namespace BIRL.Pages.Genres;

public class DeleteModel : BasePageModel
{
    public DeleteModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService, IOptionsValues options) 
        : base(context, configuration, authorizationService, options) { }

    [BindProperty(SupportsGet = true)]
    public Genre genre { get; set; }
    public async Task<IActionResult> OnGetAsync(int Genreid, string OwnerId)
    {
        if (Genreid == 0 || string.IsNullOrEmpty(OwnerId))
        {
            ReportError("No genreid or OwnerId name passed");
            return Page();
        }

        if ((genre = await _context.Genres.FindAsync(Genreid, OwnerId)) is null)
        {
            ReportError($"Genre with id: {Genreid} was deleted by another process.");
            return Page();
        }

        var isAuthorized = await _authorizationService.AuthorizeAsync(
                                        User, genre,
                                        BIRLOperations.Delete);
        if (!isAuthorized.Succeeded)
        {
            return RedirectToPage("/Errors/Forbid");
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        string genreName = genre.Genrename;

        if (string.IsNullOrEmpty(genreName) || string.IsNullOrEmpty(genre.Ownerid))
        {
            ReportError("No genre name or OwnerId passed");
            return Page();
        }

        if ((genre = await _context.Genres.FindAsync(genre.Genreid, genre.Ownerid)) is not null)
        {
            _context.Genres.Remove(genre);
            await _context.SaveChangesAsync();
        }
        else
        {
            ReportError($"Genre: {genreName} was deleted by another process.");
            return Page();
        }

        return RedirectToPage("/ConfirmDatabaseOperation", new { Item = DataItems.Genre, Action = DataActions.Deleted, Id = genre.Genreid, Owner = genre.Ownerid, Message = genre.Genrename });
    }

}

