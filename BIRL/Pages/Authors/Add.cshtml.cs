using System.Threading.Tasks;

namespace BIRL.Pages.Authors;
public class AddModel : AddEditBasePageModel
{
    public AddModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) : base(context, configuration, authorizationService)
    {
        Mode = "Add";
    }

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

        var qryAuthors = from a in _context.Authors
                         where a.Authorname.Equals(Author.Authorname) && 
                         a.Ownerid.Equals(Author.Ownerid)
                         select a;

        if (await qryAuthors.AnyAsync())
        {
            ModelState.AddModelError("Author.Authorname", "Author already exists");
            SetDirty();

            return Page();
        }

        try
        {
            await _context.Authors.AddAsync(Author);

            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            ReportError(ex.Message, ex.InnerException.Message);

            return Page();
        }

        return RedirectToPage("/ConfirmDatabaseOperation", new { Item = "Author", Action = "Added" });

    }

}

