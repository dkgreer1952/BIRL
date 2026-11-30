using Microsoft.EntityFrameworkCore.ChangeTracking;
using Oracle.ManagedDataAccess.Client;
using System.Data;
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
                                 where l.Bookid.Equals(Book.Bookid) && l.Ownerid.Equals(Book.Ownerid)
                                 orderby l.Author.Role != null, l.Author.Role, l.Author.Authorname
                                 select new Authors(l.Author);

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

        Book = _context.Books.AsNoTracking().Where(b => b.Ownerid == OwnerId && b.Bookid == BookID).FirstOrDefault();

        if (Book is null)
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

        chkHardcover = !Book.Hardcover.IsEmpty() && Book.Hardcover.Equals("X");
        chkPaperback = !Book.Paperback.IsEmpty() && Book.Paperback.Equals("X");
        chkKindle = !Book.Kindle.IsEmpty() && Book.Kindle.Equals("X");
        chkNook = !Book.Nook.IsEmpty() && Book.Nook.Equals("X");

        AcquiredStr = Book?.Acquired is null ? string.Empty : ((DateTime)Book.Acquired).ToShortDateString();
        ReadStr = Book?.Read is null ? string.Empty : ((DateTime)Book.Read).ToShortDateString();

        await GetAssignmentsAsync();

        if (Book.BookCover != null)
        {
            BookCover.bookCoverBase64 = Convert.ToBase64String(Book.BookCover);
            BookCover.bookLink = Book.PreviewUrl;
            BookCover.Size = Book.BookCover.Length;
        }

        return Page();
    }

    public async Task<IActionResult> OnPostSaveAsync()
    {
        //Explicitly load the linking (assignment) tables, and their respective reference table
        _context.Entry(Book)
            .Collection(b => b.Booksauthorslinks).Load(); //Required in order to save assignments

        foreach (var link in Book.Booksauthorslinks)
        {
            _context.Entry(link)
                .Reference(l => l.Author).Load(); //For concurrency exception diagnostics only
        }

        _context.Entry(Book)
            .Collection(b => b.Bookslistslinks).Load(); //Required in order to save assignments

        foreach (var link in Book.Bookslistslinks)
        {
            _context.Entry(link)
                .Reference(l => l.List).Load(); //For concurrency exception diagnostics only
        }

        _context.Entry(Book)
            .Collection(b => b.Booksgenrelinks).Load(); //Required in order to save assignments

        foreach (var link in Book.Booksgenrelinks)
        {
            _context.Entry(link)
                .Reference(l => l.Genre).Load(); //For concurrency exception diagnostics only
        }

        RebuildAssignments();

        if (BookCover.bookCoverBase64 != null)
        {
            Book.BookCover = Convert.FromBase64String(BookCover.bookCoverBase64);
        }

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

        try
        {
            _context.Attach(Book).State = EntityState.Modified;

            Book.Title = Book.Title.CleanQuotes();
            Book.Description = Book.Description?.CleanQuotes();

            Book.Hardcover = chkHardcover ? "X" : null;
            Book.Paperback = chkPaperback ? "X" : null;
            Book.Kindle = chkKindle ? "X" : null;
            Book.Nook = chkNook ? "X" : null;

            if (!string.IsNullOrWhiteSpace(AcquiredStr)) Book.Acquired = DateTime.Parse(AcquiredStr);
            if (!string.IsNullOrWhiteSpace(ReadStr)) Book.Read = DateTime.Parse(ReadStr);

            Book.Isbn = Book.Isbn?.Trim();

            /* NOTE:
             * Entity Framework will fill in the Bookid and Ownerid properties for the linked records below.
             * All save operations are conducted in a database transaction. If anything fails, nothing will change.
             */

            //Process the author links

            var addAuthors = AssignedAuthors.Where(a => !Book.Booksauthorslinks.Any(o => o.Authorid == a.Id)).ToList();
            foreach (var addAuthor in addAuthors)
            {
                Book.Booksauthorslinks.Add(new()
                {
                    Authorid = addAuthor.Id
                });

                AssignmentChanges.Add(new()
                {
                    assignType = AssignType.Author,
                    action = AssignAction.Add,
                    id = addAuthor.Id,
                    name = addAuthor.Name
                });
            }

            var removeAuthors = Book.Booksauthorslinks.Where(a => !AssignedAuthors.Any(o => o.Id == a.Authorid)).ToList();
            foreach (var removeAuthor in removeAuthors)
            {
                Book.Booksauthorslinks.Remove(removeAuthor);

                AssignmentChanges.Add(new()
                {
                    assignType = AssignType.Author,
                    action = AssignAction.Delete,
                    id = removeAuthor.Authorid,
                    name = removeAuthor.Author.Authorname
                });
            }

            //Process the Booklists

            if (AssignedLists == null) throw new ArgumentNullException("AssignedLists is null!");
            foreach (var list in AssignedLists)
            {
                if (Book.Bookslistslinks.FirstOrDefault(l => l.Listid == list.Listid) is Bookslistslink listLink)
                {
                    if (listLink.Rank != list.Rank)
                    {
                        listLink.Rank = list.Rank;
                        //listLink.Moddate = DateTime.Now; // Database trigger will handle this

                        AssignmentChanges.Add(new()
                        {
                            assignType = AssignType.BookList,
                            action = AssignAction.Change,
                            id = list.Listid,
                            name = list.ListName,
                            rank = list.Rank,
                        });
                    }
                }
                else
                {
                    Book.Bookslistslinks.Add(new()
                    {
                        Listid = list.Listid,
                        Rank = list.Rank
                    });

                    AssignmentChanges.Add(new()
                    {
                        assignType = AssignType.BookList,
                        action = AssignAction.Add,
                        id = list.Listid,
                        name = list.ListName,
                        rank = list.Rank
                    });
                }
            }

            var removeLists = Book.Bookslistslinks.Where(l => !AssignedLists.Any(o => o.Listid == l.Listid)).ToList();
            foreach (var removeList in removeLists)
            {
                Book.Bookslistslinks.Remove(removeList);

                AssignmentChanges.Add(new()
                {
                    assignType = AssignType.BookList,
                    action = AssignAction.Delete,
                    id = removeList.Listid,
                    name = removeList.List.Listname,
                    rank = removeList.Rank
                });
            }

            //Procss the Genre links

            var addGenres = AssignedGenres.Where(g => !Book.Booksgenrelinks.Any(o => o.Genreid == g.Genreid)).ToList();
            foreach (var addGenre in addGenres)
            {
                Book.Booksgenrelinks.Add(new()
                {
                    Genreid = addGenre.Genreid
                });

                AssignmentChanges.Add(new()
                {
                    assignType = AssignType.Genre,
                    action = AssignAction.Add,
                    id = addGenre.Genreid,
                    name = addGenre.Genrename
                });
            }

            var removeGenres = Book.Booksgenrelinks.Where(g => !AssignedGenres.Any(o => o.Genreid == g.Genreid)).ToList();
            foreach (var removeGenre in removeGenres)
            {
                Book.Booksgenrelinks.Remove(removeGenre);

                AssignmentChanges.Add(new()
                {
                    assignType = AssignType.Genre,
                    action = AssignAction.Delete,
                    id = removeGenre.Genreid,
                    name = removeGenre.Genre.Genrename
                });
            }

            if (NoUpdateModDate)
            {
                await _context.Database.ExecuteSqlRawAsync("ALTER TRIGGER TRG_EDITBOOKID DISABLE");
                await _context.SaveChangesAsync();
                await _context.Database.ExecuteSqlRawAsync("ALTER TRIGGER TRG_EDITBOOKID ENABLE");
            }
            else
            {
                await _context.SaveChangesAsync();
            }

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
                    ModelState.AddModelError($"book.{error.property}", error.error);
                }
            }

            if (AssignmentChanges.Count > 0)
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
                Type theType = otherUserValue.GetType();
                if (theType.Name == "DateTime")
                {
                    DateTime theDate = (DateTime)otherUserValue;
                    errors.Add(new(property.Name, $"Database: {theDate.ToShortDateString()}"));
                }
                else
                {
                    errors.Add(new(property.Name, $"Database: {otherUserValue}"));
                }
            }
            else if (whatIWantedItToBe == null ^ otherUserValue == null) //one is null and the other is not
            {
                otherUserValue ??= "null";
                Type theType = otherUserValue.GetType();
                if (theType.Name == "DateTime")
                {
                    DateTime theDate = (DateTime)otherUserValue;
                    errors.Add(new(property.Name, $"Database: {theDate.ToShortDateString()}"));
                }
                else
                {
                    errors.Add(new(property.Name, $"Database: {otherUserValue}"));
                }
            }
        }

        return errors;
    }
}


