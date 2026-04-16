using Oracle.ManagedDataAccess.Client;

namespace BIRL.Pages.Books;

public class AddModel : BaseBooksPageModel
{
    public AddModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService, ILogger<AddModel> logger, IOptionsValues options)
        : base(context, configuration, authorizationService, logger, options) { }

    public IActionResult OnGet()
    {
        _logger.LogInformation("AddBook opened");

        book.Ownerid = ConfigOwner;

        chkBookCover = _options.BookCover;

        AssignedAuthors = [];
        AssignedLists = [];
        AssignedGenres = [];

        jsonAssignedAuthors = "[]";
        jsonAssignedLists = "[]";
        jsonAssignedGenres = "[]";

        return Page();
    }
    public async Task<IActionResult> OnPostSaveAsync()
    {
        book.Ownerid = ConfigOwner;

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

        book.Title = StringOps.Process(book.Title);

        if (!string.IsNullOrWhiteSpace(AcquiredStr)) book.Acquired = DateTime.Parse(AcquiredStr);
        if (!string.IsNullOrWhiteSpace(ReadStr)) book.Read = DateTime.Parse(ReadStr);

        book.Isbn = book.Isbn?.Trim();

        try
        {

            book.Hardcover = chkHardcover ? "X" : null;
            book.Paperback = chkPaperback ? "X" : null;
            book.Kindle = chkKindle ? "X" : null;
            book.Nook = chkNook ? "X" : null;

            /* NOTE:
             * Entity Framework will fill in the Bookid (database-generated) and Ownerid properties for the linked records below.
             * All save operations are conducted in a database transaction. If anything fails, nothing will change.
             */

            //Add the author links

            if (AssignedAuthors == null) throw new ArgumentNullException("AssignedAuthors is null!");
            foreach (var author in AssignedAuthors)
            {
                book.Booksauthorslinks.Add(new()
                {
                    Authorid = author.Id
                });
            }

            //Add the Booklists

            if (AssignedLists == null) throw new ArgumentNullException("AssignedLists is null!");
            foreach (var list in AssignedLists)
            {
                book.Bookslistslinks.Add(new()
                {
                    Listid = list.Listid,
                    Rank = list.Rank,
                });
            }

            //Add Genre links

            if (AssignedGenres == null) throw new ArgumentNullException("AssignedGenres is null!");
            foreach (var genre in AssignedGenres)
            {
                book.Booksgenrelinks.Add(new()
                {
                    Genreid = genre.Genreid
                });
            }

            _context.Books.Add(book);

            await _context.SaveChangesAsync();

            _logger.LogInformation("BookId: {id} saved", book.Bookid);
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

        int idx = book.Title.IndexOf('\n');

        string title = idx == -1 ? book.Title : book.Title.Substring(0, idx - 1);

        return RedirectToPage(ConfirmPage, new BCMessage(DataItems.Book, DataActions.Added, book.Bookid, book.Ownerid, title));

    }
}


