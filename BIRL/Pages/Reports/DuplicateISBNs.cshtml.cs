using System.Collections.Generic;
using System.Threading.Tasks;

namespace BIRL.Pages.Reports;

public class DuplicateIsbnItem
{
    private string _authorname;
    public int Bookid { get; set; }
    public string Title { get; set; }
    public string Authorname => _authorname;
    public string Isbn { get; set; }
    public string Ownerid { get; set; }
    public ICollection<Booksauthorslink> Authors
    {
        set
        {
            _authorname = string.Join("; ", value.Select(a => a.Author.Authorname));
        }
    }
}

public class DuplicateISBNsModel : BasePageModel
{
    public List<DuplicateIsbnItem> Items;
    public DuplicateISBNsModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) : base(context, configuration, authorizationService)
    {
    }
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
                                                      }).OrderBy(b => b.Isbn).ThenBy(b => b.Title);



        if (!DataOwner.Equals("All"))
        {
            qryItems = qryItems.Where(o => o.Ownerid.Equals(DataOwner));
        }

        Items = await qryItems.AsNoTracking().ToListAsync();

        return Page();
    }
}
