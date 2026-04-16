using Microsoft.EntityFrameworkCore.ChangeTracking;
using Oracle.ManagedDataAccess.Client;
using System.Text;
using System.Text.Json;
using AssignmentChange = (BIRL.Pages.Books.AssignType assignType, BIRL.Pages.Books.AssignAction action, int id, string name, int? rank);

namespace BIRL.Pages.Books;

enum AssignType
{
    Author,
    BookList,
    Genre
}

enum AssignAction
{
    Add,
    Delete,
    Change
}

public class EditModel : BaseBooksPageModel
{
    public EditModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService, ILogger<EditModel> logger, IOptionsValues options)
        : base(context, configuration, authorizationService, logger, options) { }

    List<AssignmentChange> AssignmentChanges = [];
    private async Task GetAssignmentsAsync()
    {
        var options = new JsonSerializerOptions(JsonSerializerDefaults.Web);

        var qryAssignedAuthors = from l in _context.Booksauthorslinks.Include(a => a.Author)
                                 where l.Bookid.Equals(book.Bookid) && l.Ownerid.Equals(book.Ownerid)
                                 orderby l.Author.Role != null, l.Author.Role, l.Author.Authorname
                                 select new Authors(l.Author);

        AssignedAuthors = await qryAssignedAuthors.AsNoTracking().ToListAsync();

        jsonAssignedAuthors = JsonSerializer.Serialize(AssignedAuthors, options);

        var qryAssignedLists = from l in _context.Bookslistslinks.Include(l => l.List)
                               where l.Bookid.Equals(book.Bookid) && l.Ownerid.Equals(book.Ownerid)
                               orderby l.List.Listname
                               select new Booklist(l.List, l.Rank, l.Createdate.Date, false);

        AssignedLists = await qryAssignedLists.AsNoTracking().ToListAsync();

        jsonAssignedLists = JsonSerializer.Serialize(AssignedLists, options);

        var qryAssignedGenres = from g in _context.Booksgenrelinks.Include(g => g.Genre)
                                where g.Bookid.Equals(book.Bookid) && g.Ownerid.Equals(book.Ownerid)
                                orderby g.Genre.Genrename
                                select g.Genre;

        AssignedGenres = await qryAssignedGenres.AsNoTracking().ToListAsync();

        jsonAssignedGenres = JsonSerializer.Serialize(AssignedGenres, options);

    }

    public async Task<IActionResult> OnGetAsync(int BookID, string OwnerId)
    {
        _logger.LogInformation("Edit Book id={id}, owner={owner}", BookID, OwnerId);

        if ((book = await _context.Books.FindAsync(BookID, OwnerId)) is null)
        {
            ShowError($"Book with id: {BookID} was not found!");
            return Page();
        }

        var isAuthorized = await _authorizationService.AuthorizeAsync(
                            User, book,
                            BIRLOperations.Update);

        if (!isAuthorized.Succeeded)
        {
            return StatusCode(StatusCodes.Status403Forbidden);
        }

        chkHardcover = !string.IsNullOrEmpty(book.Hardcover) && book.Hardcover.Equals("X");
        chkPaperback = !string.IsNullOrEmpty(book.Paperback) && book.Paperback.Equals("X");
        chkKindle = !string.IsNullOrEmpty(book.Kindle) && book.Kindle.Equals("X");
        chkNook = !string.IsNullOrEmpty(book.Nook) && book.Nook.Equals("X");

        chkBookCover = _options.BookCover;

        AcquiredStr = book?.Acquired is null ? string.Empty : ((DateTime)book.Acquired).ToShortDateString();
        ReadStr = book?.Read is null ? string.Empty : ((DateTime)book.Read).ToShortDateString();

        await GetAssignmentsAsync();

        return Page();
    }

    public async Task<IActionResult> OnPostSaveAsync()
    {
        //Ensure the linked tables are tracked
        var dbBook = _context.Books.Where(b => b.Ownerid == ConfigOwner && b.Bookid == book.Bookid)
            .Include(b => b.Booksauthorslinks)
            .Include(b => b.Bookslistslinks)
            .Include(b => b.Booksgenrelinks)
            .FirstOrDefault();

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

        dbBook.Title = StringOps.Process(book.Title);

        if (!string.IsNullOrWhiteSpace(AcquiredStr)) dbBook.Acquired = DateTime.Parse(AcquiredStr);
        if (!string.IsNullOrWhiteSpace(ReadStr)) dbBook.Read = DateTime.Parse(ReadStr);

        dbBook.Isbn = book.Isbn?.Trim();

        try
        {
            dbBook.Title = book.Title;
            dbBook.Firstpublished = book.Firstpublished;
            dbBook.Published = book.Published;
            dbBook.Edition = book.Edition;

            dbBook.Hardcover = chkHardcover ? "X" : null;
            dbBook.Paperback = chkPaperback ? "X" : null;
            dbBook.Kindle = chkKindle ? "X" : null;
            dbBook.Nook = chkNook ? "X" : null;

            dbBook.Isbn = book.Isbn;
            if (!string.IsNullOrEmpty(book.Isbn))
            {
                dbBook.ThumbnailUrl = book.ThumbnailUrl;
                dbBook.PreviewUrl = book.PreviewUrl;
            }
            else
            {
                dbBook.ThumbnailUrl = null;
                dbBook.PreviewUrl = null;
            }

            dbBook.Description = book.Description;
            dbBook.Comments = book.Comments;

            dbBook.Moddate = DateTime.Now; //Force EF to mark the book modified

            /* NOTE:
             * Entity Framework will fill in the Bookid and Ownerid properties for the linked records below.
             * All save operations are conducted in a database transaction. If anything fails, nothing will change.
             */

            //Add the author links

            var addAuthors = AssignedAuthors.Where(a => !dbBook.Booksauthorslinks.Any(o => o.Authorid == a.Id)).ToList();
            foreach (var addAuthor in addAuthors)
            {
                dbBook.Booksauthorslinks.Add(new()
                {
                    Authorid = addAuthor.Id
                });
            }

            var removeAuthors = dbBook.Booksauthorslinks.Where(a => !AssignedAuthors.Any(o => o.Id == a.Authorid)).ToList();

            foreach (var removeAuthor in removeAuthors)
            {
                dbBook.Booksauthorslinks.Remove(removeAuthor);
            }

            //Add the Booklists

            if (AssignedLists == null) throw new ArgumentNullException("AssignedLists is null!");
            foreach (var list in AssignedLists)
            {
                if (dbBook.Bookslistslinks.FirstOrDefault(l => l.Listid == list.Listid) is Bookslistslink listLink)
                {
                    if (listLink.Rank != list.Rank)
                    {
                        listLink.Rank = list.Rank;
                        //listLink.Moddate = DateTime.Now; // Database trigger will handle this
                    }
                }
                else
                {
                    dbBook.Bookslistslinks.Add(new()
                    {
                        Listid = list.Listid,
                        Rank = list.Rank
                    });
                }
            }

            var removeLists = dbBook.Bookslistslinks.Where(l => !AssignedLists.Any(o => o.Listid == l.Listid)).ToList();

            foreach (var removeList in removeLists)
            {
                dbBook.Bookslistslinks.Remove(removeList);
            }

            //Add Genre links

            var addGenres = AssignedGenres.Where(g => !dbBook.Booksgenrelinks.Any(o => o.Genreid == g.Genreid)).ToList();
            foreach (var addGenre in addGenres)
            {
                dbBook.Booksgenrelinks.Add(new()
                {
                    Genreid = addGenre.Genreid
                });
            }

            var removeGenres = dbBook.Booksgenrelinks.Where(g => !AssignedGenres.Any(o => o.Genreid == g.Genreid)).ToList();

            foreach (var removeGenre in removeGenres)
            {
                dbBook.Booksgenrelinks.Remove(removeGenre);
            }

            //_context.Attach(dbBook).State = EntityState.Modified; //Retire this in favor of setting ModDate above for SQL efficiency

            await _context.SaveChangesAsync();

            _logger.LogInformation("BookId: {id} saved", dbBook.Bookid);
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
                    ModelState.AddModelError($"book.{error.property}", error.error);
                }
            }

            if (AssignmentChanges.Any())
            {
                sbErrorMsg.Append("Assignments changed since this form was opened.  Saving will perform the following:\r\n");
                foreach (var (assignType, action, id, name, rank) in AssignmentChanges)
                {
                    if (assignType == AssignType.BookList)
                    {
                        sbErrorMsg.Append($"{assignType} {action} Id: {id} Name: {name} Rank: {rank}\r\n");
                    }
                    else
                    {
                        sbErrorMsg.Append($"{assignType} {action} Id: {id} Name: {name}\r\n");
                    }
                }
            }

            if (sbErrorMsg.Length > 0)
            {
                _logger.LogError(BIRLEventId.DbUpdateConcurrencyException, "Concurrency error while attempting to save book id: {id} ownerid: {owner}", book.Bookid, book.Ownerid);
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
                dbBook =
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

        int idx = book.Title.IndexOf('\n');

        string title = idx == -1 ? book.Title : book.Title.Substring(0, idx - 1);

        return RedirectToPage(ConfirmPage, new BCMessage(DataItems.Book, DataActions.Updated, book.Bookid, book.Ownerid, title));

    }
    private List<ErrorType> HandleBookConcurrency(EntityEntry entry)
    {
        List<ErrorType> errors = [];

        var book = entry.Entity as Book ?? throw new NotSupportedException("Don't know how to handle concurrency conflicts for " +
            entry.Metadata.Name);

        var whatTheDatabaseHasNow = _context.Books.AsNoTracking().FirstOrDefault(p => p.Bookid == book.Bookid && p.Ownerid == book.Ownerid);
        if (whatTheDatabaseHasNow == null) //Book was deleted
        {
            return null;
        }

        var otherUserData = _context.Entry(whatTheDatabaseHasNow);

        foreach (var property in entry.Metadata.GetProperties())
        {
            //var theOriginalValue = entry.Property(property.Name).OriginalValue;
            var otherUserValue = otherUserData.Property(property.Name).CurrentValue;
            var whatIWantedItToBe = entry.Property(property.Name).CurrentValue;

            if (property.Name == nameof(book.Moddate))
            {
                //Sync the ConcurrencyCheck property so the exception is not thrown on next Save,
                //which will then overwrite otherUserData with current entry data
                entry.Property(property.Name).CurrentValue = otherUserValue;
            }
            else if (whatIWantedItToBe != null && otherUserValue != null && !whatIWantedItToBe.Equals(otherUserValue))
            {
                errors.Add(new(property.Name, $"updated to: {otherUserValue}"));
            }
            else if (whatIWantedItToBe == null ^ otherUserValue == null) //one is null and the other is not
            {
                otherUserValue ??= "null";
                errors.Add(new(property.Name, $"updated to: {otherUserValue}"));
            }
        }

        return errors;
    }
}


