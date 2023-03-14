using Oracle.ManagedDataAccess.Client;

namespace BIRL.Pages.Configuration;

public static class SortCol
{
    public static readonly string Default = "DEFAULT";
    public static readonly string BookId = "BOOKID";
    public static readonly string Author = "AUTHOR";
    public static readonly string Genre = "GENRE";
    public static readonly string Title = "TITLE";
    public static readonly string Published = "PUBLISHED";
    public static readonly string Lists = "LISTS";
    public static readonly string Hardcover = "HARDCOVER";
    public static readonly string Paperback = "PAPERBACK";
    public static readonly string Kindle = "KINDLE";
    public static readonly string Nook = "NOOK";
    public static readonly string Acquired = "ACQUIRED";
    public static readonly string Read = "READ";
}

public static class SortDir
{
    public static readonly string Asc = "ASC";
    public static readonly string Desc = "DESC";
}

[BindProperties]
public class SortingModel : BasePageModel
{
    public SortingModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService)
        : base(context, configuration, authorizationService)
    {
    }
    public List<Sort> SortList { get; set; }
    public string FormOwner { get; set; }
    public async Task<IActionResult> OnGetAsync()
    {
        //If you're not an Administrator, you can only edit your own sorting values
        FormOwner = User.IsInRole(Constants.AdministratorsRole) ? ConfigOwner : User.Identity.Name.ToUpper();

        var qrySort = from s in _context.Sorts
                      where s.Ownerid.Equals(FormOwner)
                      orderby s.Colorder, s.Sortcol
                      select s;

        SortList = await qrySort.ToListAsync();

        return Page();

    }

    public async Task<IActionResult> OnPostSaveAsync()
    {
        try
        {
            //Update the column sort values

            IQueryable<Sort> qrySort = from s in _context.Sorts
                          where s.Ownerid.Equals(FormOwner)
                          orderby s.Colorder, s.Sortcol
                          select s;


            foreach (var sort in SortList)
            {
                var dbSort = qrySort.Where(s => s.Sortcol == sort.Sortcol).FirstOrDefault();
                if(dbSort != null)
                {
                    dbSort.AscOrder = sort.AscOrder;
                    dbSort.DescOrder = sort.DescOrder;
                }
            }

            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            if (ex.GetBaseException() is OracleException exInner)
            {
                if (exInner.Number == 1)
                {
                    ReportError("This filter description already exists.", exInner.Message);
                }
                else if (exInner.Number == 1407)
                {
                    ReportError("Filter description and query must not be empty.", exInner.Message);
                }
                else
                {
                    ReportError(ex.Message, exInner.Message);
                }
            }
            else
            {
                ReportError(ex.Message, ex.InnerException?.Message);
            }

            return Page();
        }
        catch (Exception ex)
        {
            ReportError(ex.Message, ex.InnerException.Message);

            return Page();
        }

        return RedirectToPage("/ConfirmDatabaseOperation", new { Item = DataItems.Configuration, Action = "Updated" });
    }

}
