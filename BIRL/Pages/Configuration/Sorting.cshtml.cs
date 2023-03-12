using Oracle.ManagedDataAccess.Client;

namespace BIRL.Pages.Configuration;
public class ColumnSort
{
    public string ColumnName { get; set; }
    public string AscSort { get; set; }
    public string DescSort { get; set; }
}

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
    private readonly string[] Cols =
    {
        SortCol.Default,
        SortCol.BookId,
        SortCol.Author,
        SortCol.Genre,
        SortCol.Title,
        SortCol.Published,
        SortCol.Lists,
        SortCol.Hardcover,
        SortCol.Paperback,
        SortCol.Kindle,
        SortCol.Nook,
        SortCol.Acquired,
        SortCol.Read
    };

    public SortingModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService)
        : base(context, configuration, authorizationService)
    {
    }
    public List<ColumnSort> SortList { get; set; }
    public string FormOwner { get; set; }
    public async Task<IActionResult> OnGetAsync()
    {
        //If you're not an Administrator, you can only edit your own sorting values
        FormOwner = User.IsInRole(Constants.AdministratorsRole) ? ConfigOwner : User.Identity.Name.ToUpper();

        var qrySort = from s in _context.Sorts
                      where s.Ownerid.Equals(FormOwner)
                      orderby s.Sortcol , s.Sortdir
                      select s;

        var sorts = await qrySort.ToListAsync();

        SortList = new();

        foreach (var col in Cols)
        {
            SortList.Add(new ColumnSort
            {
                ColumnName = col,
                AscSort = sorts.Where(s => s.Sortdir.Equals(SortDir.Asc) && s.Sortcol.Equals(col)).First().Orderby,
                DescSort = sorts.Where(s => s.Sortdir.Equals(SortDir.Desc) && s.Sortcol.Equals(col)).First().Orderby
            });
        }

        return Page();

    }

    public async Task<IActionResult> OnPostSaveAsync()
    {
        try
        {
            //Update the column sort values

            var qrySort = from s in _context.Sorts
                          where s.Ownerid.Equals(FormOwner)
                          orderby s.Sortcol, s.Sortdir
                          select s;


            foreach (var col in Cols)
            {
                var query = SortList.Find(a => a.ColumnName.Equals(col));

                var qryCol = qrySort.Where(c => c.Sortcol.Equals(col) && c.Sortdir.Equals(SortDir.Asc));
                qryCol.First().Orderby = query.AscSort;

                qryCol = qrySort.Where(c => c.Sortcol.Equals(col) && c.Sortdir.Equals(SortDir.Desc));
                qryCol.First().Orderby = query.DescSort;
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
