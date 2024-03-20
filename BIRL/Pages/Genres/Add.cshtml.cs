namespace BIRL.Pages.Genres;

public class AddModel : BasePageModel
{
    public AddModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService, IOptionsValues options) 
        : base(context, configuration, authorizationService, options) { }

    [BindProperty(SupportsGet = true)]
    public Genre genre { get; set; }
    public void OnGet()
    {
        genre.Ownerid = ConfigOwner;
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var qryGenres = from g in _context.Genres
                        where g.Genrename.Equals(genre.Genrename) && g.Ownerid.Equals(genre.Ownerid)
                        select g;

        if (await qryGenres.AnyAsync())
        {
            ModelState.AddModelError("genre.Genrename", "Genre already exists");
            SetDirty();

            return Page();
        }

        try
        {
            await _context.Genres.AddAsync(genre);

            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            ReportError(ex.Message, ex.InnerException.Message);

            return Page();
        }

        return RedirectToPage("/ConfirmDatabaseOperation", new { Item = DataItems.Genre, Action = DataActions.Added });
    }

}

