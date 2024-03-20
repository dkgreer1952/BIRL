using BIRL_Lib;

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

        return RedirectToPage("/ConfirmDatabaseOperation", new { Item = DataItems.Author, Action = DataActions.Added });

    }

}

