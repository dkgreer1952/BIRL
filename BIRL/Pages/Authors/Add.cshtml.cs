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
                }
                else
                {
                    ReportError(ex.Message, exInner.Message);
                }
            }
            else
            {
                ReportError(ex.Message, ex.InnerException.Message);
            }

            return Page();
        }

        if(_context.Authors.Where(a => a.Authorname == Author.Authorname && a.Ownerid == Author.Ownerid).FirstOrDefault() is Author author)
        {
            Author.Authorid = author.Authorid; //Fetch the id assigned by the database insert
        }

        return RedirectToPage("/ConfirmDatabaseOperation", new { Item = DataItems.Author, Action = DataActions.Added, Id = Author.Authorid, Owner = Author.Ownerid, Message = Author.Authorname });

    }

}

