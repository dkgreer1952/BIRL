
using Oracle.ManagedDataAccess.Client;

namespace BIRL.Pages.Configuration;


[BindProperties]
public class OptionsModel : BasePageModel
{
    public OptionsModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService)
        : base(context, configuration, authorizationService) { }

    public string FormOwner { get; set; }
    public bool chkDescriptions { get; set; }
    public bool chkQueries { get; set; }
    public bool chkBookCover { get; set; }
    public string Banner { get; set; }

    public async Task<IActionResult> OnGetAsync()
    {
        //If you're not an Administrator, you can only edit your own sorting values
        FormOwner = User.IsInRole(Constants.AdministratorsRole) ? ConfigOwner : User.Identity.Name.ToUpper();

        //Options
        IQueryable<Option> qryOptions = from o in _context.Options
                                        where o.Configcategory.Equals("OPTION")
                                        && o.Ownerid.Equals(FormOwner)
                                        select o;

        var ShowDescriptions = await qryOptions.Where(o => o.ConfigKey == "DESCPOPUP").FirstOrDefaultAsync();

        chkDescriptions = ShowDescriptions is not null && ShowDescriptions.ConfigValue == "X";

        var ShowQueries = await qryOptions.Where(o => o.ConfigKey == "QUERYPOPUP").FirstOrDefaultAsync();

        chkQueries = ShowQueries is not null && ShowQueries.ConfigValue == "X";

        var ShowBookCover = await qryOptions.Where(o => o.ConfigKey == "BOOKCOVER").FirstOrDefaultAsync();

        chkBookCover = ShowBookCover is not null && ShowBookCover.ConfigValue == "X";

        var qryBanner = from o in _context.Options
                                       where o.Configcategory.Equals("OPTION")
                                       && o.ConfigKey.Equals("BANNER")
                                       && o.Ownerid.Equals("ALL")
                                       select o.ConfigValue;

        Banner = await qryBanner.FirstOrDefaultAsync();

        return Page();

    }

    public async Task<IActionResult> OnPostSaveAsync()
    {
        try
        {
            //Save the options

            IQueryable<Option> qryOptions = from o in _context.Options
                                            where o.Configcategory.Equals("OPTION")
                                            && o.Ownerid.Equals(FormOwner)
                                            select o;

            if (qryOptions.Where(o => o.ConfigKey == "DESCPOPUP").FirstOrDefault() is Option ShowDescriptions)
            {
                ShowDescriptions.ConfigValue = chkDescriptions ? "X" : null;
            }
            else
            {
                _context.Options.Add(new Option
                {
                    Configcategory = "OPTION",
                    ConfigKey = "DESCPOPUP",
                    ConfigValue = chkDescriptions ? "X" : null,
                    Ownerid = FormOwner
                });
            }

            if (qryOptions.Where(o => o.ConfigKey == "QUERYPOPUP").FirstOrDefault() is Option ShowQueries)
            {
                ShowQueries.ConfigValue = chkQueries ? "X" : null;
            }
            else
            {
                _context.Options.Add(new Option
                {
                    Configcategory = "OPTION",
                    ConfigKey = "QUERYPOPUP",
                    ConfigValue = chkQueries ? "X" : null,
                    Ownerid = FormOwner
                });
            }

            if (qryOptions.Where(o => o.ConfigKey == "BOOKCOVER").FirstOrDefault() is Option ShowBookCover)
            {
                ShowBookCover.ConfigValue = chkBookCover ? "X" : null;
            }
            else
            {
                _context.Options.Add(new Option
                {
                    Configcategory = "OPTION",
                    ConfigKey = "BOOKCOVER",
                    ConfigValue = chkBookCover ? "X" : null,
                    Ownerid = FormOwner
                });
            }

            var qryBanner = from o in _context.Options
                            where o.Configcategory.Equals("OPTION")
                            && o.ConfigKey.Equals("BANNER")
                            && o.Ownerid.Equals("ALL")
                            select o;

            if (qryBanner.FirstOrDefault() is Option BannerRec)
            {
                BannerRec.ConfigValue = Banner;
            }
            else
            {
                _context.Options.Add(new Option
                {
                    Configcategory = "OPTION",
                    ConfigKey = "BANNER",
                    ConfigValue = Banner,
                    Ownerid = "ALL"
                });
            }

            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            if (ex.GetBaseException() is OracleException exInner)
            {
                ReportError(ex.Message, exInner.Message);
            }
            else
            {
                ReportError(ex.Message, ex.InnerException?.Message);
            }

            return Page();
        }
        catch (Exception ex)
        {
            ReportError(ex.Message, ex.InnerException.Message);

            return Page();
        }

        return RedirectToPage("/ConfirmDatabaseOperation", new { Item = DataItems.Configuration, Action = DataActions.Updated });
    }
}
