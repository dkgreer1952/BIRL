using System.Threading.Tasks;

namespace BIRL.Pages.Genres;

public class EditModel : BasePageModel
{
    public EditModel(Models.BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) : base(context, configuration, authorizationService)
    {
    }

    [BindProperty(SupportsGet = true)]
    public Models.Genre genre { get; set; }
    public async Task<IActionResult> OnGetAsync(int Genreid, string OwnerId)
    {
        if (Genreid == 0 || string.IsNullOrEmpty(OwnerId))
        {
            ReportError("No genreid or OwnerId name passed");
            return Page();
        }

        genre = await _context.Genres.FindAsync(Genreid, OwnerId);

        if (genre == null)
        {
            ReportError($"Genre with id: {Genreid} was deleted by another process.");
            return Page();
        }

        var isAuthorized = await AuthorizationService.AuthorizeAsync(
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
        if (!ModelState.IsValid)
        {
            return Page();
        }

        //Preclude duplicate genre names

        var qryGenres = from g in _context.Genres
                         where g.Genrename.Equals(genre.Genrename) &&
                         !g.Genreid.Equals(genre.Genreid) &&
                         g.Ownerid.Equals(genre.Ownerid)
                         select g;

        if (qryGenres.Any())
        {
            ModelState.AddModelError("genre.Genrename", "Genre already exists");
            SetDirty();
            return Page();
        }

        try
        {
            _context.Attach(genre).State = EntityState.Modified;

            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException ex)
        {
            if (!_context.Genres.Any(g => g.Genreid.Equals(genre.Genreid) && g.Ownerid.Equals(genre.Ownerid)))
            {
                ReportError($"Genre with id: {genre.Genreid} was deleted by another process.", ex.Message);
                return Page();
            }
            else
            {
                throw;
            }
        }
        catch (DbUpdateException ex)
        {
            ReportError(ex.Message, ex.InnerException.Message);

            return Page();
        }

        return RedirectToPage("/ConfirmDatabaseOperation", new { Item = "Genre", Action = "Updated" });
    }
}
