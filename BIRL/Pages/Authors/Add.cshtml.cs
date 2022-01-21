using System.Threading.Tasks;
using Oracle.ManagedDataAccess.Client;
using System.Text.RegularExpressions;

namespace BIRL.Pages.Authors;
public class AddModel : BasePageModel
{
    public AddModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) : base(context, configuration, authorizationService)
    {
    }

    [BindProperty(SupportsGet = true)]
    public Models.Authors Author { get; set; }
    public void OnGet()
    {
    }
    public async Task<IActionResult> OnPostSave()
    {
        Author.Ownerid = ConfigOwner;

        if (!ModelState.IsValid)
        {
            return Page();
        }

        try
        {
            _context.Authors.Add(Author);

            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            if (ex.GetBaseException() is OracleException exInner)
            {
                if (exInner.Number == 1)
                {
                    ReportError("This author name already exists.", exInner.Message);
                }
                else if (exInner.Number == 1400)
                {
                    ReportError("Name must not be empty.", exInner.Message);
                }
                else
                {
                    ReportError(ex.Message, exInner.Message);
                }
            }

            return Page();
        }

        return RedirectToPage("/ConfirmDatabaseOperation", new { Action = "Author Added" });

    }

    public void OnPostDeleteFootnotes()
    {
        Author.Description = Regex.Replace(Author.Description, @"\[(\d)+\]|\[[a-z]\]|\[citation needed\]", string.Empty);
        ModelState["Author.Description"].AttemptedValue = Author.Description; //Allow the TextArea to receive the update
    }
}

