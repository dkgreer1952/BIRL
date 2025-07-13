using Oracle.ManagedDataAccess.Client;

namespace BIRL.Pages.Authors;
public class AddModel : BaseAuthorsPageModel
{
    public AddModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService, ILogger<AddModel> logger)
        : base(context, configuration, authorizationService, logger) { }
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
            await _context.Authors.AddAsync(Author);

            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            if (ex.GetBaseException() is OracleException exInner)
            {
                if (exInner.Number == 1)
                {
                    ModelState.AddModelError("Author.Authorname", "Author already exists");
                }
                else
                {
                    ShowError(exInner.Message, exInner.InnerException?.Message);
                }

                _logger.LogError(BIRLEventId.DbUpdateException, exInner, exInner.Message + " Details: {details}", exInner.InnerException?.Message);

            }
            else
            {
                ShowError(ex.Message, ex.InnerException?.Message);
                _logger.LogError(BIRLEventId.DbUpdateException, ex, ex.Message + " Details: {details}", ex.InnerException?.Message);
            }

            return Page();
        }

        if (_context.Authors.Where(a => a.Authorname == Author.Authorname && a.Ownerid == Author.Ownerid).FirstOrDefault() is Author author)
        {
            Author.Authorid = author.Authorid; //Fetch the id assigned by the database insert
        }

        return RedirectToPage("/ConfirmDatabaseOperation", new BCMessage { Item = DataItems.Author, Action = DataActions.Added, Id = Author.Authorid, Owner = Author.Ownerid, Message = Author.Authorname });

    }

}

