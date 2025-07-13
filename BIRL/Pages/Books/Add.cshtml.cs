using Oracle.ManagedDataAccess.Client;

namespace BIRL.Pages.Books;

public class AddModel : BaseBooksPageModel
{
    public AddModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService, ILogger<AddModel> logger, IOptionsValues options)
        : base(context, configuration, authorizationService, logger, options) { }

    public IActionResult OnGet()
    {
        _logger.LogInformation("AddBook opened");

        Book.Ownerid = ConfigOwner;

        chkBookCover = _options.BookCover;

        return Page();
    }
    public async Task<IActionResult> OnPostSaveAsync()
    {
        Book.Ownerid = ConfigOwner;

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

            if (AssignedAuthors == null) throw new ArgumentNullException("AssignedAuthors is null!");
            foreach (var author in AssignedAuthors)
            {
                _context.Booksauthorslinks.Add(new Booksauthorslink
                {
                    Bookid = Book.Bookid,
                    Authorid = author.Id,
                    Ownerid = Book.Ownerid
                });
            }

            //Add the Booklists

            if (AssignedLists == null) throw new ArgumentNullException("AssignedLists is null!");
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

            if (AssignedGenres == null) throw new ArgumentNullException("AssignedGenres is null!");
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

            _logger.LogInformation("BookId: {id} saved", Book.Bookid);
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

                _logger.LogError(BIRLEventId.DbUpdateException, exInner.Message + " Details: {details}", exInner.InnerException?.Message);
            }
            else
            {
                ShowError(ex.Message, ex.InnerException?.Message);
                _logger.LogError(BIRLEventId.DbUpdateException, ex.Message + " Details: {details}", ex.InnerException?.Message);
            }

            return Page();

        }

        int idx = Book.Title.IndexOf('\n');

        string title = idx == -1 ? Book.Title : Book.Title.Substring(0, idx - 1);

        return RedirectToPage("/ConfirmDatabaseOperation", new BCMessage { Item = DataItems.Book, Action = DataActions.Added, Id = Book.Bookid, Owner = Book.Ownerid, Message = title });

    }
}


