using Oracle.ManagedDataAccess.Client;
using System.Text.Json;

namespace BIRL.Pages.Books;

public class EditModel : BaseBooksPageModel
{
    public EditModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService, ILogger<EditModel> logger, IOptionsValues options)
        : base(context, configuration, authorizationService, logger, options) { }

    private async Task GetAssignmentsAsync()
    {
        var qryAssignedAuthors = from l in _context.Booksauthorslinks
                                   .Include(l => l.Author).AsNoTracking()
                                 where l.Bookid.Equals(Book.Bookid) && l.Ownerid.Equals(Book.Ownerid)
                                 orderby l.Author.Authorname
                                 select new Authors { Id = l.Authorid, Name = l.Author.Authorname, OwnerId = l.Ownerid };

        AssignedAuthors = await qryAssignedAuthors.ToListAsync();

        jsonAssignedAuthors = JsonSerializer.Serialize(AssignedAuthors);

        var qryAssignedLists = from l in _context.Bookslistslinks
                               .Include(l => l.List).AsNoTracking()
                               where l.Bookid.Equals(Book.Bookid) && l.Ownerid.Equals(Book.Ownerid)
                               orderby l.List.Listname
                               select new Booklist(l.List, l.Rank, false, false);

        AssignedLists = await qryAssignedLists.ToListAsync();

        jsonAssignedLists = JsonSerializer.Serialize(AssignedLists);

        var qryAssignedGenres = from g in _context.Booksgenrelinks
                                  .Include(g => g.Genre).AsNoTracking()
                                where g.Bookid.Equals(Book.Bookid) && g.Ownerid.Equals(Book.Ownerid)
                                orderby g.Genre.Genrename
                                select g.Genre;

        AssignedGenres = await qryAssignedGenres.ToListAsync();

        jsonAssignedGenres = JsonSerializer.Serialize(AssignedGenres);

    }

    public async Task<IActionResult> OnGetAsync(int BookID, string OwnerId)
    {
        _logger.LogInformation("Edit Book id={id}, owner={owner}", BookID, OwnerId);

        _options.Initialize(ConfigOwner);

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

    private async Task<bool> BookExistsAsync(int BookID, string ownerId)
    {
        return await _context.Books.AnyAsync(b => b.Bookid.Equals(BookID) && b.Ownerid.Equals(ownerId));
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

        //Check the record in the database to make sure it hasn't been updated since this form was loaded
        if (_context.Books.AsNoTracking().Where(b => b.Bookid == Book.Bookid && b.Ownerid == Book.Ownerid).FirstOrDefault()
            is Book currentBook && currentBook.Moddate > Book.Moddate)
        {
            ShowError("This record has been updated since this form was loaded. Cancel this form and re-edit.");
            return Page();
        }

        Book.Title = StringOps.Process(Book.Title);

        if (!string.IsNullOrWhiteSpace(AcquiredStr)) Book.Acquired = DateTime.Parse(AcquiredStr);
        if (!string.IsNullOrWhiteSpace(ReadStr)) Book.Read = DateTime.Parse(ReadStr);

        Book.Isbn = Book.Isbn?.Trim();

        Book.Moddate = DateTime.Now;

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
                if (OriginalAuthors.Find(a => a.Authorid.Equals(author.Id)) is null)
                {
                    _context.Booksauthorslinks.Add(new Booksauthorslink
                    {
                        Bookid = Book.Bookid,
                        Authorid = author.Id,
                        Ownerid = Book.Ownerid
                    });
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
                    if (FindList.Rank != list.Rank)
                    {
                        FindList.Rank = list.Rank;
                        FindList.Moddate = DateTime.Now;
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
            if (!await BookExistsAsync(Book.Bookid, Book.Ownerid))
            {
                ShowError($"BookID: {Book.Bookid} was deleted by another process.", ex.Message);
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
                    ShowError("Book not saved.  Integrity constraint violated.", exInner.InnerException?.Message);
                }
                else
                {
                    ShowError(exInner.Message, exInner.InnerException?.Message);
                }

                _logger.LogError(BIRLEventId.DbUpdateException, exInner, exInner.Message + " Details: {details}", exInner.InnerException?.Message);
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

        return RedirectToPage("/ConfirmDatabaseOperation", new { Item = DataItems.Book, Action = DataActions.Updated, Id = Book.Bookid, Owner = Book.Ownerid, Message = title });

    }
}


