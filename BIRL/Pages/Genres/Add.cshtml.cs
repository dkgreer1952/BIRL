using System.Threading.Tasks;

namespace BIRL.Pages.Genres;

public class AddModel : BasePageModel
{
    public AddModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) : base(context, configuration, authorizationService)
    {
    }

    [BindProperty(SupportsGet = true)]
    public Genre genre { get; set; }
    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        genre.Ownerid = ConfigOwner;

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

        return RedirectToPage("/ConfirmDatabaseOperation", new { Item = "Genre", Action = "Added" });
    }

}

