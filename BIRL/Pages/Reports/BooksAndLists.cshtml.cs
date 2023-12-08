using System.ComponentModel.DataAnnotations;

namespace BIRL.Pages.Reports
{
    public class BookList
    {
        public int ListId { get; set; }
        public string ListName { get; set; }
        public string Description { get; set; }
        public int? Rank { get; set; }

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
        public decimal? NumLists { get; set; }

        [DisplayFormat(DataFormatString = "{0:MM/dd/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime? Book_CreateDate { get; set; }

        [DisplayFormat(DataFormatString = "{0:MM/dd/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime? Book_Moddate { get; set; }
        public List<BookList> Book_List { get; set; } = [];

    }
    public class BooksAndListsModel : BasePageModel
    {
        public BooksAndListsModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) : base(context, configuration, authorizationService) { }

        public List<BooksAndLists> books;

        [BindProperty(SupportsGet = true)]
        public DateTime? CreateDate { get; set; }

        [BindProperty(SupportsGet = true)]
        public DateTime? ModDate { get; set; }

        [BindProperty(SupportsGet = true)]
        public bool chkAllLists { get; set; }

        public void OnGet()
        {

            IQueryable<BooksAndLists> qryBooks = from b in _context.BirlTitlesandauthors
                                                 orderby b.Moddate descending
                                                 select new BooksAndLists
                                                 {
                                                     BookId = b.Bookid,
                                                     OwnerId = b.Ownerid,
                                                     Title = b.Title,
                                                     AuthorName = b.Authorname,
                                                     NumLists = b.Numlists,
                                                     Book_CreateDate = b.Createdate,
                                                     Book_Moddate = b.Moddate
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
                qryBooks = qryBooks.Where(b => b.Book_Moddate >= DateTime.Now.AddDays(-30));
            }

            IQueryable<Bookslistslink> qryLists = from lnk in _context.Bookslistslinks.Include(l => l.List)
                                                  select lnk;

            if (DataOwner != "All")
            {
                qryBooks = qryBooks.Where(b => b.OwnerId == DataOwner);
                qryLists = qryLists.Where(l => l.Ownerid == DataOwner);
            }

            List<Bookslistslink> lists = [.. qryLists];
            books = [.. qryBooks];

            foreach (var book in books)
            {
                List<Bookslistslink> BookLists;

                if (!chkAllLists)
                {
                    BookLists =
                    [
                        .. lists
                                                .Where(l => l.Bookid == book.BookId && (book.Book_Moddate - l.Createdate).Value.Days <= 30)
                                                .OrderByDescending(l => l.Createdate)
,
                    ];
                }
                else
                {
                    BookLists =
                    [
                        .. lists
                                                .Where(l => l.Bookid == book.BookId)
                                                .OrderByDescending(l => l.Createdate)
,
                    ];
                }

                foreach (var list in BookLists)
                {
                    book.Book_List.Add(new BookList
                    {
                        ListId = list.Listid,
                        ListName = list.List.Listname,
                        Description = list.List.Description,
                        Rank = list.Rank,
                        CreateDate = list.Createdate
                    });
                }
            }
        }
        public void OnPost()
        {
            OnGet();
        }
    }
}
