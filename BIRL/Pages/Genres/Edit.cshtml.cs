using Oracle.ManagedDataAccess.Client;

namespace BIRL.Pages.Genres;

public class EditModel : BasePageModel
{
    public EditModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService)
        : base(context, configuration, authorizationService) { }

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
                                        BIRLOperations.Update);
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

        genre.Moddate = DateTime.Now;

        try
        {
            _context.Attach(genre).State = EntityState.Modified;

            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException ex)
        {
            ReportError($"Genre with id: {genre.Genreid} was deleted by another process.", typeof(EditModel).ToString(),
               BIRLEventId.DbUpdateConcurrencyException, ex, ex.Message);
            return Page();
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
                    ReportError(exInner.Message, typeof(EditModel).ToString(), BIRLEventId.DbUpdateException,
                       exInner, exInner.StackTrace);
                }
            }
            else
            {
                ReportError(ex.Message, typeof(EditModel).ToString(), BIRLEventId.DbUpdateException,
                   ex, ex.StackTrace);
            }

            return Page();
        }

        return RedirectToPage("/ConfirmDatabaseOperation", new { Item = DataItems.Genre, Action = DataActions.Updated, Id = genre.Genreid, Owner = genre.Ownerid, Message = genre.Genrename });
    }
}
