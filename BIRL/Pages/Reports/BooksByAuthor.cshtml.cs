namespace BIRL.Pages.Reports;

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

    public Author[] Items;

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
        IQueryable<Author> qryReport =
            from a in _context.Authors.Include(a => a.Booksauthorslinks).ThenInclude(b => b.Book)
            orderby a.Booksauthorslinks.Count descending, a.Authorname
            select a;


        if (!DataOwner.Equals("All"))
        {
            qryReport = qryReport.Where(o => o.Ownerid.Equals(DataOwner));
        }


        if (!string.IsNullOrEmpty(sortOrder))
        {

            //Toggle the column sort direction if the same column was clicked.  Set all others to asc sort.

            AuthorSort = sortOrder == ColSort.Author_Asc_Sort ? ColSort.Author_Desc_Sort : ColSort.Author_Asc_Sort;
            BooksSort = sortOrder == ColSort.Books_Desc_Sort ? ColSort.Books_Asc_Sort : ColSort.Books_Desc_Sort;
            HaveSort = sortOrder == ColSort.Have_Asc_Sort ? ColSort.Have_Desc_Sort : ColSort.Have_Asc_Sort;
            ReadSort = sortOrder == ColSort.Read_Asc_Sort ? ColSort.Read_Desc_Sort : ColSort.Read_Asc_Sort;

            qryReport = sortOrder switch
            {
                ColSort.Author_Asc_Sort => qryReport.OrderBy(l => l.Authorname),
                ColSort.Author_Desc_Sort => qryReport.OrderByDescending(l => l.Authorname),
                ColSort.Books_Asc_Sort => qryReport.OrderBy(l => l.Booksauthorslinks.Count).ThenBy(l => l.Authorname),
                ColSort.Books_Desc_Sort => qryReport.OrderByDescending(l => l.Booksauthorslinks.Count).ThenBy(l => l.Authorname),
                ColSort.Have_Asc_Sort => qryReport.OrderBy(l => l.Booksauthorslinks.Select(b => b.Book.Acquired).Where(a => a != null).Count()),
                ColSort.Have_Desc_Sort => qryReport.OrderByDescending(l => l.Booksauthorslinks.Select(b => b.Book.Acquired).Where(a => a != null).Count()),
                ColSort.Read_Asc_Sort => qryReport.OrderBy(l => l.Booksauthorslinks.Select(b => b.Book.Read).Where(a => a != null).Count()),
                ColSort.Read_Desc_Sort => qryReport.OrderByDescending(l => l.Booksauthorslinks.Select(b => b.Book.Read).Where(a => a != null).Count()),
                _ => null //Invalid sortOrder parameter
            };
        }

        if(qryReport is null)
        {
            return NotFound();
        }

        Items = await qryReport.AsNoTracking().ToArrayAsync();

        NumAuthors = Items.Length;

        return Page();
    }

    public async Task<IActionResult> OnPost()
    {
        return await OnGetAsync();
    }

    public async Task<IActionResult> OnPostExport()
    {
        await OnGetAsync(); //Get the data

        return File(Export.ExportExcel(Items, "Books by Author", User.Identity.Name),
            Export.MIMETypes.Spreadsheet,
            "BooksByAuthor.xlsx");
    }

}
