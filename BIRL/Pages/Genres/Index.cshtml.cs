using System.Threading.Tasks;

namespace BIRL.Pages.Genres;

public class IndexModel : BasePageModel
{
    public int NumGenres;
    public IndexModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) : base(context, configuration, authorizationService)
    {
    }

    public Genre[] genres;
    public async Task<IActionResult> OnGetAsync()
    {
        IQueryable<Genre> qryGenres = from g in _context.Genres
                                              orderby g.Genrename, g.Ownerid
                                              select g;

        if (!DataOwner.Equals("All"))
        {
            qryGenres = qryGenres.Where(g => g.Ownerid.Equals(DataOwner));
        }
        else
        {
            qryGenres = qryGenres.Where(g => !g.Ownerid.Equals("TEMPLATE"));
        }

        genres = await qryGenres.AsNoTracking().ToArrayAsync();

        NumGenres = genres.Length;

        return Page();
    }
}
