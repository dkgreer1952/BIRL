using System.Collections.Generic;
using System.Threading.Tasks;

namespace BIRL.Pages.Reports;
public class BooksByAuthorItems
{
    private string _authorname = string.Empty;
    public int AuthorId { get; set; }
    public string OwnerId { get; set; }
    public string AuthorName
    {
        get => _authorname;
        set => _authorname = value ?? string.Empty;
    }
    public int NumBooks { get; set; }
    public int Have { get; set; }
    public int HaveRead { get; set; }
}
public class BooksByAuthorModel : BasePageModel
{
    static public class ColSort
    {
        public const string Author_Asc_Sort = "Author_Asc_Sort";
        public const string Author_Desc_Sort = "Author_Desc_Sort";
        public const string Books_Asc_Sort = "Books_Asc_Sort";
        public const string Books_Desc_Sort = "Books_Desc_Sort";
        public const string Have_Asc_Sort = "Have_Asc_Sort";
        public const string Have_Desc_Sort = "Have_Desc_Sort";
        public const string Read_Asc_Sort = "Read_Asc_Sort";
        public const string Read_Desc_Sort = "Read_Desc_Sort";
    }

    public string AuthorSort { get; set; }
    public string BooksSort { get; set; }
    public string HaveSort { get; set; }
    public string ReadSort { get; set; }

    public List<BooksByAuthorItems> Items;

    public int NumAuthors;

    [BindProperty(SupportsGet = true)]
    public string sortOrder { get; set; }

    public BooksByAuthorModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) : base(context, configuration, authorizationService)
    {
        AuthorSort = ColSort.Author_Asc_Sort;
        BooksSort = ColSort.Books_Desc_Sort;
        HaveSort = ColSort.Have_Asc_Sort;
        ReadSort = ColSort.Read_Asc_Sort;

    }
    //For reference, the functionally corresponding Oracle query is:
    //select
    //  a.authorid,
    //  a.authorname,
    //  count(b.bookid) as NumBooks,
    //  count(b.acquired) as Have,
    //  count(b.read) as HaveRead,
    //  a.OwnerId
    //         from AUTHORS a, BOOKSAUTHORSLINK l, books b
    //         where l.AUTHORID(+) = a.authorid
    //         and l.ownerid(+) = a.ownerid
    //         and b.bookid(+) = l.BOOKID
    //         and b.ownerid(+) = l.ownerid
    //  group by a.authorid, a.authorname, a.ownerid
    //  order by NumBooks desc, Upper(a.authorname);
    public async Task<IActionResult> OnGetAsync()
    {
#pragma warning disable CS0472 // The result of the expression is always the same since a value of this type is never equal to 'null'
        IQueryable<BooksByAuthorItems> qryReport =
            from a in _context.Authors.AsNoTracking()
            join l in _context.Booksauthorslinks.AsNoTracking()
            on new { a.Ownerid, a.Authorid } equals new { l.Ownerid, l.Authorid } into l2
            from l3 in l2.DefaultIfEmpty()
            join b in _context.Books.AsNoTracking()
            on new { l3.Ownerid, l3.Bookid } equals new { b.Ownerid, b.Bookid } into b2
            from b3 in b2.DefaultIfEmpty()
            select new { a.Authorid, a.Ownerid, a.Authorname, b3.Bookid, b3.Acquired, b3.Read } into x
            group x by new { x.Authorid, x.Authorname, x.Ownerid } into g
            select new BooksByAuthorItems
            {
                AuthorId = g.Key.Authorid,
                OwnerId = g.Key.Ownerid,
                AuthorName = g.Key.Authorname,
                NumBooks = g.Where(b => b.Bookid != null).Count(),
                Have = g.Where(b => b.Acquired != null).Count(),
                HaveRead = g.Where(b => b.Read != null).Count()
            };
#pragma warning restore CS0472

        if (!DataOwner.Equals("All"))
        {
            qryReport = qryReport.Where(o => o.OwnerId.Equals(DataOwner));
        }

        //Toggle the column sort direction if the same column was clicked.  Set all others to asc sort.

        AuthorSort = sortOrder == ColSort.Author_Asc_Sort ? ColSort.Author_Desc_Sort : ColSort.Author_Asc_Sort;
        BooksSort = sortOrder == ColSort.Books_Desc_Sort ? ColSort.Books_Asc_Sort : ColSort.Books_Desc_Sort;
        HaveSort = sortOrder == ColSort.Have_Asc_Sort ? ColSort.Have_Desc_Sort : ColSort.Have_Asc_Sort;
        ReadSort = sortOrder == ColSort.Read_Asc_Sort ? ColSort.Read_Desc_Sort : ColSort.Read_Asc_Sort;

        Items = sortOrder switch
        {
            ColSort.Author_Asc_Sort => await qryReport.OrderBy(l => l.AuthorName).ToListAsync(),
            ColSort.Author_Desc_Sort => await qryReport.OrderByDescending(l => l.AuthorName).ToListAsync(),
            ColSort.Books_Asc_Sort => await qryReport.OrderBy(l => l.NumBooks).ThenBy(l => l.AuthorName).ToListAsync(),
            ColSort.Books_Desc_Sort => await qryReport.OrderByDescending(l => l.NumBooks).ThenBy(l => l.AuthorName).ToListAsync(),
            ColSort.Have_Asc_Sort => await qryReport.OrderBy(l => l.Have).ToListAsync(),
            ColSort.Have_Desc_Sort => await qryReport.OrderByDescending(l => l.Have).ToListAsync(),
            ColSort.Read_Asc_Sort => await qryReport.OrderBy(l => l.HaveRead).ToListAsync(),
            ColSort.Read_Desc_Sort => await qryReport.OrderByDescending(l => l.HaveRead).ToListAsync(),
            _ => await qryReport.OrderByDescending(l => l.NumBooks).ThenBy(l => l.AuthorName).ToListAsync(),
        };
        NumAuthors = Items.Count;

        return Page();
    }

    public async Task<IActionResult> OnPost()
    {
        return await OnGetAsync();
    }

    public async Task<IActionResult> OnPostExport()
    {
        await OnGetAsync(); //Get the data

        return File(Export.ExportExcel(Items, User.Identity.Name),
            Export.MIMETypes.Spreadsheet,
            "BooksByAuthor.xlsx");
    }

}
