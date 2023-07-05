using BIRL.Models;
using System.ComponentModel.DataAnnotations;

namespace BIRL.Pages.Reports
{
    public class BookList
    {
        public int ListId { get; set; }
        public string ListName { get; set; }
        public int? Rank { get; set; }

        [DisplayFormat(DataFormatString = "{0:MM/dd/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime? ModDate { get; set; }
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
        public DateTime? Book_Moddate { get; set; }
        public List<BookList> Book_List { get; set; } = new();

    }
    public class BooksAndListsModel : BasePageModel
    {
        public BooksAndListsModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) : base(context, configuration, authorizationService)
        {
        }

        public List<BooksAndLists> books;

        public void OnGet()
        {
            IQueryable<BooksAndLists> qryBooks = from b in _context.BirlTitlesandauthors
                                                 orderby b.Moddate descending
                                                 where b.Moddate >= DateTime.Now.AddDays(-30)
                                                 select new BooksAndLists
                                                 {
                                                     BookId = b.Bookid,
                                                     OwnerId = b.Ownerid,
                                                     Title = b.Title,
                                                     AuthorName = b.Authorname,
                                                     NumLists = b.Numlists,
                                                     Book_Moddate = b.Moddate
                                                 };

            IQueryable<Bookslistslink> qryLists = from lnk in _context.Bookslistslinks.Include(l => l.List)
                                                  select lnk;

            if (DataOwner != "All")
            {
                qryBooks = qryBooks.Where(b => b.OwnerId == DataOwner);
                qryLists = qryLists.Where(l => l.Ownerid == DataOwner);
            }

            List<Bookslistslink> lists = qryLists.ToList();
            books = qryBooks.ToList();

            foreach (var book in books)
            {
                foreach (var list in lists.Where(l => l.Bookid == book.BookId).ToList())
                {
                    book.Book_List.Add(new BookList
                    {
                        ListId = list.Listid,
                        ListName = list.List.Listname,
                        Rank = list.Rank,
                        ModDate = list.Moddate
                    });
                }
            }
        }
    }
}
