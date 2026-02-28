using BIRL.Pages.Reports;

namespace BIRL.Pages.Genres;

public class GenreItem
{
    public int GenreId { get; set; }
    public string GenreName { get; set; }
    public int NumBooks { get; set; }
    public string OwnerId { get; set; }
}

public class IndexModel : BasePageModel
{
    public IndexModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService, IOptionsValues options, ILogger<IndexModel> logger)
        : base(context, configuration, authorizationService, options, logger) { }

    public int NumGenres;

    public const string GenreId_Asc_Sort = "GenreId_Asc_Sort";
    public const string GenreId_Desc_Sort = "GenreId_Desc_Sort";
    public const string GenreName_Asc_Sort = "GenreName_Asc_Sort";
    public const string GenreName_Desc_Sort = "GenreName_Desc_Sort";
    public const string NumBooks_Asc_Sort = "NumBooks_Asc_Sort";
    public const string NumBooks_Desc_Sort = "NumBooks_Desc_Sort";

    public string GenreIdSort { get; set; } = GenreId_Desc_Sort;
    public string GenreNameSort { get; set; } = GenreName_Asc_Sort;
    public string NumBooksSort { get; set; } = NumBooks_Desc_Sort;

    [BindProperty(SupportsGet = true)]
    public string sortOrder { get; set; }

    public GenreItem[] genres;
    public GenreItem genre;
    public async Task<IActionResult> OnGetAsync()
    {
        //IQueryable<GenreItem> qryGenre = from g in _context.Genres
        //                                 orderby g.Genrename, g.Ownerid
        //                                 select new GenreItem
        //                                 {
        //                                     GenreId = g.Genreid,
        //                                     GenreName = g.Genrename,
        //                                     OwnerId = g.Ownerid,
        //                                     NumBooks = g.Booksgenrelinks.Count
        //                                 };

        IQueryable<GenreItem> qryGenre =
            from genres in _context.Genres.Select(g => new { g.Genreid, g.Ownerid })
            join genreLinks in _context.Booksgenrelinks
            on new { genres.Ownerid, genres.Genreid } equals new { genreLinks.Ownerid, genreLinks.Genreid } into linksGrp
            from link in linksGrp.DefaultIfEmpty()
            select new { genres, link } into genreGrp
            group genreGrp by new { genreGrp.genres.Genreid, genreGrp.genres.Ownerid } into grp1
            select new
            {
                grp1.Key.Genreid,
                grp1.Key.Ownerid,
                numbooks = grp1.Count(g => g.link != null)
            } into grp2
            join genre in _context.Genres on new { grp2.Genreid, grp2.Ownerid } equals new { genre.Genreid, genre.Ownerid }
            orderby genre.Genrename
            select new GenreItem
            {
                GenreId = genre.Genreid,
                GenreName = genre.Genrename,
                OwnerId = genre.Ownerid,
                NumBooks = grp2.numbooks
            };

        if (!DataOwner.Equals("All"))
        {
            qryGenre = qryGenre.Where(g => g.OwnerId.Equals(DataOwner));
        }

        if (!string.IsNullOrEmpty(sortOrder))
        {

            //Toggle the column sort direction if the same column was clicked.  Set all others to asc sort.

            GenreIdSort = sortOrder == GenreId_Desc_Sort ? GenreId_Asc_Sort : GenreId_Desc_Sort;
            GenreNameSort = sortOrder == GenreName_Asc_Sort ? GenreName_Desc_Sort : GenreName_Asc_Sort;
            NumBooksSort = sortOrder == NumBooks_Desc_Sort ? NumBooks_Asc_Sort : NumBooks_Desc_Sort;

            qryGenre = sortOrder switch
            {
                GenreId_Asc_Sort => qryGenre.OrderBy(l => l.GenreId),
                GenreId_Desc_Sort => qryGenre.OrderByDescending(l => l.GenreId),
                GenreName_Asc_Sort => qryGenre.OrderBy(l => l.GenreName),
                GenreName_Desc_Sort => qryGenre.OrderByDescending(l => l.GenreName),
                NumBooks_Asc_Sort => qryGenre.OrderBy(l => l.NumBooks),
                NumBooks_Desc_Sort => qryGenre.OrderByDescending(l => l.NumBooks),

                _ => null //sortOrder parameter is invalid
            };
        }

        if (qryGenre is null)
        {
            return NotFound();
        }

        _logger.LogInformation("OnGet Genres:\n{sql}", qryGenre.ToQueryString());

        genres = await qryGenre.AsNoTracking().ToArrayAsync();

        NumGenres = genres.Length;

        return Page();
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
        IQueryable<GenreItem> qryGenre = from g in _context.Genres
                                                 .Where(g => g.Genreid == id && g.Ownerid == owner)
                                                 .Include(g => g.Booksgenrelinks)
                                         select new GenreItem
                                         {
                                             GenreId = g.Genreid,
                                             GenreName = g.Genrename,
                                             OwnerId = g.Ownerid,
                                             NumBooks = g.Booksgenrelinks.Count
                                         };
        genre = qryGenre.AsNoTracking().FirstOrDefault();

        return Partial("_GenreRowPartial", genre);
    }


}
