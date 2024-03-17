using Oracle.ManagedDataAccess.Client;
using System.ComponentModel.DataAnnotations;

namespace BIRL.Pages.Configuration;

public class OptionsValues(BIRLContext context, string OwnerId = "ALL")
{
    public int? MaxAuthors
    {
        get
        {
            var qryMaxAuthors = from o in context.Options
                                where o.Configcategory.Equals("OPTION")
                                && o.ConfigKey.Equals("MaxAuthors")
                                && o.Ownerid == OwnerId
                                select o.ConfigValue;

            if (int.TryParse(qryMaxAuthors.AsNoTracking().FirstOrDefault(), out int MaxAuthors))
            {
                return MaxAuthors;
            }
            else return null;

        }
        set
        {
            IQueryable<Option> qryOptions = from o in context.Options
                                            where o.Configcategory.Equals("OPTION")
                                            && o.Ownerid.Equals(OwnerId)
                                            select o;

            if (qryOptions.Where(o => o.ConfigKey == "MaxAuthors").FirstOrDefault() is Option MaxAuthors)
            {
                MaxAuthors.ConfigValue = value.ToString();
            }
            else
            {
                context.Options.Add(new()
                {
                    Configcategory = "OPTION",
                    ConfigKey = "MaxAuthors",
                    ConfigValue = value.ToString(),
                    Ownerid = OwnerId
                });
            }

            context.SaveChanges();

        }
    }
    public int? MaxBooks
    {
        get
        {
            var qryMaxBooks = from o in context.Options
                              where o.Configcategory.Equals("OPTION")
                              && o.ConfigKey.Equals("MaxBooks")
                              && o.Ownerid == OwnerId
                              select o.ConfigValue;

            if (int.TryParse(qryMaxBooks.AsNoTracking().FirstOrDefault(), out int MaxBooks))
            {
                return MaxBooks;
            }
            else return null;

        }
        set
        {
            IQueryable<Option> qryOptions = from o in context.Options
                                            where o.Configcategory.Equals("OPTION")
                                            && o.Ownerid.Equals(OwnerId)
                                            select o;

            if (qryOptions.Where(o => o.ConfigKey == "MaxBooks").FirstOrDefault() is Option MaxBooks)
            {
                MaxBooks.ConfigValue = value.ToString();
            }
            else
            {
                context.Options.Add(new()
                {
                    Configcategory = "OPTION",
                    ConfigKey = "MaxBooks",
                    ConfigValue = value.ToString(),
                    Ownerid = OwnerId
                });
            }

            context.SaveChanges();

        }
    }
    public bool QueryPopup
    {
        get
        {
            var qryPopup = from o in context.Options
                           where o.Configcategory.Equals("OPTION")
                           && o.ConfigKey.Equals("QUERYPOPUP")
                           && o.Ownerid == OwnerId
                           select o.ConfigValue;

            return qryPopup.AsNoTracking().FirstOrDefault() == "X";
        }
        set
        {
            IQueryable<Option> qryPopup = from o in context.Options
                                          where o.Configcategory.Equals("OPTION")
                                          && o.ConfigKey.Equals("QUERYPOPUP")
                                          && o.Ownerid.Equals(OwnerId)
                                          select o;

            var popup = qryPopup.FirstOrDefault();

            if (popup is not null)
            {
                popup.ConfigValue = value ? "X" : null;
            }
            else
            {
                context.Options.Add(new()
                {
                    Configcategory = "OPTION",
                    ConfigKey = "QUERYPOPUP",
                    ConfigValue = value ? "X" : null,
                    Ownerid = OwnerId
                });
            }

            context.SaveChanges();
        }
    }
    public bool DescPopup
    {
        get
        {
            var qryPopup = from o in context.Options
                           where o.Configcategory.Equals("OPTION")
                           && o.ConfigKey.Equals("DESCPOPUP")
                           && o.Ownerid == OwnerId
                           select o.ConfigValue;

            return qryPopup.AsNoTracking().FirstOrDefault() == "X";

        }

        set
        {
            IQueryable<Option> qryPopup = from o in context.Options
                                          where o.Configcategory.Equals("OPTION")
                                          && o.ConfigKey.Equals("DESCPOPUP")
                                          && o.Ownerid.Equals(OwnerId)
                                          select o;

            var popup = qryPopup.FirstOrDefault();

            if (popup is not null)
            {
                popup.ConfigValue = value ? "X" : null;
            }
            else
            {
                context.Options.Add(new()
                {
                    Configcategory = "OPTION",
                    ConfigKey = "DESCPOPUP",
                    ConfigValue = value ? "X" : null,
                    Ownerid = OwnerId
                });
            }

            context.SaveChanges();

        }
    }
    public bool BookCover
    {
        get
        {
            var qryBookCover = from o in context.Options
                               where o.Configcategory.Equals("OPTION")
                               && o.ConfigKey.Equals("BOOKCOVER")
                               && o.Ownerid == OwnerId
                               select o.ConfigValue;

            return qryBookCover.AsNoTracking().FirstOrDefault() == "X";
        }

        set
        {
            IQueryable<Option> qryBookCover = from o in context.Options
                                              where o.Configcategory.Equals("OPTION")
                                              && o.ConfigKey.Equals("BOOKCOVER")
                                              && o.Ownerid.Equals(OwnerId)
                                              select o;

            var bookcover = qryBookCover.FirstOrDefault();

            if (bookcover is not null)
            {
                bookcover.ConfigValue = value ? "X" : null;
            }
            else
            {
                context.Options.Add(new()
                {
                    Configcategory = "OPTION",
                    ConfigKey = "BOOKCOVER",
                    ConfigValue = value ? "X" : null,
                    Ownerid = OwnerId
                });
            }

            context.SaveChanges();

        }
    }
    public string Books
    {
        get
        {
            var qryBooks = from o in context.Options
                           where o.Configcategory.Equals("FILTER")
                           && o.ConfigKey.Equals("BOOKS")
                           && o.Ownerid == OwnerId
                           select o.ConfigValue;

            return qryBooks.AsNoTracking().FirstOrDefault();
        }

        set
        {
            IQueryable<Option> qryBooks = from o in context.Options
                                          where o.Configcategory.Equals("FILTER")
                                          && o.ConfigKey.Equals("BOOKS")
                                          && o.Ownerid.Equals(OwnerId)
                                          select o;

            var books = qryBooks.FirstOrDefault();

            if (books is not null)
            {
                books.ConfigValue = value;
            }
            else
            {
                context.Options.Add(new()
                {
                    Configcategory = "FILTER",
                    ConfigKey = "BOOKS",
                    ConfigValue = value,
                    Ownerid = OwnerId
                });
            }

            context.SaveChanges();

        }
    }
    public string Banner
    {
        get
        {
            var qryBanner = from o in context.Options
                            where o.Configcategory.Equals("OPTION")
                            && o.ConfigKey.Equals("BANNER")
                            && o.Ownerid == "ALL"
                            select o.ConfigValue;

            return qryBanner.AsNoTracking().FirstOrDefault();
        }

        set
        {
            IQueryable<Option> qryBanner = from o in context.Options
                                           where o.Configcategory.Equals("OPTION")
                                           && o.ConfigKey.Equals("BANNER")
                                           && o.Ownerid.Equals("ALL")
                                           select o;

            var banner = qryBanner.FirstOrDefault();

            if (banner is not null)
            {
                banner.ConfigValue = value;
            }
            else
            {
                context.Options.Add(new()
                {
                    Configcategory = "OPTION",
                    ConfigKey = "BANNER",
                    ConfigValue = value,
                    Ownerid = "ALL"
                });
            }

            context.SaveChanges();

        }
    }
    public bool ShowColumnCounts
    {
        get
        {
            var qryOptions = from o in context.Options
                                where o.Configcategory.Equals("OPTION")
                                && o.ConfigKey.Equals("ShowColumnCounts")
                                && o.Ownerid == OwnerId
                                select o.ConfigValue;

            if (bool.TryParse(qryOptions.AsNoTracking().FirstOrDefault(), out bool ShowCounts))
            {
                return ShowCounts;
            }
            else return false;
        }

        set
        {
            IQueryable<Option> qryOptions = from o in context.Options
                                            where o.Configcategory.Equals("OPTION")
                                            && o.Ownerid.Equals(OwnerId)
                                            select o;

            if (qryOptions.Where(o => o.ConfigKey == "ShowColumnCounts").FirstOrDefault() is Option ShowCounts)
            {
                ShowCounts.ConfigValue = value.ToString();
            }
            else
            {
                context.Options.Add(new()
                {
                    Configcategory = "OPTION",
                    ConfigKey = "ShowColumnCounts",
                    ConfigValue = value.ToString(),
                    Ownerid = OwnerId
                });
            }

            context.SaveChanges();

        }
    }
}


[BindProperties]
public class OptionsModel : BasePageModel
{
    public OptionsModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) : base(context, configuration, authorizationService) { }
    public string FormOwner { get; set; }
    public bool chkDescriptions { get; set; }
    public bool chkQueries { get; set; }
    public bool chkBookCover { get; set; }

    [Display(Name = "Max Authors Fetch")]
    public int? MaxAuthorsFetch { get; set; }

    [Display(Name = "Max Books Fetch")]
    public int? MaxBooksFetch { get; set; }
    public string Banner { get; set; }

    [Display(Name = "Display Column Counts")]
    public bool ShowColumnCounts { get; set; }

    public IActionResult OnGet()
    {
        //If you're not an Administrator, you can only edit your own options
        FormOwner = User.IsInRole(Constants.AdministratorsRole) ? ConfigOwner : User.Identity.Name.ToUpper();

        //Options

        var optionsValues = new OptionsValues(_context, FormOwner);

        chkDescriptions = optionsValues.DescPopup;

        chkQueries = optionsValues.QueryPopup;

        chkBookCover = optionsValues.BookCover;

        MaxAuthorsFetch = optionsValues.MaxAuthors;

        MaxBooksFetch = optionsValues.MaxBooks;

        Banner = optionsValues.Banner;

        ShowColumnCounts = optionsValues.ShowColumnCounts;

        return Page();

    }

    public IActionResult OnPostSave()
    {
        Response.Cookies.Delete(_cookieBanner);

        try
        {
            //Save the options

            var optionsValues = new OptionsValues(_context, FormOwner)
            {
                DescPopup = chkDescriptions,
                QueryPopup = chkQueries,
                BookCover = chkBookCover,
                MaxAuthors = MaxAuthorsFetch,
                MaxBooks = MaxBooksFetch,
                Banner = Banner,
                ShowColumnCounts = ShowColumnCounts
            };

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
