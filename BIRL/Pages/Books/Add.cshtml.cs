using System.Linq;
using System.Threading.Tasks;
using BIRL.Authorization;
using BIRL.Models;
using BIRL_Lib;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Oracle.ManagedDataAccess.Client;

namespace BIRL.Pages.Books
{
    public class AddModel : BaseBooksPageModel
    {
        public AddModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService)
            : base(context, configuration, authorizationService)
        {
        }

        public void OnGet()
        {
            Mode = "Add";

            if (User.IsInRole(Constants.AdministratorsRole) || User.IsInRole(Constants.ManagersRole))
            {
                Message = $"Adding book for {ConfigOwner}";
            }

            Book.Ownerid = ConfigOwner;

            GetAssignedAuthors();
            GetAssignedLists();
            GetAssignedGenres();

            LoadDropLists();

        }
        public async Task<IActionResult> OnPostAsync()
        {
            Book.Ownerid = ConfigOwner;

            //This function is called after any list selection, or when a delete button is clicked.

            InitForm();

            if (Action.Equals("Save"))
            {
                //All form fields except ISBN have been validated by the UI and/or 
                //loading code above at this point.

                if (!ISBN.IsValid(Book.Isbn, out string ISBNError))
                {
                    ReportError(ISBNError);
                    return Page();
                }

                if (string.IsNullOrEmpty(Book.Title?.Trim()))
                {
                    ReportError("Title must be entered.");
                    return Page();
                }

                Book.Title = StringOps.CompactWhitespace(Book.Title);
                Book.Title = Book.Title.Replace("’", "'");
                Book.Title = Book.Title.Replace("‘", "'");

                if (!ModelState.IsValid)
                {
                    return Page();
                }
                try
                {

                    Book.Hardcover = chkHardcover ? "X" : null;
                    Book.Paperback = chkPaperback ? "X" : null;
                    Book.Kindle = chkKindle ? "X" : null;
                    Book.Nook = chkNook ? "X" : null;

                    //Generate the next sequential BookId
                    //NOTE: This MUST mimic the code in the Insert trigger on Books,
                    //which does the actual assignment of the id during insertion.
                    //The value generated here is to satisfy the linked table insertions.
                    //Entity Framework will transactionalize this entire sequence of
                    //saves to ensure everything succeeds, or fails, collectively.

                    var OwnerBooks = _context.Books.Where(o => o.Ownerid.Equals(Book.Ownerid));

                    Book.Bookid = OwnerBooks.Any() ? OwnerBooks.Max(b => b.Bookid) + 1 : 1;

                    _context.Books.Add(Book);

                    //Add the author links

                    foreach (var author in AssignedAuthors)
                    {
                        _context.Booksauthorslink.Add(new Booksauthorslink
                        {
                            Bookid = Book.Bookid,
                            Authorid = author.AuthorID,
                            Ownerid = Book.Ownerid
                        });
                    }

                    //Add the Booklists

                    foreach (var list in AssignedLists)
                    {
                        _context.Bookslistslink.Add(new Bookslistslink
                        {
                            Bookid = Book.Bookid,
                            Listid = list.ListName,
                            Rank = list.Rank,
                            Ownerid = Book.Ownerid
                        });
                    }

                    //Genre links...

                    //Add Genre links

                    foreach (var genre in AssignedGenres)
                    {
                        _context.Booksgenrelink.Add(new Booksgenrelink
                        {
                            Bookid = Book.Bookid,
                            Genreid = genre.Name,
                            Ownerid = Book.Ownerid
                        });
                    }


                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateException ex)
                {

                    if (ex.GetBaseException() is OracleException exInner)
                    {
                        if (exInner.Number == 2291)
                        {
                            ReportError("Book not saved.  Integrity constraint violated.", exInner.Message);
                        }
                        else
                        {
                            ReportError(ex.Message, exInner.Message);
                        }

                    }
                    else
                    {
                        ReportError(ex.Message, ex.StackTrace);
                    }

                    return Page();

                }

                return RedirectToPage("/ConfirmDatabaseOperation", new { Action = "Book Added" });

            }

            if (Action.Equals("SearchISBN") && !string.IsNullOrEmpty(Book.Isbn))
            {
                if (ISBN.IsValid(Book.Isbn, out string ISBNError))
                {
                    PopulateBookFromCloud(out ISBNError);
                }

                if (ISBNError != string.Empty)
                {
                    ReportError(ISBNError);
                }
            }

            if (Action.Equals("AddAuthor"))
            {
                AddAuthor();
            }

            //These two lines are required to get the html textarea fields to update properly.
            //Comments is also a textarea, but is never updated by server-side code.

            ModelState["Book.Title"].AttemptedValue = Book.Title;
            ModelState["Book.Description"].AttemptedValue = Book.Description;

            return Page();
        }
    }
}

