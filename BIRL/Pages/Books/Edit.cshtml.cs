using BIRL_Lib;
using Oracle.ManagedDataAccess.Client;

namespace BIRL.Pages.Books;

public class EditModel : BaseBooksPageModel
{
    public EditModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService, IBookServiceFactory  bookServiceFactory)
        : base(context, configuration, authorizationService, bookServiceFactory)
    {
        Mode = "Edit";
    }


    public async Task<IActionResult> OnGetAsync(int BookID, string OwnerId)
    {
        if ((Book = await _context.Books.FindAsync(BookID, OwnerId)) is null)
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

        chkHardcover = !string.IsNullOrEmpty(Book.Hardcover) && Book.Hardcover.Equals("X");
        chkPaperback = !string.IsNullOrEmpty(Book.Paperback) && Book.Paperback.Equals("X");
        chkKindle = !string.IsNullOrEmpty(Book.Kindle) && Book.Kindle.Equals("X");
        chkNook = !string.IsNullOrEmpty(Book.Nook) && Book.Nook.Equals("X");

        IQueryable<Option> qryOptions = from o in _context.Options
                                        where o.Configcategory.Equals("OPTION")
                                        && o.Ownerid.Equals(ConfigOwner)
                                        select o;

        var ShowBookCover = await qryOptions.Where(o => o.ConfigKey == "BOOKCOVER").FirstOrDefaultAsync();
        chkBookCover = ShowBookCover is not null && ShowBookCover.ConfigValue == "X";

        AcquiredStr = Book?.Acquired is null ? string.Empty : ((DateTime)Book.Acquired).ToString("MM/dd/yyyy");
        ReadStr = Book?.Read is null ? string.Empty : ((DateTime)Book.Read).ToString("MM/dd/yyyy");

        //Must load the assignments first...
        await GetAssignmentsAsync();
        //Followed by the drop lists
        await LoadDropListsAsync();

        return Page();
    }

    private bool BookExists(int BookID, string ownerId)
    {
        return _context.Books.Any(b => b.Bookid.Equals(BookID) && b.Ownerid.Equals(ownerId));
    }


    public async Task<IActionResult> OnPostSaveAsync()
    {
        await LoadDropListsAsync();

        //All form fields have been validated by the UI and/or 
        //loading code above at this point.

        if (!ModelState.IsValid)
        {
            //Diagnostic code
            //var errors = ModelState
            //    .Where(x => x.Value.Errors.Count > 0)
            //    .Select(x => new { x.Key, x.Value.Errors })
            //    .ToArray();

            return Page();
        }

        Book.Title = ProcessTitle(Book.Title);

        if (!string.IsNullOrWhiteSpace(AcquiredStr)) Book.Acquired = DateTime.Parse(AcquiredStr);
        if (!string.IsNullOrWhiteSpace(ReadStr)) Book.Read = DateTime.Parse(ReadStr);

        Book.Isbn = Book.Isbn?.Trim();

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
                if (OriginalAuthors.Find(a => a.Authorid.Equals(author.Authorid)) is null)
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

            var qryAssignedAuthorIds = from a in AssignedAuthors
                                       select a.Authorid;

            var AssignedAuthorIds = qryAssignedAuthorIds.ToList();

            var qryAuthorsToDelete = from a in _context.Booksauthorslinks
                                     where a.Ownerid == Book.Ownerid && a.Bookid == Book.Bookid
                                     && !AssignedAuthorIds.Contains(a.Authorid)
                                     select a;

            _context.Booksauthorslinks.RemoveRange(qryAuthorsToDelete);

            //Booklist links...

            var qryOrigLists = from l in _context.Bookslistslinks
                               where l.Bookid.Equals(Book.Bookid) && l.Ownerid.Equals(Book.Ownerid)
                               select l;

            var OrigLists = qryOrigLists.ToList();

            //Locate any list links not in the original set and add them...

            foreach (var list in AssignedLists)
            {
                if (OrigLists.Find(l => l.Listid.Equals(list.Listid)) is Bookslistslink FindList)
                {
                    FindList.Rank = list.Rank;
                }
                else
                {
                    _context.Bookslistslinks.Add(new Bookslistslink
                    {
                        Bookid = Book.Bookid,
                        Listid = list.Listid,
                        Rank = list.Rank,
                        Ownerid = Book.Ownerid
                    });
                }
            }

            //Now locate any list links in the original set no longer in the current set and remove them

            var qryAssignedListIds = from l in AssignedLists
                                     select l.Listid;

            var AssignedListIds = qryAssignedListIds.ToList();

            var qryListsToDelete = from l in _context.Bookslistslinks
                                   where l.Ownerid.Equals(Book.Ownerid) && l.Bookid.Equals(Book.Bookid)
                                   && !AssignedListIds.Contains(l.Listid)
                                   select l;

            _context.Bookslistslinks.RemoveRange(qryListsToDelete);

            //Genre links...

            var qryOrigGenres = from g in _context.Booksgenrelinks
                                where g.Bookid.Equals(Book.Bookid) && g.Ownerid.Equals(Book.Ownerid)
                                select g;

            var OrigGenres = qryOrigGenres.AsNoTracking().ToList();

            //Locate any genres not in the original set and add them

            foreach (var assignedgenre in AssignedGenres)
            {
                if (OrigGenres.Find(g => g.Genreid.Equals(assignedgenre.Genreid)) is null)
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

            var qryAssignedGenreIds = from g in AssignedGenres
                                      select g.Genreid;

            var AssignedGenreIds = qryAssignedGenreIds.ToList();

            var qryGenresToDelete = from g in _context.Booksgenrelinks
                                    where g.Ownerid.Equals(Book.Ownerid) && g.Bookid.Equals(Book.Bookid)
                                    && !AssignedGenreIds.Contains(g.Genreid)
                                    select g;

            _context.Booksgenrelinks.RemoveRange(qryGenresToDelete);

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

        return RedirectToPage("/ConfirmDatabaseOperation", new { Item = DataItems.Book, Action = DataActions.Updated });

    }
}


