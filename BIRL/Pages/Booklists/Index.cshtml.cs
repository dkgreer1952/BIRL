using BIRL.Pages.Reports;
using System.ComponentModel.DataAnnotations;

namespace BIRL.Pages.Booklists;

public record ListNumBooks(int listId, int numBooks);

public class BooklistItem : List
{
    [Display(Name = "Books")]
    public int NumBooks { get; set; }
}

static public class SearchIn
{
    public const string Name = "Name";
    public const string Description = "Description";
}

public class IndexModel : BasePageModel
{
    public IndexModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService, IOptionsValues options, ILogger<IndexModel> logger)
        : base(context, configuration, authorizationService, options, logger) { }

    //Column names
    const string Id = "Id";
    const string Name = "Name";
    const string Description = "Description";
    const string Importance = "Importance";
    const string Completed = "Completed";
    const string Books = "Books";
    const string ModDate = "ModDate";

    [BindProperty(SupportsGet = true)]
    public string Search { get; set; }

    [BindProperty(SupportsGet = true)]
    public string SearchIn { get; set; }

    public readonly SortColumn[] Cols =
    [
        new SortColumn(Id, desc),
        new SortColumn(Name, asc),
        new SortColumn(Description, asc),
        new SortColumn(Importance, asc),
        new SortColumn(Completed, asc),
        new SortColumn(Books, desc),
        new SortColumn(ModDate, desc)
    ];

    public int NumLists;

    [BindProperty(SupportsGet = true)]
    public string sortCol { get; set; }

    [BindProperty(SupportsGet = true)]
    public string sortDir { get; set; }

    public BooklistItem[] booklists;
    public BooklistItem booklist;
    public async Task<IActionResult> OnGetAsync()
    {

        IQueryable<BooklistItem> qryLists = _context.Lists
            .LeftJoin(_context.Bookslistslinks,
            list => new { list.Ownerid, list.Listid },
            listLink => new { listLink.Ownerid, listLink.Listid },
            (list, listLink) => new { list, listLink })
            .GroupBy(x => new { x.list.Listid, x.list.Ownerid })
            .Select(l => new
            {
                l.Key.Listid,
                l.Key.Ownerid,
                numBooks = l.Count(x => x.listLink != null)
            })
            .Join(_context.Lists,
            grp => new { grp.Ownerid, grp.Listid },
            list => new { list.Ownerid, list.Listid },
            (grp, list) => new BooklistItem
            {
                Listid = grp.Listid,
                Listname = list.Listname,
                Importance = list.Importance,
                Description = list.Description,
                Listurl = list.Listurl,
                Status = list.Status,
                Ownerid = grp.Ownerid,
                NumBooks = grp.numBooks,
                Moddate = list.Moddate
            }).OrderBy(a => a.Listname);

        #region OldQuery
        //IQueryable<BooklistItem> qryOld =
        //    from booklists in _context.Lists.Select(l => new { l.Listid, l.Ownerid })
        //    join listLinks in _context.Bookslistslinks
        //    on new { booklists.Ownerid, booklists.Listid } equals new { listLinks.Ownerid, listLinks.Listid } into linksGrp
        //    from link in linksGrp.DefaultIfEmpty()
        //    select new { booklists, link } into listGrp
        //    group listGrp by new { listGrp.booklists.Listid, listGrp.booklists.Ownerid } into grp1
        //    select new
        //    {
        //        grp1.Key.Listid,
        //        grp1.Key.Ownerid,
        //        numbooks = grp1.Count(g => g.link != null)
        //    } into grp2
        //    join list in _context.Lists on new { grp2.Listid, grp2.Ownerid } equals new { list.Listid, list.Ownerid }
        //    orderby list.Listname
        //    select new BooklistItem
        //    {
        //        Listid = list.Listid,
        //        Listname = list.Listname,
        //        Importance = list.Importance,
        //        Description = list.Description,
        //        Listurl = list.Listurl,
        //        Completed = list.Status,
        //        Ownerid = list.Ownerid,
        //        NumBooks = grp2.numbooks
        //    };
        #endregion

        if (DataOwner != null && !DataOwner.Equals("All"))
        {
            qryLists = qryLists.Where(l => l.Ownerid.Equals(DataOwner));
        }

        if (!string.IsNullOrEmpty(Search))
        {
            qryLists = SearchIn switch
            {
                Booklists.SearchIn.Name => qryLists.Where(l => l.Listname.StartsWith(Search)),
                Booklists.SearchIn.Description => qryLists.Where(l => l.Description.Contains(Search)),
                _ => qryLists.Where(l => l.Listname.StartsWith(Search) || l.Description.Contains(Search))
            };
        }
        else
        {
            SearchIn = null;
        }

        if (!string.IsNullOrEmpty(sortCol))
        {
            qryLists = (sortCol, sortDir) switch
            {
                (Id, asc) => qryLists.OrderBy(l => l.Listid),
                (Id, desc) => qryLists.OrderByDescending(l => l.Listid),
                (Name, asc) => qryLists.OrderBy(l => l.Listname),
                (Name, desc) => qryLists.OrderByDescending(l => l.Listname),
                (Description, asc) => qryLists.OrderBy(l => l.Description),
                (Description, desc) => qryLists.OrderByDescending(l => l.Description),
                (Importance, asc) => qryLists.OrderBy(l => l.Importance).ThenBy(l => l.Listname),
                (Importance, desc) => qryLists.OrderByDescending(l => l.Importance != null)
                .ThenByDescending(l => l.Importance).ThenBy(l => l.Listname),
                (Completed, asc) => qryLists.OrderBy(l => l.Status == null).ThenBy(l => l.Status).ThenBy(l => l.Listname),
                (Completed, desc) => qryLists.OrderByDescending(l => l.Status != null).ThenByDescending(l => l.Status).ThenBy(l => l.Listname),
                (Books, asc) => qryLists.OrderBy(l => l.NumBooks),
                (Books, desc) => qryLists.OrderByDescending(l => l.NumBooks),
                (ModDate, asc) => qryLists.OrderBy(l => l.Moddate),
                (ModDate, desc) => qryLists.OrderByDescending(l => l.Moddate),
                _ => null //sortOrder parameter is invalid
            };
        }

        if (qryLists is null)
        {
            return NotFound();
        }

        _logger.LogInformation("OnGet Booklists:\n{sql}", qryLists.ToQueryString());

        try
        {
            booklists = await qryLists.AsNoTracking().ToArrayAsync();
            NumLists = booklists.Length;
            return Page();
        }
        catch
        {
            return RedirectToPage("/DatabaseDown");
        }

    }

    public PartialViewResult OnGetBooklistRowPartial(int id, string owner)
    {
        IQueryable<BooklistItem> qryListRow = from l in _context.Lists
                                              .Where(l => l.Listid == id && l.Ownerid == owner)
                                              select new BooklistItem
                                              {
                                                  Listid = l.Listid,
                                                  Listname = l.Listname,
                                                  Description = l.Description,
                                                  Listurl = l.Listurl,
                                                  Importance = l.Importance,
                                                  Status = l.Status,
                                                  Ownerid = l.Ownerid,
                                                  NumBooks = l.Bookslistslinks.Count
                                              };

        if (qryListRow.AsNoTracking().FirstOrDefault() is BooklistItem bookList)
        {
            return Partial("_BooklistRowPartial", bookList);
        }

        return null;
    }

    public async Task<IActionResult> OnPostExportAsync()
    {
        //Build and return an Excel spreadsheet

        if (DataOwner.Equals("All"))
        {
            ShowError("Select a specific user before exporting.");
            return Page();
        }
        else
        {
            await OnGetAsync();

            string header = "Booklists";

            return File(Export.ExportExcel(booklists, header, User.Identity.Name),
                Export.MIMETypes.Spreadsheet,
                $"{header}.xlsx");

        }
    }

}

