namespace BIRL.Pages.Reports;

public class DuplicateTitleItem
{
    public int Bookid { get; set; }
    public string Title { get; set; }
    public string Authorname { get; set; }
    public string Edition { get; set; }
    public string Firstpublished { get; set; }
    public DateTime? Acquired { get; set; }
    public string Isbn { get; set; }
    public string Ownerid { get; set; }

}

public class DuplicateTitlesModel : BasePageModel
{
    public DuplicateTitlesModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService, IOptionsValues options, ILogger<DuplicateTitlesModel> logger)
        : base(context, configuration, authorizationService, options, logger) { }

    public List<DuplicateTitleItem> Items;

    public async Task<IActionResult> OnGetAsync()
    {
        /*
         
            LINQ generated query:

            SELECT "b0"."BOOKID" "Bookid", "b0"."TITLE" "Title", "b0"."OWNERID" "Ownerid", "b0"."EDITION" "Edition", "b0"."FIRSTPUBLISHED" "Firstpublished", "b0"."ACQUIRED" "Acquired", "b0"."ISBN" "Isbn", "b0"."AUTHORNAME" "Authorname"
            FROM (
                SELECT "b"."TITLE" "Title", "b"."OWNERID" "Ownerid", "b"."AUTHORNAME" "Authorname"
                FROM "BIRL"."BIRL_TITLESANDAUTHORS" "b"
                GROUP BY "b"."TITLE", "b"."OWNERID", "b"."AUTHORNAME"
                HAVING COUNT(*) > 1
            ) "b1"
            CROSS APPLY "BIRL"."BIRL_TITLESANDAUTHORS" "b0"
            WHERE (((((("b0"."TITLE" = "b1"."Title") AND ("b0"."OWNERID" = "b1"."Ownerid"))) AND ((("b0"."AUTHORNAME" = "b1"."Authorname") OR ("b0"."AUTHORNAME" IS NULL AND "b1"."Authorname" IS NULL))))) AND ("b0"."OWNERID" = :DataOwner_0))
            ORDER BY "b1"."Title"

            Fluent generated query:

            SELECT "b0"."BOOKID" "Bookid", "b0"."TITLE" "Title", "b0"."OWNERID" "Ownerid", "b0"."EDITION" "Edition", "b0"."FIRSTPUBLISHED" "Firstpublished", "b0"."ACQUIRED" "Acquired", "b0"."ISBN" "Isbn", "b0"."AUTHORNAME" "Authorname"
            FROM (
                SELECT "b"."TITLE" "Title", "b"."OWNERID" "Ownerid", "b"."AUTHORNAME" "Authorname"
                FROM "BIRL"."BIRL_TITLESANDAUTHORS" "b"
                GROUP BY "b"."TITLE", "b"."OWNERID", "b"."AUTHORNAME"
                HAVING COUNT(*) > 1
            ) "b1"
            INNER JOIN "BIRL"."BIRL_TITLESANDAUTHORS" "b0" ON (((("b1"."Title" = "b0"."TITLE") AND ("b1"."Ownerid" = "b0"."OWNERID"))) AND ((("b1"."Authorname" = "b0"."AUTHORNAME") OR ("b1"."Authorname" IS NULL AND "b0"."AUTHORNAME" IS NULL))))
            WHERE "b0"."OWNERID" = :DataOwner_0
            ORDER BY "b0"."TITLE"
         */

        //LINQ (aka query syntax)

        //Find the records we want...
        var qryItems = from book in _context.BirlTitlesandauthors
                       group book by new { book.Title, book.Ownerid, book.Authorname }
                       into grp
                       where grp.Count() > 1
                       select new
                       {
                           grp.Key.Title,
                           grp.Key.Ownerid,
                           grp.Key.Authorname
                       } into grp
                       //...and join them to the table
                       from row in _context.BirlTitlesandauthors
                       where row.Title == grp.Title && row.Ownerid == grp.Ownerid && row.Authorname == grp.Authorname
                       orderby grp.Title
                       select new DuplicateTitleItem
                       {
                           Bookid = row.Bookid,
                           Title = row.Title,
                           Ownerid = row.Ownerid,
                           Edition = row.Edition,
                           Firstpublished = row.Firstpublished,
                           Acquired = row.Acquired,
                           Isbn = row.Isbn,
                           Authorname = row.Authorname
                       };


        // Alternative Fluent API (aka method syntax) implementation.

        //IQueryable<DuplicateTitleItem> qryItems = _context.BirlTitlesandauthors
        //                                          .GroupBy(x => new { x.Title, x.Ownerid, x.Authorname })
        //                                          .Where(x => x.Count() > 1)
        //                                          .Select(x => new
        //                                          {
        //                                              x.Key.Title,
        //                                              x.Key.Ownerid,
        //                                              x.Key.Authorname
        //                                          }).Join(_context.BirlTitlesandauthors,
        //                                               x => x,
        //                                               b => new { b.Title, b.Ownerid, b.Authorname },
        //                                               (x, b) => new DuplicateTitleItem
        //                                               {
        //                                                   Bookid = b.Bookid,
        //                                                   Title = b.Title,
        //                                                   Ownerid = b.Ownerid,
        //                                                   Edition = b.Edition,
        //                                                   Firstpublished = b.Firstpublished,
        //                                                   Acquired = b.Acquired,
        //                                                   Isbn = b.Isbn,
        //                                                   Authorname = b.Authorname
        //                                               }).OrderBy(b => b.Title); ;


        if (!DataOwner.Equals("All"))
        {
            qryItems = qryItems.Where(o => o.Ownerid.Equals(DataOwner));
        }

        _logger.LogInformation("OnGet DuplicateTitles:\n{sql}", qryItems.ToQueryString());

        Items = await qryItems.AsNoTracking().ToListAsync();

        return Page();
    }
}
