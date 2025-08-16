namespace BIRL.Pages.Reports;

public class DuplicateIsbnItem
{
    public int Bookid { get; set; }
    public string Title { get; set; }
    public string[] Authors { get; set; }
    public string Isbn { get; set; }
    public string Ownerid { get; set; }
}

public class DuplicateISBNsModel : BasePageModel
{
    public DuplicateISBNsModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService, IOptionsValues options, ILogger<DuplicateISBNsModel> logger)
        : base(context, configuration, authorizationService, options, logger) { }

    public List<DuplicateIsbnItem> Items;

    public async Task<IActionResult> OnGetAsync()
    {

        IQueryable<DuplicateIsbnItem> qryItems = from books in _context.Books
                                                 where books.Isbn != null
                                                 group books by new { books.Isbn, books.Ownerid } into isbnGrp
                                                 where isbnGrp.Count() > 1
                                                 select new
                                                 {
                                                     isbnGrp.Key.Isbn,
                                                     isbnGrp.Key.Ownerid
                                                 } into grp
                                                 join book in _context.Books on new { grp.Isbn, grp.Ownerid } equals new { book.Isbn, book.Ownerid }
                                                 orderby book.Isbn, book.Title
                                                 select new DuplicateIsbnItem
                                                 {
                                                     Bookid = book.Bookid,
                                                     Title = book.Title,
                                                     Ownerid = book.Ownerid,
                                                     Isbn = book.Isbn,
                                                     Authors = book.Booksauthorslinks
                                                     .Select(b => b.Author.Authorname)
                                                     .OrderBy(a => a).ToArray()
                                                 };

        if (!DataOwner.Equals("All"))
        {
            qryItems = qryItems.Where(o => o.Ownerid.Equals(DataOwner));
        }

        _logger.LogInformation("OnGet DuplicateISBNs:\n{sql}", qryItems.ToQueryString());

        Items = await qryItems.AsNoTracking().ToListAsync();

        return Page();
    }

    /* Generated sql...
    SELECT "b0"."BOOKID", "b0"."TITLE", "b0"."OWNERID", "b0"."ISBN", "b1"."Isbn", "b1"."Ownerid", "s"."AUTHORNAME", "s"."BOOKID", "s"."AUTHORID", "s"."OWNERID", "s"."AUTHORID0", "s"."OWNERID0"
    FROM (
        SELECT "b"."ISBN" "Isbn", "b"."OWNERID" "Ownerid"
        FROM "BIRL"."BOOKS" "b"
        WHERE "b"."ISBN" IS NOT NULL
        GROUP BY "b"."ISBN", "b"."OWNERID"
        HAVING COUNT(*) > 1
    ) "b1"
    INNER JOIN "BIRL"."BOOKS" "b0" ON (((("b1"."Isbn" = "b0"."ISBN") OR ("b1"."Isbn" IS NULL AND "b0"."ISBN" IS NULL))) AND ("b1"."Ownerid" = "b0"."OWNERID"))
    LEFT JOIN (
        SELECT "a"."AUTHORNAME", "b2"."BOOKID", "b2"."AUTHORID", "b2"."OWNERID", "a"."AUTHORID" "AUTHORID0", "a"."OWNERID" "OWNERID0"
        FROM "BIRL"."BOOKSAUTHORSLINK" "b2"
        INNER JOIN "BIRL"."AUTHORS" "a" ON (("b2"."AUTHORID" = "a"."AUTHORID") AND ("b2"."OWNERID" = "a"."OWNERID"))
    ) "s" ON (("b0"."BOOKID" = "s"."BOOKID") AND ("b0"."OWNERID" = "s"."OWNERID"))
    WHERE "b0"."OWNERID" = :DataOwner_0
    ORDER BY "b0"."ISBN", "b0"."TITLE", "b1"."Isbn", "b1"."Ownerid", "b0"."BOOKID", "b0"."OWNERID", "s"."AUTHORNAME", "s"."BOOKID", "s"."AUTHORID", "s"."OWNERID", "s"."AUTHORID0"
     */

    //IQueryable<DuplicateIsbnItem> qryItems = _context.Books.Where(b => !string.IsNullOrEmpty(b.Isbn))
    //                                          .GroupBy(x => new { x.Isbn, x.Ownerid })
    //                                          .Where(x => x.Count() > 1)
    //                                          .Select(x => new
    //                                          {
    //                                              x.Key.Isbn,
    //                                              x.Key.Ownerid
    //                                          }).Join(_context.Books
    //                                            .Include(a => a.Booksauthorslinks)
    //                                            .ThenInclude(a => a.Author),
    //                                               x => x,
    //                                               b => new { b.Isbn, b.Ownerid },
    //                                              (x, b) => new DuplicateIsbnItem
    //                                              {
    //                                                  Bookid = b.Bookid,
    //                                                  Title = b.Title,
    //                                                  Ownerid = b.Ownerid,
    //                                                  Isbn = b.Isbn,
    //                                                  Authors = b.Booksauthorslinks
    //                                                  .Select(b => b.Author.Authorname)
    //                                                  .OrderBy(a => a).ToArray(),
    //                                              }).OrderBy(b => b.Isbn).ThenBy(b => b.Title);

}
