using Oracle.ManagedDataAccess.Client;

namespace BIRL.Pages.Authors;

public class AddModel : BaseAuthorsPageModel
{
    public AddModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService, IOptionsValues options, ILogger<AddModel> logger)
        : base(context, configuration, authorizationService, options, logger) { }
    public void OnGet()
    {
        Author.Ownerid = ConfigOwner;

        _logger.LogInformation("AddAuthor opened");
    }

    public async Task<IActionResult> OnPostSave()
    {

        if (!ModelState.IsValid)
        {
            return Page();
        }

        Author.Authorname = StringOps.Process(Author.Authorname);

        try
        {
            //See if an author with this name already exists to preclude exception

            var existingAuthor = await _context.Authors.AsNoTracking()
                .Where(a => a.Authorname == Author.Authorname && a.Ownerid == Author.Ownerid).FirstOrDefaultAsync();

            if (existingAuthor is not null)
            {
                ModelState.AddModelError("Author.Authorname", "Author already exists");
                return Page();
            }

            await _context.Authors.AddAsync(Author);

            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            if (ex.GetBaseException() is OracleException exInner)
            {
                ShowError(exInner.Message, exInner.InnerException?.Message);
                _logger.LogError(BIRLEventId.DbUpdateException, exInner, exInner.Message + " Details: {details}", exInner.InnerException?.Message);
            }
            else
            {
                ShowError(ex.Message, ex.InnerException?.Message);
                _logger.LogError(BIRLEventId.DbUpdateException, ex, ex.Message + " Details: {details}", ex.InnerException?.Message);
            }

            return Page();
        }

        if (_context.Authors.FirstOrDefault(a => a.Authorname == Author.Authorname && a.Ownerid == Author.Ownerid) is Author author)
        {
            Author.Authorid = author.Authorid; //Fetch the id assigned by the database insert
        }

        return RedirectToPage(ConfirmPage, new BCMessage(DataItems.Author, DataActions.Added, Author.Authorid, Author.Ownerid, Author.Authorname));

    }

}

