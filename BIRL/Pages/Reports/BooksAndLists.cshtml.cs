using BIRL.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography.X509Certificates;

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

        public List<BooksAndLists> books = new();

        public void OnGet()
        {
            IQueryable<BirlTitlesandauthor> qryBooks = from b in _context.BirlTitlesandauthors
                                                       orderby b.Moddate descending
                                                       where b.Moddate >= DateTime.Now.AddDays(-30)
                           select b;

            IQueryable<Bookslistslink> qryLists = from lnk in _context.Bookslistslinks.Include(l => l.List)
                           select lnk;

            if (DataOwner != "All")
            {
                qryBooks = qryBooks.Where(b => b.Ownerid == DataOwner);
                qryLists = qryLists.Where(l => l.Ownerid == DataOwner);
            }

            var lists = qryLists.ToList();


            foreach (var book in qryBooks)
            {
                BooksAndLists item = new()
                {
                    BookId = book.Bookid,
                    Title = book.Title,
                    AuthorName = book.Authorname,
                    NumLists = book.Numlists,
                    Book_Moddate = book.Moddate
                };

                books.Add(item);

                foreach(var list in lists.Where(l => l.Bookid == item.BookId).ToList())
                {
                    item.Book_List.Add(new BookList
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
