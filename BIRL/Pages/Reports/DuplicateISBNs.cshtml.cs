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
    public DuplicateISBNsModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService, ILogger<DuplicateISBNsModel> logger)
        : base(context, configuration, authorizationService, logger) { }

    public List<DuplicateIsbnItem> Items;

    public async Task<IActionResult> OnGetAsync()
    {
        IQueryable<DuplicateIsbnItem> qryItems = _context.Books.Where(b => !string.IsNullOrEmpty(b.Isbn))
                                                  .GroupBy(x => new { x.Isbn, x.Ownerid })
                                                  .Where(x => x.Count() > 1)
                                                  .Select(x => new
                                                  {
                                                      x.Key.Isbn,
                                                      x.Key.Ownerid
                                                  }).Join(_context.Books
                                                    .Include(a => a.Booksauthorslinks)
                                                    .ThenInclude(a => a.Author),
                                                       x => x,
                                                       b => new { b.Isbn, b.Ownerid },
                                                      (x, b) => new DuplicateIsbnItem
                                                      {
                                                          Bookid = b.Bookid,
                                                          Title = b.Title,
                                                          Ownerid = b.Ownerid,
                                                          Isbn = b.Isbn,
                                                          Authors = b.Booksauthorslinks
                                                          .Select(b => b.Author.Authorname)
                                                          .OrderBy(a => a).ToArray(),
                                                      }).OrderBy(b => b.Isbn).ThenBy(b => b.Title);

        if (!DataOwner.Equals("All"))
        {
            qryItems = qryItems.Where(o => o.Ownerid.Equals(DataOwner));
        }

        _logger.LogInformation("OnGet DuplicateISBNs:\n{sql}", qryItems.ToQueryString());

        Items = await qryItems.AsNoTracking().ToListAsync();

        return Page();
    }
}
