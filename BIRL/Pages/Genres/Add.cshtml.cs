using Oracle.ManagedDataAccess.Client;

namespace BIRL.Pages.Genres;

public class AddModel : BasePageModel
{
    public AddModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService, ILogger<AddModel> logger)
        : base(context, configuration, authorizationService, logger) { }

    [BindProperty(SupportsGet = true)]
    public Genre genre { get; set; }
    public void OnGet()
    {
        _logger.LogInformation("AddGenre opened");

        genre.Ownerid = ConfigOwner;
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        try
        {
            await _context.Genres.AddAsync(genre);

            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            if (ex.GetBaseException() is OracleException exInner)
            {
                if (exInner.Number == 1)
                {
                    ModelState.AddModelError("genre.Genrename", "Genre already exists");
                }
                else
                {
                    ShowError(exInner.Message, exInner.InnerException?.Message);
                }

                _logger.LogError(BIRLEventId.DbUpdateException, exInner, exInner.Message + " Details: {details}", ex.InnerException?.Message);
            }
            else
            {
                ShowError(ex.Message, ex.InnerException?.Message);
                _logger.LogError(BIRLEventId.DbUpdateException, ex, ex.Message + " Details: {details}", ex.InnerException?.Message);
            }

            return Page();
        }

        if (_context.Genres.Where(g => g.Ownerid == genre.Ownerid && g.Genrename == genre.Genrename).FirstOrDefault() is Genre theGenre)
        {
            genre.Genreid = theGenre.Genreid;
        }

        return RedirectToPage("/ConfirmDatabaseOperation", new BCMessage { Item = DataItems.Genre, Action = DataActions.Added, Id = genre.Genreid, Owner = genre.Ownerid, Message = genre.Genrename });
    }

}

