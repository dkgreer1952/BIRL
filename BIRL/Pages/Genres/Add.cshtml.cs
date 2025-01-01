using Oracle.ManagedDataAccess.Client;

namespace BIRL.Pages.Genres;

public class AddModel : BasePageModel
{
    public AddModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService)
        : base(context, configuration, authorizationService) { }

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
                    ReportError(exInner.Message, typeof(AddModel).ToString(), BIRLEventId.DbUpdateException,
                       exInner, exInner.StackTrace);
                }
            }
            else
            {
                ReportError(ex.Message, typeof(AddModel).ToString(), BIRLEventId.DbUpdateException,
                   ex, ex.StackTrace);
            }

            return Page();
        }

        if (_context.Genres.Where(g => g.Ownerid == genre.Ownerid && g.Genrename == genre.Genrename).FirstOrDefault() is Genre theGenre)
        {
            genre.Genreid = theGenre.Genreid;
        }

        return RedirectToPage("/ConfirmDatabaseOperation", new { Item = DataItems.Genre, Action = DataActions.Added, Id = genre.Genreid, Owner = genre.Ownerid, Message = genre.Genrename });
    }

}

