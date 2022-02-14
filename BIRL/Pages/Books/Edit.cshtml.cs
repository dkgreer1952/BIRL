using System.Threading.Tasks;
using BIRL_Lib;
using Oracle.ManagedDataAccess.Client;

namespace BIRL.Pages.Books;

public class EditModel : BaseBooksPageModel
{
    public EditModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService)
        : base(context, configuration, authorizationService)
    {
        Mode = "Edit";
    }


    public async Task<IActionResult> OnGetAsync(int BookID, string OwnerId)
    {
        Book = await _context.Books.FirstOrDefaultAsync(b => b.Bookid.Equals(BookID) && b.Ownerid.Equals(OwnerId));

        if (Book == null)
        {
            ReportError($"Book with id: {BookID} was not found!");
            return Page();
        }

        var isAuthorized = await AuthorizationService.AuthorizeAsync(
                            User, Book,
                            BIRLOperations.Update);

        if (!isAuthorized.Succeeded)
        {
            return RedirectToPage("/Errors/Forbid");
        }

        Message = $"Created: {Book.Createdate} Last modified: {Book.Moddate}";

        chkHardcover = !string.IsNullOrEmpty(Book.Hardcover) && Book.Hardcover.Equals("X");
        chkPaperback = !string.IsNullOrEmpty(Book.Paperback) && Book.Paperback.Equals("X");
        chkKindle = !string.IsNullOrEmpty(Book.Kindle) && Book.Kindle.Equals("X");
        chkNook = !string.IsNullOrEmpty(Book.Nook) && Book.Nook.Equals("X");

        GetAssignedAuthors();
        GetAssignedLists();
        GetAssignedGenres();

        LoadDropLists();

        return Page();
    }

    private bool BookExists(int BookID, string ownerId)
    {
        return _context.Books.Any(b => b.Bookid.Equals(BookID) && b.Ownerid.Equals(ownerId));
    }


    public async Task<IActionResult> OnPostAsync()
    {
        InitForm(); //This function is called after any list selection, or when a delete button is clicked.

        //Dispatch actions
        #region Actions
        if (Action.Equals("Save"))
        {
            //All form fields except ISBN have been validated by the UI and/or 
            //loading code above at this point.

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
                var errors = ModelState
                    .Where(x => x.Value.Errors.Count > 0)
                    .Select(x => new { x.Key, x.Value.Errors })
                    .ToArray();

                return Page();
            }

            try
            {
                _context.Attach(Book).State = EntityState.Modified;

                Book.Hardcover = chkHardcover ? "X" : null;
                Book.Paperback = chkPaperback ? "X" : null;
                Book.Kindle = chkKindle ? "X" : null;
                Book.Nook = chkNook ? "X" : null;

                //Save the link fields

                //Author links...

                //First get the existing author links
                var qryOrigAuthors = from a in _context.Booksauthorslinks
                                     where a.Bookid.Equals(Book.Bookid) && a.Ownerid.Equals(Book.Ownerid)
                                     select a;

                var OriginalAuthors = qryOrigAuthors.AsNoTracking().ToList();

                //Locate any authors not in the original list, and add them

                foreach (var author in AssignedAuthors)
                {
                    var FindAuthor = OriginalAuthors.Find(a => a.Authorid.Equals(author.Authorid));

                    if (FindAuthor == null)
                    {
                        _context.Booksauthorslinks.Add(new Booksauthorslink
                        {
                            Bookid = Book.Bookid,
                            Authorid = author.Authorid,
                            Ownerid = Book.Ownerid
                        });
                    }
                }

                //Locate any authors in the original list that are no longer assigned and remove them

                foreach (var origAuthor in OriginalAuthors)
                {
                    var FindAuthor = AssignedAuthors.Find(a => a.Authorid.Equals(origAuthor.Authorid));

                    if (FindAuthor == null)
                    {
                        var oldAuthor = _context.Booksauthorslinks.Where(a => a.Authorid.Equals(origAuthor.Authorid)
                                                            && a.Bookid.Equals(Book.Bookid)
                                                            && a.Ownerid.Equals(Book.Ownerid)).FirstOrDefault();

                        if (oldAuthor != null)
                        {
                            _context.Booksauthorslinks.Remove(oldAuthor);
                        }
                    }
                }

                //Booklist links...

                var qryOrigLists = from l in _context.Bookslistslinks
                                   where l.Bookid.Equals(Book.Bookid) && l.Ownerid.Equals(Book.Ownerid)
                                   select l;

                var OrigLists = qryOrigLists.ToList();

                //Locate any list links not in the original set and add them...

                foreach (var list in AssignedLists)
                {
                    var FindList = OrigLists.Find(l => l.Listid.Equals(list.Listid));

                    if (FindList == null)
                    {
                        _context.Bookslistslinks.Add(new Bookslistslink
                        {
                            Bookid = Book.Bookid,
                            Listid = list.Listid,
                            Rank = list.Rank,
                            Ownerid = Book.Ownerid
                        });
                    }
                    else if (FindList.Rank != list.Rank) //Found an existing list link.  Check the Rank to see if it's changed
                    {
                        FindList.Rank = list.Rank;
                    }
                }

                //Now locate any list links in the original set no longer in the current set and remove them

                foreach (var origList in OrigLists)
                {
                    var FindList = AssignedLists.Find(l => l.Listid.Equals(origList.Listid));

                    if (FindList == null)
                    {
                        var oldList = _context.Bookslistslinks.Where(l => l.Listid.Equals(origList.Listid)
                                                                && l.Bookid.Equals(Book.Bookid)
                                                                && l.Ownerid.Equals(Book.Ownerid)).FirstOrDefault();

                        if (oldList != null)
                        {
                            _context.Bookslistslinks.Remove(oldList);
                        }
                    }
                }

                //Genre links...

                var qryOrigGenres = from g in _context.Booksgenrelinks
                                    where g.Bookid.Equals(Book.Bookid) && g.Ownerid.Equals(Book.Ownerid)
                                    select g;

                var OrigGenres = qryOrigGenres.AsNoTracking().ToList();

                //Locate any genres not in the original set and add them

                foreach (var assignedgenre in AssignedGenres)
                {
                    var FindGenre = OrigGenres.Find(g => g.Genreid.Equals(assignedgenre.Genreid));

                    if (FindGenre == null)
                    {
                        _context.Booksgenrelinks.Add(new Booksgenrelink
                        {
                            Bookid = Book.Bookid,
                            Genreid = assignedgenre.Genreid,
                            Ownerid = Book.Ownerid
                        });
                    }
                }

                //Locate any genres in the original set that are no longer in the current set and remove them

                foreach (var origGenre in OrigGenres)
                {
                    var FindGenre = AssignedGenres.Find(g => g.Genreid.Equals(origGenre.Genreid));

                    if (FindGenre == null)
                    {
                        var oldGenre = _context.Booksgenrelinks.Where(g => g.Genreid.Equals(origGenre.Genreid)
                                                                && g.Bookid.Equals(Book.Bookid)
                                                                && g.Ownerid.Equals(Book.Ownerid)).FirstOrDefault();

                        if (oldGenre != null)
                        {
                            _context.Booksgenrelinks.Remove(oldGenre);
                        }
                    }
                }


                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException ex)
            {
                if (!BookExists(Book.Bookid, Book.Ownerid))
                {
                    ReportError($"BookID: {Book.Bookid} was deleted by another process.", ex.Message);
                    return Page();
                }
                else
                {
                    throw;
                }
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

            return RedirectToPage("/ConfirmDatabaseOperation", new { Item = "Book", Action = "Updated" });

        }

        if (Action.Equals("SearchISBN") && !string.IsNullOrEmpty(Book.Isbn))
        {
            if (ISBN.IsValid(Book.Isbn, out string ISBNError))
            {
                PopulateBookFromCloud(out ISBNError);
            }

            if (!string.IsNullOrEmpty(ISBNError))
            {
                ModelState.AddModelError("Book.Isbn", ISBNError);
            }
        }

        if (Action.Equals("AddNewAuthor"))
        {
            AddNewAuthor();
        }

        if (Action.Equals("AssignAuthor"))
        {
            AssignAuthor();
        }

        if (Action.Equals("UnassignAuthor"))
        {
            UnassignAuthor();
        }

        if (Action.Equals("AssignList"))
        {
            AssignList();
        }

        if (Action.Equals("UnassignList"))
        {
            UnassignList();
        }

        if (Action.Equals("AssignGenre"))
        {
            AssignGenre();
        }

        if (Action.Equals("UnassignGenre"))
        {
            UnassignGenre();
        }
        #endregion

        //Here if a post was made which modified the form content
        SetDirty();

        //These two lines are required to get the html textarea fields to update properly.
        //Comments is also a textarea, but is never updated by server-side code.

        ModelState["Book.Title"].AttemptedValue = Book.Title;
        ModelState["Book.Description"].AttemptedValue = Book.Description;

        return Page();
    }
}


