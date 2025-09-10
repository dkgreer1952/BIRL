using Microsoft.EntityFrameworkCore.ChangeTracking;
using Oracle.ManagedDataAccess.Client;
using System.Text;
using System.Text.Json;

namespace BIRL.Pages.Books;

public class EditModel : BaseBooksPageModel
{
    public EditModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService, ILogger<EditModel> logger, IOptionsValues options)
        : base(context, configuration, authorizationService, logger, options) { }

    private async Task GetAssignmentsAsync()
    {
        var options = new JsonSerializerOptions(JsonSerializerDefaults.Web);

        var qryAssignedAuthors = from l in _context.Booksauthorslinks.Include(a => a.Author)
                                 where l.Bookid.Equals(Book.Bookid) && l.Ownerid.Equals(Book.Ownerid)
                                 orderby l.Author.Authorname
                                 select new Authors { Id = l.Authorid, Name = l.Author.Authorname, OwnerId = l.Ownerid };

        AssignedAuthors = await qryAssignedAuthors.AsNoTracking().ToListAsync();

        jsonAssignedAuthors = JsonSerializer.Serialize(AssignedAuthors, options);

        var qryAssignedLists = from l in _context.Bookslistslinks.Include(l => l.List)
                               where l.Bookid.Equals(Book.Bookid) && l.Ownerid.Equals(Book.Ownerid)
                               orderby l.List.Listname
                               select new Booklist(l.List, l.Rank, l.Createdate.Date, false);

        AssignedLists = await qryAssignedLists.AsNoTracking().ToListAsync();

        jsonAssignedLists = JsonSerializer.Serialize(AssignedLists, options);

        var qryAssignedGenres = from g in _context.Booksgenrelinks.Include(g => g.Genre)
                                where g.Bookid.Equals(Book.Bookid) && g.Ownerid.Equals(Book.Ownerid)
                                orderby g.Genre.Genrename
                                select g.Genre;

        AssignedGenres = await qryAssignedGenres.AsNoTracking().ToListAsync();

        jsonAssignedGenres = JsonSerializer.Serialize(AssignedGenres, options);

    }

    public async Task<IActionResult> OnGetAsync(int BookID, string OwnerId)
    {
        _logger.LogInformation("Edit Book id={id}, owner={owner}", BookID, OwnerId);

        if ((Book = await _context.Books.FindAsync(BookID, OwnerId)) is null)
        {
            ShowError($"Book with id: {BookID} was not found!");
            return Page();
        }

        var isAuthorized = await _authorizationService.AuthorizeAsync(
                            User, Book,
                            BIRLOperations.Update);

        if (!isAuthorized.Succeeded)
        {
            return StatusCode(StatusCodes.Status403Forbidden);
        }

        chkHardcover = !string.IsNullOrEmpty(Book.Hardcover) && Book.Hardcover.Equals("X");
        chkPaperback = !string.IsNullOrEmpty(Book.Paperback) && Book.Paperback.Equals("X");
        chkKindle = !string.IsNullOrEmpty(Book.Kindle) && Book.Kindle.Equals("X");
        chkNook = !string.IsNullOrEmpty(Book.Nook) && Book.Nook.Equals("X");

        chkBookCover = _options.BookCover;

        AcquiredStr = Book?.Acquired is null ? string.Empty : ((DateTime)Book.Acquired).ToString(StringOps.DateFormat);
        ReadStr = Book?.Read is null ? string.Empty : ((DateTime)Book.Read).ToString(StringOps.DateFormat);

        await GetAssignmentsAsync();

        return Page();
    }

    public async Task<IActionResult> OnPostSaveAsync()
    {
        RebuildAssignments();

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

        Book.Title = StringOps.Process(Book.Title);

        if (!string.IsNullOrWhiteSpace(AcquiredStr)) Book.Acquired = DateTime.Parse(AcquiredStr);
        if (!string.IsNullOrWhiteSpace(ReadStr)) Book.Read = DateTime.Parse(ReadStr);

        Book.Isbn = Book.Isbn?.Trim();

        //Book.Moddate = DateTime.Now;

        try
        {
            _context.Attach(Book).State = EntityState.Modified;

            Book.Hardcover = chkHardcover ? "X" : null;
            Book.Paperback = chkPaperback ? "X" : null;
            Book.Kindle = chkKindle ? "X" : null;
            Book.Nook = chkNook ? "X" : null;


            bLinksChanged = CreateOrRemoveLinks();

            await _context.SaveChangesAsync();

            _logger.LogInformation("BookId: {id} saved", Book.Bookid);
        }
        catch (DbUpdateConcurrencyException ex)
        {
            var entry = ex.Entries.Single();
            var errors = HandleBookConcurrency(entry);
            StringBuilder sbErrorMsg = new();

            if (errors == null)
            {
                //Here if a book was deleted which had no Assignments
                sbErrorMsg.Append("Book was deleted since this form was loaded\n");
            }
            else if (errors.Count > 0)
            {
                sbErrorMsg.Append("Book was updated since this form was loaded\n");

                foreach (var error in errors)
                {
                    ModelState.AddModelError($"Book.{error.property}", error.error);
                }
            }

            if (bLinksChanged)
            {
                sbErrorMsg.Append("One or more Assignments changed. Re-edit the record to see the changes.");
            }

            if (sbErrorMsg.Length > 0)
            {
                _logger.LogError(BIRLEventId.DbUpdateConcurrencyException, "Concurrency error while attempting to save book id: {id} ownerid: {owner}", Book.Bookid, Book.Ownerid);
                ShowError(sbErrorMsg.ToString());
                return Page();
            }
        }
        catch (DbUpdateException ex)
        {
            if (ex.Entries.Where(e => e.Metadata.ClrType == typeof(Book)).FirstOrDefault()?.Entity is Book book)
            {
                //Here if a book which had one or more Assignments was deleted
                //Note that unlike Oracle, SQL Server throws a DbUpdateConcurrencyException whether the Book had Assignments or not.
                var dbBook =
                     _context.Set<Book>().AsNoTracking()
                     .Where(p => p.Bookid == book.Bookid && p.Ownerid == book.Ownerid)
                     .SingleOrDefault();

                if (dbBook == null)
                {
                    _logger.LogError(BIRLEventId.DbUpdateException, ex, ex.Message + " Details: {details}", ex.InnerException?.Message);
                    ShowError("Book was deleted after this form was loaded");
                    return Page();
                }
            }

            if (ex.GetBaseException() is OracleException exInner)
            {
                if (exInner.Number == 2291)
                {
                    ShowError("Book not saved. One or more Assignments were deleted since this form was opened.", exInner.InnerException?.Message);
                }
                else
                {
                    ShowError(exInner.Message, exInner.InnerException?.Message);
                }

                _logger.LogError(BIRLEventId.DbUpdateException, exInner, exInner.Message);
            }
            else
            {
                ShowError(ex.Message, ex.InnerException?.Message);
                _logger.LogError(BIRLEventId.DbUpdateException, ex, ex.Message + " Details: {details}", ex.InnerException?.Message);
            }

            return Page();

        }

        int idx = Book.Title.IndexOf('\n');

        string title = idx == -1 ? Book.Title : Book.Title.Substring(0, idx - 1);

        return RedirectToPage(ConfirmPage, new BCMessage(DataItems.Book, DataActions.Updated, Book.Bookid, Book.Ownerid, title));

    }
    private bool CreateOrRemoveLinks()
    {
        bool bChanged = false;

        //Save the link fields

        //Author links...

        //First get the existing author links
        var qryOrigAuthors = from a in _context.Booksauthorslinks
                             where a.Bookid.Equals(Book.Bookid) && a.Ownerid.Equals(Book.Ownerid)
                             select a;

        var OriginalAuthors = qryOrigAuthors.AsNoTracking().ToList();

        //Locate any authors not in the original list, and add them

        if (AssignedAuthors == null) throw new ArgumentNullException("AssignedAuthors is null!");
        foreach (var author in AssignedAuthors)
        {
            if (OriginalAuthors.Find(a => a.Authorid.Equals(author.Id)) is null)
            {
                _context.Booksauthorslinks.Add(new Booksauthorslink
                {
                    Bookid = Book.Bookid,
                    Authorid = author.Id,
                    Ownerid = Book.Ownerid
                });

                bChanged = true;
            }
        }

        //Locate any authors in the original list that are no longer assigned and remove them

        var qryAssignedAuthorIds = from a in AssignedAuthors
                                   select a.Id;

        var AssignedAuthorIds = qryAssignedAuthorIds.ToList();

        var qryAuthorsToDelete = from a in _context.Booksauthorslinks
                                 where a.Ownerid == Book.Ownerid && a.Bookid == Book.Bookid
                                 && !AssignedAuthorIds.Contains(a.Authorid)
                                 select a;

        var AuthorsToDelete = qryAuthorsToDelete.ToArray();

        if (AuthorsToDelete.Length > 0)
        {
            _context.Booksauthorslinks.RemoveRange(AuthorsToDelete);

            bChanged = true;
        }

        //Booklist links...

        var qryOrigLists = from l in _context.Bookslistslinks
                           where l.Bookid.Equals(Book.Bookid) && l.Ownerid.Equals(Book.Ownerid)
                           select l;

        var OrigLists = qryOrigLists.ToList();

        //Locate any list links not in the original set and add them...

        if (AssignedLists == null) throw new ArgumentNullException("AssignedLists is null!");
        foreach (var list in AssignedLists)
        {
            if (OrigLists.Find(l => l.Listid.Equals(list.Listid)) is Bookslistslink FindList)
            {
                if (FindList.Rank != list.Rank)
                {
                    FindList.Rank = list.Rank;
                    //FindList.Moddate = DateTime.Now;

                    bChanged = true;
                }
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

                bChanged = true;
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

        var ListsToDelete = qryListsToDelete.ToArray();

        if (ListsToDelete.Length > 0)
        {
            _context.Bookslistslinks.RemoveRange(ListsToDelete);
            bChanged = true;
        }

        //Genre links...

        var qryOrigGenres = from g in _context.Booksgenrelinks
                            where g.Bookid.Equals(Book.Bookid) && g.Ownerid.Equals(Book.Ownerid)
                            select g;

        var OrigGenres = qryOrigGenres.AsNoTracking().ToList();

        //Locate any genres not in the original set and add them

        if (AssignedGenres == null) throw new ArgumentNullException("AssignedGenres is null!");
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

                bChanged = true;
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

        var GenresToDelete = qryGenresToDelete.ToArray();

        if (GenresToDelete.Length > 0)
        {
            _context.Booksgenrelinks.RemoveRange(GenresToDelete);
            bChanged = true;
        }

        return bChanged;
    }
    private List<ErrorType> HandleBookConcurrency(EntityEntry entry)
    {
        List<ErrorType> errors = [];

        var book = entry.Entity as Book ?? throw new NotSupportedException("Don't know how to handle concurrency conflicts for " +
            entry.Metadata.Name);

        var whatTheDatabaseHasNow =
             _context.Set<Book>().AsNoTracking()
             .Where(p => p.Bookid == book.Bookid && p.Ownerid == book.Ownerid)
             .SingleOrDefault();
        if (whatTheDatabaseHasNow == null) //Book was deleted
        {
            return null;
        }

        var otherUserData =
            _context.Entry(whatTheDatabaseHasNow);

        foreach (var property in entry.Metadata.GetProperties())
        {
            //var theOriginalValue = entry.Property(property.Name).OriginalValue; //.NET Core bug: returns CurrentValue
            var otherUserValue = otherUserData.Property(property.Name).CurrentValue;
            var whatIWantedItToBe = entry.Property(property.Name).CurrentValue;

            if (property.Name == nameof(book.Moddate))
            {
                //Sync the ConcurrencyCheck property so the exception is not thrown on next Save
                entry.Property(property.Name).CurrentValue = otherUserValue;
            }
            else if (whatIWantedItToBe != null && otherUserValue != null && !whatIWantedItToBe.Equals(otherUserValue))
            {
                errors.Add(new(property.Name, $"updated to: {otherUserValue}"));
            }
            else if (whatIWantedItToBe == null ^ otherUserValue == null) //one is null and the other is not
            {
                errors.Add(new(property.Name, $"updated to: {otherUserValue}"));
            }
        }

        return errors;
    }
}


