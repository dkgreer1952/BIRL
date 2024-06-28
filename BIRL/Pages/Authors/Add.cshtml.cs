using BIRL_Lib;
using Oracle.ManagedDataAccess.Client;

namespace BIRL.Pages.Authors;
public class AddModel : BaseAuthorsPageModel
{
    public AddModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService, IOptionsValues options) 
        : base(context, configuration, authorizationService, options) { }
    public void OnGet()
    {
        Author.Ownerid = ConfigOwner;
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
                    SetDirty();
                    return Page();
                }
                else
                {
                    ReportError(ex.Message, ex.InnerException.Message);
                }
            }
            else
            {
                ReportError(ex.Message, ex.InnerException.Message);
            }

            return Page();
        }

        return RedirectToPage("/ConfirmDatabaseOperation", new { Item = DataItems.Author, Action = DataActions.Added });

    }

}

