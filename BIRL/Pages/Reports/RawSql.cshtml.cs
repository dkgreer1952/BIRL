using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Oracle.ManagedDataAccess.Client;

namespace BIRL.Pages.Reports;

public class RawSqlModel : BasePageModel
{
    public RawSqlModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) : base(context, configuration, authorizationService)
    {
    }

    public List<BirlTitlesandauthor> books { get; set; }
    public void OnGet()
    {
        OracleParameter[] theParam = {
            new(":OwnerId", "Keith"),
            new(":numlists", 2)
        };

        books = _context.BirlTitlesandauthors.FromSqlRaw(
            "select * from birl_titlesandauthors where ownerid = :OwnerId and numlists >= :numlists", theParam
            ).ToList();
    }

}

