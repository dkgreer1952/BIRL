using Microsoft.AspNetCore.Mvc.Rendering;

namespace BIRL.Pages;

[AllowAnonymous]
public class IndexModel : BasePageModel
{
    public IndexModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) : base(context, configuration, authorizationService)
    {
    }

    public int NumBooks;
    public int NumAuthors;
    public int NumLists;
    public int NumGenres;

    public string ReadPercentage;

    public DateTime dtRecentActivity;

    public string Environment { get; set; }
    public string Version { get; set; }

    public SelectList DataOwners { get; set; }
    public IList<ActivityLog> TheLog { get; set; }

    public void OnGet()
    {
        Environment = _settings.Environment;
        Version = _settings.Version;

        if (!string.IsNullOrEmpty(ErrorMsg))
            return;

        if (DataOwner is not null)
        {
            if (!DataOwner.Equals("All"))
            {
                NumBooks = _context.Books.Count(o => o.Ownerid.Equals(DataOwner));
                NumAuthors = _context.Authors.Count(o => o.Ownerid.Equals(DataOwner));
                NumLists = _context.Lists.Count(o => o.Ownerid.Equals(DataOwner));
                NumGenres = _context.Genres.Count(o => o.Ownerid.Equals(DataOwner));

                var qryOwnedBooks = _context.Books.Where(o => o.Ownerid.Equals(DataOwner) && o.Acquired.HasValue);
                double ownedBooks = qryOwnedBooks.Count();
                double percent = 0;

                if (ownedBooks > 0)
                {
                    double readBooks = qryOwnedBooks.Count(r => r.Read.HasValue);
                    percent = readBooks / ownedBooks * 100.0;
                }
                ReadPercentage = $"{percent:F1}%";

                if (_context.Books.Where(b => b.Ownerid.Equals(DataOwner))
                    .OrderByDescending(b => b.Moddate)
                    .FirstOrDefault() is Book book)
                {
                    dtRecentActivity = book.Moddate.Value;
                }
            }
            else
            {
                NumBooks = _context.Books.Count();
                NumAuthors = _context.Authors.Count();
                NumLists = _context.Lists.Count();
                NumGenres = _context.Genres.Count();
            }
        }
        else
        {
            NumBooks = NumAuthors = NumLists = NumGenres = 0;
        }

        var qryDataOwner = from o in _context.Options
                           where o.Configcategory.Equals("FILTER") && o.ConfigKey.Equals("BOOKS")
                           orderby o.Ownerid
                           select o.Ownerid;

        DataOwners = new SelectList(qryDataOwner.ToList());

        TheLog = _context.ActivityLogs.OrderByDescending(l => l.Id).ToList();

    }

    public void OnPost()
    {
        OnGet();
    }
}
