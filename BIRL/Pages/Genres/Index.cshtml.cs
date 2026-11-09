using BIRL.Pages.Reports;
using System.ComponentModel.DataAnnotations;

namespace BIRL.Pages.Genres;

public record GenreNumBooks(int genreId, int numBooks);
public class GenreItem : Genre
{
    [Display(Name = "Books")]
    public int NumBooks { get; set; }
}

public class IndexModel : BasePageModel
{
    public IndexModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService, IOptionsValues options, ILogger<IndexModel> logger)
        : base(context, configuration, authorizationService, options, logger) { }

    //Column names
    const string Id = "Id";
    const string Name = "Name";
    const string Books = "Books";
    const string ModDate = "ModDate";

    public readonly SortColumn[] Cols =
    [
        //new SortColumn(Id, desc, SortType.Numeric),
        new SortColumn(Id, desc),
        new SortColumn(Name, asc),
        new SortColumn(Books, desc),
        new SortColumn(ModDate, desc)
    ];

    public int NumGenres;

    [BindProperty(SupportsGet = true)]
    public string Search { get; set; }

    [BindProperty(SupportsGet = true)]
    public string sortCol { get; set; }

    [BindProperty(SupportsGet = true)]
    public string sortDir { get; set; }

    public GenreItem[] genres;
    public async Task<IActionResult> OnGetAsync()
    {
        IQueryable<GenreItem> qryGenres = _context.Genres
            .LeftJoin(_context.Booksgenrelinks,
            genre => new { genre.Ownerid, genre.Genreid },
            genreLink => new { genreLink.Ownerid, genreLink.Genreid },
            (genre, genreLink) => new { genre, genreLink })
            .GroupBy(x => new { x.genre.Genreid, x.genre.Ownerid })
            .Select(g => new
            {
                g.Key.Genreid,
                g.Key.Ownerid,
                numBooks = g.Count(x => x.genreLink != null)
            })
            .Join(_context.Genres,
            grp => new { grp.Ownerid, grp.Genreid },
            genre => new { genre.Ownerid, genre.Genreid },
            (grp, genre) => new GenreItem
            {
                Genreid = grp.Genreid,
                Genrename = genre.Genrename,
                Ownerid = grp.Ownerid,
                NumBooks = grp.numBooks,
                Moddate = genre.Moddate
            }).OrderBy(g => g.Genrename);

        #region OldQuery
        //IQueryable<GenreItem> qryOld =
        //    from genres in _context.Genres.Select(g => new { g.Genreid, g.Ownerid })
        //    join genreLinks in _context.Booksgenrelinks
        //    on new { genres.Ownerid, genres.Genreid } equals new { genreLinks.Ownerid, genreLinks.Genreid } into linksGrp
        //    from link in linksGrp.DefaultIfEmpty()
        //    select new { genres, link } into genreGrp
        //    group genreGrp by new { genreGrp.genres.Genreid, genreGrp.genres.Ownerid } into grp1
        //    select new
        //    {
        //        grp1.Key.Genreid,
        //        grp1.Key.Ownerid,
        //        numbooks = grp1.Count(g => g.link != null)
        //    } into grp2
        //    join genre in _context.Genres on new { grp2.Genreid, grp2.Ownerid } equals new { genre.Genreid, genre.Ownerid }
        //    orderby genre.Genrename
        //    select new GenreItem
        //    {
        //        GenreId = genre.Genreid,
        //        GenreName = genre.Genrename,
        //        OwnerId = genre.Ownerid,
        //        NumBooks = grp2.numbooks
        //    };
        #endregion

        if (DataOwner != null && !DataOwner.Equals("All"))
        {
            qryGenres = qryGenres.Where(g => g.Ownerid.Equals(DataOwner));
        }

        if (!sortCol.IsEmpty())
        {
            qryGenres = (sortCol, sortDir) switch
            {
                (Id, asc) => qryGenres.OrderBy(l => l.Genreid),
                (Id, desc) => qryGenres.OrderByDescending(l => l.Genreid),
                (Name, asc) => qryGenres.OrderBy(l => l.Genrename),
                (Name, desc) => qryGenres.OrderByDescending(l => l.Genrename),
                (Books, asc) => qryGenres.OrderBy(l => l.NumBooks),
                (Books, desc) => qryGenres.OrderByDescending(l => l.NumBooks),
                (ModDate, asc) => qryGenres.OrderBy(l => l.Moddate),
                (ModDate, desc) => qryGenres.OrderByDescending(l => l.Moddate),
                _ => null
            };
        }

        if (qryGenres is null)
        {
            return NotFound();
        }

        if(!Search.IsEmpty())
        {
            qryGenres = qryGenres.Where(g => g.Genrename.StartsWith(Search));
        }

        _logger.LogInformation("OnGet Genres:\n{sql}", qryGenres.ToQueryString());

        try
        {
            genres = await qryGenres.AsNoTracking().ToArrayAsync();

            NumGenres = genres.Length;
            return Page();
        }
        catch
        {
            return RedirectToPage("/DatabaseDown");
        }

    }
    public async Task<IActionResult> OnPostExportAsync()
    {
        //Build and return an Excel spreadsheet

        if (DataOwner.Equals("All"))
        {
            ShowError("Select a specific user before exporting.");
            return Page();
        }
        else
        {
            await OnGetAsync();

            string header = "Genres";

            return File(Export.ExportExcel(genres, header, User.Identity.Name),
                Export.MIMETypes.Spreadsheet,
                $"{header}.xlsx");

        }
    }

    public PartialViewResult OnGetGenreRowPartial(int id, string owner)
    {
        IQueryable<GenreItem> qryGenres = from g in _context.Genres
                                                 .Where(g => g.Genreid == id && g.Ownerid == owner)
                                                 .Include(g => g.Booksgenrelinks)
                                          select new GenreItem
                                          {
                                              Genreid = g.Genreid,
                                              Genrename = g.Genrename,
                                              Ownerid = g.Ownerid,
                                              NumBooks = g.Booksgenrelinks.Count
                                          };

        if (qryGenres.AsNoTracking().FirstOrDefault() is GenreItem genre)
        {
            return Partial("_GenreRowPartial", genre);
        }

        return null;

    }


}
