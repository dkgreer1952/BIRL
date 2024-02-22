using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace BIRL.Pages.Reports;

public class BookList
{
    public int ListId { get; set; }
    public string ListName { get; set; }
    public string Description { get; set; }

    [DisplayFormat(DataFormatString = "{0:MM/dd/yyyy}", ApplyFormatInEditMode = true)]
    public DateTime? CreateDate { get; set; }
}

public class BooksAndLists
{
    public BooksAndLists()
    {
    }

    public int BookId { get; set; }
    public string OwnerId { get; set; }
    public string Title { get; set; }
    public string AuthorName { get; set; }

    [DisplayFormat(DataFormatString = "{0:MM/dd/yyyy}", ApplyFormatInEditMode = true)]
    public DateTime? Book_CreateDate { get; set; }

    [DisplayFormat(DataFormatString = "{0:MM/dd/yyyy}", ApplyFormatInEditMode = true)]
    public DateTime? Book_Moddate { get; set; }
    public List<BookList> Book_List { get; set; }
}
public class BooksAndListsModel : BasePageModel
{
    public BooksAndListsModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService)
        : base(context, configuration, authorizationService) { }

    public List<BooksAndLists> books;

    [BindProperty(SupportsGet = true)]
    public DateTime? CreateDate { get; set; }

    [BindProperty(SupportsGet = true)]
    public DateTime? ModDate { get; set; }

    [BindProperty(SupportsGet = true)]
    public bool chkAllLists { get; set; }

    [BindProperty]
    [Display(Name = " Max Age")]
    public int maxModAge { get; set; }
    private int dbModAge
    {
        get
        {
            var qryMaxModAge = from o in _context.Options
                               where o.Configcategory.Equals("OPTION")
                               && o.ConfigKey.Equals("MaxModAge")
                               && o.Ownerid == ConfigOwner
                               select o;

            if (qryMaxModAge.FirstOrDefault() is Option opt && int.TryParse(opt.ConfigValue, out int age))
            {
                return age;
            }

            return 30;
        }
        set
        {
            var qryMaxModAge = from o in _context.Options
                               where o.Configcategory.Equals("OPTION")
                               && o.ConfigKey.Equals("MaxModAge")
                               && o.Ownerid == ConfigOwner
                               select o;

            if (qryMaxModAge.FirstOrDefault() is Option opt)
            {
                opt.ConfigValue = value.ToString();
            }
            else
            {
                _context.Options.Add(new()
                {
                    Configcategory = "OPTION",
                    ConfigKey = "MaxModAge",
                    Ownerid = ConfigOwner,
                    ConfigValue = value.ToString(),
                }
                );
            }

            _context.SaveChanges();

        }
    }

    public IActionResult OnGet()
    {
        maxModAge = dbModAge;

        IQueryable<BooksAndLists> qryBooks = from books in _context.Books.OrderByDescending(b => b.Moddate)
                      .Include(l => l.Bookslistslinks).ThenInclude(l => l.List)
                      .Include(a => a.Booksauthorslinks).ThenInclude(a => a.Author)
                                             select new BooksAndLists
                                             {
                                                 BookId = books.Bookid,
                                                 OwnerId = books.Ownerid,
                                                 Title = books.Title,
                                                 AuthorName = string.Join("; ", books.Booksauthorslinks.Select(l => l.Author).OrderBy(a => a.Authorname).Select(a => a.Authorname)),
                                                 Book_CreateDate = books.Createdate,
                                                 Book_Moddate = books.Moddate,
                                                 Book_List = books.Bookslistslinks
                                                 .OrderByDescending(l => l.Createdate)
                                                 .Select(l => new BookList 
                                                 {
                                                     ListId = l.Listid,
                                                     ListName = l.List.Listname,
                                                     Description = l.List.Description,
                                                     CreateDate = l.Createdate
                                                 }).ToList()
                                             };


        if (CreateDate.HasValue)
        {
            qryBooks = qryBooks.Where(b => b.Book_CreateDate.Value.Date == CreateDate.Value.Date);
        }
        else if (ModDate.HasValue)
        {
            qryBooks = qryBooks.Where(b => b.Book_Moddate.Value.Date == ModDate.Value.Date);
        }
        else
        {
            qryBooks = qryBooks.Where(b => b.Book_Moddate >= DateTime.Now.AddDays(-maxModAge));
        }


        if (DataOwner != "All")
        {
            qryBooks = qryBooks.Where(b => b.OwnerId == DataOwner);
        }

        books = [.. qryBooks.AsNoTracking()];

        return Page();
    }
    public IActionResult OnPost()
    {
        try
        {
            dbModAge = maxModAge;
        }
        catch (DbUpdateException ex)
        {
            ReportError(ex.Message, ex.InnerException.Message);

            return Page();
        }

        return OnGet();
    }
}
