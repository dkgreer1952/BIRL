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

    public string AuthorSort { get; set; } = ColSort.Author_Asc_Sort;
    public string BooksSort { get; set; } = ColSort.Books_Desc_Sort;
    public string HaveSort { get; set; } = ColSort.Have_Asc_Sort;
    public string ReadSort { get; set; } = ColSort.Read_Asc_Sort;

    public BirlBooksByAuthor[] Items;

    public int NumAuthors;

    [BindProperty(SupportsGet = true)]
    public string sortOrder { get; set; }

    public BooksByAuthorModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) : base(context, configuration, authorizationService)
    {
    }
    public async Task<IActionResult> OnGetAsync()
    {
        IQueryable<BirlBooksByAuthor> qryReport = from a in _context.BirlBooksByAuthors
                                                  orderby a.Numbooks descending, a.Authorname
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
                ColSort.Books_Asc_Sort => qryReport.OrderBy(l => l.Numbooks).ThenBy(l => l.Authorname),
                ColSort.Books_Desc_Sort => qryReport.OrderByDescending(l => l.Numbooks).ThenBy(l => l.Authorname),
                ColSort.Have_Asc_Sort => qryReport.OrderBy(l => l.Numacquired),
                ColSort.Have_Desc_Sort => qryReport.OrderByDescending(l => l.Numacquired),
                ColSort.Read_Asc_Sort => qryReport.OrderBy(l => l.Numread),
                ColSort.Read_Desc_Sort => qryReport.OrderByDescending(l => l.Numread),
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
