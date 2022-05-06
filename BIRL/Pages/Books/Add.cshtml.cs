using System.Threading.Tasks;
using BIRL_Lib;
using Oracle.ManagedDataAccess.Client;

namespace BIRL.Pages.Books;

public class AddModel : BaseBooksPageModel
{
    public AddModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService)
        : base(context, configuration, authorizationService)
    {
    }

    public async Task<IActionResult> OnGetAsync()
    {
        Mode = "Add";

        if (User.IsInRole(Constants.AdministratorsRole) || User.IsInRole(Constants.ManagersRole))
        {
            Message = $"Adding book for {ConfigOwner}";
        }

        Book.Ownerid = ConfigOwner;

        await LoadDropListsAsync();

        return Page();

    }
    public async Task<IActionResult> OnPostAsync()
    {
        Book.Ownerid = ConfigOwner;

        InitForm(); //This function is called after any list selection, or when a delete button is clicked.
        await LoadDropListsAsync();

        if (Action.Equals(Actions.Save))
        {
            //All form fields except ISBN have been validated by the UI and/or 
            //loading code above at this point.

            //Validate the AcquiredStr and ReadStr values

            if (string.IsNullOrWhiteSpace(AcquiredStr))
            {
                Book.Acquired = null;
            }
            else if (DateTime.TryParse(AcquiredStr, out DateTime Acquired))
            {
                Book.Acquired = Acquired;
            }
            else
            {
                ModelState.AddModelError("AcquiredStr", "Invalid date");
                return Page();
            }

            if (string.IsNullOrWhiteSpace(ReadStr))
            {
                Book.Read = null;
            }
            else if (DateTime.TryParse(ReadStr, out DateTime Read))
            {
                Book.Read = Read;
            }
            else
            {
                ModelState.AddModelError("ReadStr", "Invalid date");
                return Page();
            }


            if (!ISBN.IsValid(Book.Isbn, out string ISBNError))
            {
                ModelState.AddModelError("Book.Isbn", ISBNError);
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
                    _context.Booksauthorslinks.Add(new Booksauthorslink
                    {
                        Bookid = Book.Bookid,
                        Authorid = author.Authorid,
                        Ownerid = Book.Ownerid
                    });
                }

                //Add the Booklists

                foreach (var list in AssignedLists)
                {
                    _context.Bookslistslinks.Add(new Bookslistslink
                    {
                        Bookid = Book.Bookid,
                        Listid = list.Listid,
                        Rank = list.Rank,
                        Ownerid = Book.Ownerid
                    });
                }

                //Genre links...

                //Add Genre links

                foreach (var genre in AssignedGenres)
                {
                    _context.Booksgenrelinks.Add(new Booksgenrelink
                    {
                        Bookid = Book.Bookid,
                        Genreid = genre.Genreid,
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

            return RedirectToPage("/ConfirmDatabaseOperation", new { Item = "Book", Action = "Added" });

        }

        //These two lines are required to get the html textarea fields to update properly.
        //Comments is also a textarea, but is never updated by server-side code.

        ModelState["Book.Title"].AttemptedValue = Book.Title;
        ModelState["Book.Description"].AttemptedValue = Book.Description;

        return Page();
    }
}


