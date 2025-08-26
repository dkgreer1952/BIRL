global using FilterType = (string GroupName, string FilterName, string Query);
using Oracle.ManagedDataAccess.Client;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;

namespace BIRL.Pages.Configuration;

public static class OptionsConfig
{
    public const string BannerKey = "Banner";
}
public class OptionBookFilter
{
    public int GroupId { get; set; }
    public int FilterId { get; set; }
}

public interface IOptionsValues
{
    void Initialize(string Owner);
    int? MaxAuthors { get; set; }
    int? MaxBooks { get; set; }
    bool QueryPopup { get; set; }
    bool DescPopup { get; set; }
    bool BookCover { get; set; }
    OptionBookFilter BookFilter { get; set; }
    FilterType CurrentFilter { get; }
    int? MaxModAge { get; set; }
    int OldListAge { get; set; }
    bool ShowFilterGroup { get; set; }
    string Banner { get; set; }
    bool ShowColumnCounts { get; set; }
}
public sealed class OptionsValues(BIRLContext context) : IOptionsValues
{
    private readonly BIRLContext _context = context;
    private string _owner;
    private const string OptionCategory = "OPTION";
    private const string FilterCategory = "FILTER";
    private const string ExceptionMessage = "OptionsValues not initialized with owner";
    private const string MaxAuthorsKey = "MaxAuthors";
    private const string MaxBooksKey = "MaxBooks";
    private const string QueryPopupKey = "QUERYPOPUP";
    private const string DescPopupKey = "DESCPOPUP";
    private const string BookCoverKey = "BookCover";
    private const string BooksKey = "BOOKS";
    private const string MaxModAgeKey = "MaxModAge";
    private const string OldListAgeKey = "OldListAge";
    private const string ShowFilterGroupKey = "ShowFilterGroup";
    private const string BannerKey = "BANNER";
    private const string ShowColumnCountsKey = "ShowColumnCounts";

    public void Initialize(string Owner)
    {
        _owner = Owner;
    }
    public int? MaxAuthors
    {
        get
        {
            if (string.IsNullOrEmpty(_owner))
            {
                throw new InvalidOperationException(ExceptionMessage);
            }

            var qryMaxAuthors = from o in _context.Options
                                where o.Configcategory.Equals(OptionCategory)
                                && o.ConfigKey.Equals(MaxAuthorsKey)
                                && o.Ownerid == _owner
                                select o.ConfigValue;

            if (int.TryParse(qryMaxAuthors.AsNoTracking().FirstOrDefault(), out int MaxAuthors))
            {
                return MaxAuthors;
            }
            else return null;

        }
        set
        {
            if (string.IsNullOrEmpty(_owner))
            {
                throw new InvalidOperationException(ExceptionMessage);
            }

            IQueryable<Option> qryOptions = from o in _context.Options
                                            where o.Configcategory.Equals(OptionCategory)
                                            && o.ConfigKey.Equals(MaxAuthorsKey)
                                            && o.Ownerid.Equals(_owner)
                                            select o;

            if (qryOptions.FirstOrDefault() is Option MaxAuthors)
            {
                MaxAuthors.ConfigValue = value.ToString();
                if (_context.Entry(MaxAuthors).State == EntityState.Modified)
                {
                    MaxAuthors.Moddate = DateTime.Now;
                }
            }
            else
            {
                _context.Options.Add(new()
                {
                    Configcategory = OptionCategory,
                    ConfigKey = MaxAuthorsKey,
                    ConfigValue = value.ToString(),
                    Ownerid = _owner
                });
            }

            _context.SaveChanges();

        }
    }
    public int? MaxBooks
    {
        get
        {
            if (string.IsNullOrEmpty(_owner))
            {
                throw new InvalidOperationException(ExceptionMessage);
            }

            var qryMaxBooks = from o in _context.Options
                              where o.Configcategory.Equals(OptionCategory)
                              && o.ConfigKey.Equals(MaxBooksKey)
                              && o.Ownerid == _owner
                              select o.ConfigValue;

            if (int.TryParse(qryMaxBooks.AsNoTracking().FirstOrDefault(), out int MaxBooks))
            {
                return MaxBooks;
            }
            else return null;

        }
        set
        {
            if (string.IsNullOrEmpty(_owner))
            {
                throw new InvalidOperationException(ExceptionMessage);
            }

            IQueryable<Option> qryOptions = from o in _context.Options
                                            where o.Configcategory.Equals(OptionCategory)
                                            && o.ConfigKey == MaxBooksKey
                                            && o.Ownerid.Equals(_owner)
                                            select o;

            if (qryOptions.FirstOrDefault() is Option MaxBooks)
            {
                MaxBooks.ConfigValue = value.ToString();
                if (_context.Entry(MaxBooks).State == EntityState.Modified)
                {
                    MaxBooks.Moddate = DateTime.Now;
                }
            }
            else
            {
                _context.Options.Add(new()
                {
                    Configcategory = OptionCategory,
                    ConfigKey = MaxBooksKey,
                    ConfigValue = value.ToString(),
                    Ownerid = _owner
                });
            }

            _context.SaveChanges();

        }
    }
    public bool QueryPopup
    {
        get
        {
            if (string.IsNullOrEmpty(_owner))
            {
                throw new InvalidOperationException(ExceptionMessage);
            }

            var qryPopup = from o in _context.Options
                           where o.Configcategory.Equals(OptionCategory)
                           && o.ConfigKey.Equals(QueryPopupKey)
                           && o.Ownerid == _owner
                           select o.ConfigValue;

            return qryPopup.AsNoTracking().FirstOrDefault() == "X";
        }
        set
        {
            if (string.IsNullOrEmpty(_owner))
            {
                throw new InvalidOperationException(ExceptionMessage);
            }

            IQueryable<Option> qryPopup = from o in _context.Options
                                          where o.Configcategory.Equals(OptionCategory)
                                          && o.ConfigKey.Equals(QueryPopupKey)
                                          && o.Ownerid.Equals(_owner)
                                          select o;

            var popup = qryPopup.FirstOrDefault();

            if (popup is not null)
            {
                popup.ConfigValue = value ? "X" : null;
                if (_context.Entry(popup).State == EntityState.Modified)
                {
                    //popup.Moddate = DateTime.Now;
                }
            }
            else
            {
                _context.Options.Add(new()
                {
                    Configcategory = OptionCategory,
                    ConfigKey = QueryPopupKey,
                    ConfigValue = value ? "X" : null,
                    Ownerid = _owner
                });
            }

            _context.SaveChanges();
        }
    }
    public bool DescPopup
    {
        get
        {
            if (string.IsNullOrEmpty(_owner))
            {
                throw new InvalidOperationException(ExceptionMessage);
            }

            var qryPopup = from o in _context.Options
                           where o.Configcategory.Equals(OptionCategory)
                           && o.ConfigKey.Equals(DescPopupKey)
                           && o.Ownerid == _owner
                           select o.ConfigValue;

            return qryPopup.AsNoTracking().FirstOrDefault() == "X";

        }

        set
        {
            if (string.IsNullOrEmpty(_owner))
            {
                throw new InvalidOperationException(ExceptionMessage);
            }

            IQueryable<Option> qryPopup = from o in _context.Options
                                          where o.Configcategory.Equals(OptionCategory)
                                          && o.ConfigKey.Equals(DescPopupKey)
                                          && o.Ownerid.Equals(_owner)
                                          select o;

            var popup = qryPopup.FirstOrDefault();

            if (popup is not null)
            {
                popup.ConfigValue = value ? "X" : null;
                if (_context.Entry(popup).State == EntityState.Modified)
                {
                    //popup.Moddate = DateTime.Now;
                }
            }
            else
            {
                _context.Options.Add(new()
                {
                    Configcategory = OptionCategory,
                    ConfigKey = DescPopupKey,
                    ConfigValue = value ? "X" : null,
                    Ownerid = _owner
                });
            }

            _context.SaveChanges();

        }
    }
    public bool BookCover
    {
        get
        {
            if (string.IsNullOrEmpty(_owner))
            {
                throw new InvalidOperationException(ExceptionMessage);
            }

            var qryBookCover = from o in _context.Options
                               where o.Configcategory.Equals(OptionCategory)
                               && o.ConfigKey.Equals(BookCoverKey)
                               && o.Ownerid == _owner
                               select o.ConfigValue;

            return qryBookCover.AsNoTracking().FirstOrDefault() == "X";
        }

        set
        {
            if (string.IsNullOrEmpty(_owner))
            {
                throw new InvalidOperationException(ExceptionMessage);
            }

            IQueryable<Option> qryBookCover = from o in _context.Options
                                              where o.Configcategory.Equals(OptionCategory)
                                              && o.ConfigKey.Equals(BookCoverKey)
                                              && o.Ownerid.Equals(_owner)
                                              select o;

            var bookcover = qryBookCover.FirstOrDefault();

            if (bookcover is not null)
            {
                bookcover.ConfigValue = value ? "X" : null;
                if (_context.Entry(bookcover).State == EntityState.Modified)
                {
                    //bookcover.Moddate = DateTime.Now;
                }
            }
            else
            {
                _context.Options.Add(new()
                {
                    Configcategory = OptionCategory,
                    ConfigKey = BookCoverKey,
                    ConfigValue = value ? "X" : null,
                    Ownerid = _owner
                });
            }

            _context.SaveChanges();

        }
    }
    public OptionBookFilter BookFilter
    {
        get
        {
            if (string.IsNullOrEmpty(_owner))
            {
                throw new InvalidOperationException(ExceptionMessage);
            }

            var qryBookFilter = from o in _context.Options
                                where o.Configcategory.Equals(FilterCategory)
                                && o.ConfigKey.Equals(BooksKey)
                                && o.Ownerid == _owner
                                select o.ConfigValue;

            string json = qryBookFilter.AsNoTracking().FirstOrDefault();

            if (!string.IsNullOrEmpty(json))
            {
                return (JsonSerializer.Deserialize<OptionBookFilter>(json) is OptionBookFilter bookFilter) ? bookFilter : null;
            }
            else return null;
        }

        set
        {
            if (string.IsNullOrEmpty(_owner))
            {
                throw new InvalidOperationException(ExceptionMessage);
            }

            IQueryable<Option> qryBookFilter = from o in _context.Options
                                               where o.Configcategory.Equals(FilterCategory)
                                               && o.ConfigKey.Equals(BooksKey)
                                               && o.Ownerid.Equals(_owner)
                                               select o;

            var bookFilter = qryBookFilter.FirstOrDefault();

            if (bookFilter is not null)
            {
                bookFilter.ConfigValue = value != null ? JsonSerializer.Serialize(value) : null;
                if (_context.Entry(bookFilter).State == EntityState.Modified)

                {
                    //bookFilter.Moddate = DateTime.Now;
                }
            }
            else if (value != null)
            {
                _context.Options.Add(new()
                {
                    Configcategory = FilterCategory,
                    ConfigKey = BooksKey,
                    ConfigValue = JsonSerializer.Serialize(value),
                    Ownerid = _owner
                });
            }

            _context.SaveChanges();

        }
    }
    public FilterType CurrentFilter
    {
        get
        {
            string groupName = string.Empty;
            string filterName = "None";
            string filterQuery = string.Empty;

            if (BookFilter != null)
            {
                if (_context.FilterGroups.AsNoTracking().Where(g => g.Groupid == BookFilter.GroupId && g.Ownerid == _owner).FirstOrDefault() is FilterGroup group)
                {
                    groupName = group.GroupName;
                }

                if (_context.Filters.AsNoTracking().Where(f => f.Filterid == BookFilter.FilterId && f.Groupid == BookFilter.GroupId && f.Ownerid == _owner).FirstOrDefault() is Filter filter)
                {
                    filterName = filter.Description;
                    filterQuery = filter.Query;
                }
            }

            return (groupName, filterName, filterQuery);
        }
    }
    public int? MaxModAge
    {
        get
        {
            if (string.IsNullOrEmpty(_owner))
            {
                throw new InvalidOperationException(ExceptionMessage);
            }

            var qryMaxModAge = from o in _context.Options
                               where o.Configcategory.Equals(OptionCategory)
                               && o.ConfigKey.Equals(MaxModAgeKey)
                               && o.Ownerid == _owner
                               select o.ConfigValue;

            if (int.TryParse(qryMaxModAge.AsNoTracking().FirstOrDefault(), out int MaxModAge))
            {
                return MaxModAge;
            }
            else return null;

        }
        set
        {
            if (string.IsNullOrEmpty(_owner))
            {
                throw new InvalidOperationException(ExceptionMessage);
            }

            IQueryable<Option> qryOptions = from o in _context.Options
                                            where o.Configcategory.Equals(OptionCategory)
                                            && o.ConfigKey.Equals(MaxModAgeKey)
                                            && o.Ownerid.Equals(_owner)
                                            select o;

            if (qryOptions.FirstOrDefault() is Option MaxModAge)
            {
                MaxModAge.ConfigValue = value.ToString();
                if (_context.Entry(MaxModAge).State == EntityState.Modified)
                {
                    //MaxModAge.Moddate = DateTime.Now;
                }
            }
            else
            {
                _context.Options.Add(new()
                {
                    Configcategory = OptionCategory,
                    ConfigKey = MaxModAgeKey,
                    ConfigValue = value.ToString(),
                    Ownerid = _owner
                });
            }

            _context.SaveChanges();

        }
    }
    public int OldListAge
    {
        get
        {
            if (string.IsNullOrEmpty(_owner))
            {
                throw new InvalidOperationException(ExceptionMessage);
            }

            var qryMaxModAge = from o in _context.Options
                               where o.Configcategory.Equals(OptionCategory)
                               && o.ConfigKey.Equals(OldListAgeKey)
                               && o.Ownerid == _owner
                               select o.ConfigValue;

            if (int.TryParse(qryMaxModAge.AsNoTracking().FirstOrDefault(), out int OldListAge))
            {
                return OldListAge;
            }
            else return 30;

        }
        set
        {
            if (string.IsNullOrEmpty(_owner))
            {
                throw new InvalidOperationException(ExceptionMessage);
            }

            IQueryable<Option> qryOptions = from o in _context.Options
                                            where o.Configcategory.Equals(OptionCategory)
                                            && o.ConfigKey.Equals(OldListAgeKey)
                                            && o.Ownerid.Equals(_owner)
                                            select o;

            if (qryOptions.FirstOrDefault() is Option OldListAge)
            {
                OldListAge.ConfigValue = value.ToString();
                if (_context.Entry(OldListAge).State == EntityState.Modified)
                {
                    //MaxModAge.Moddate = DateTime.Now;
                }
            }
            else
            {
                _context.Options.Add(new()
                {
                    Configcategory = OptionCategory,
                    ConfigKey = OldListAgeKey,
                    ConfigValue = value.ToString(),
                    Ownerid = _owner
                });
            }

            _context.SaveChanges();

        }

    }
    public bool ShowFilterGroup
    {

        get
        {
            if (string.IsNullOrEmpty(_owner))
            {
                throw new InvalidOperationException(ExceptionMessage);
            }

            var qryFilterGroup = from o in _context.Options
                                 where o.Configcategory.Equals(OptionCategory)
                                 && o.ConfigKey.Equals(ShowFilterGroupKey)
                                 && o.Ownerid == _owner
                                 select o.ConfigValue;

            return qryFilterGroup.AsNoTracking().FirstOrDefault() == "X";
        }

        set
        {
            if (string.IsNullOrEmpty(_owner))
            {
                throw new InvalidOperationException(ExceptionMessage);
            }

            IQueryable<Option> qryFilterGroup = from o in _context.Options
                                                where o.Configcategory.Equals(OptionCategory)
                                                && o.ConfigKey.Equals(ShowFilterGroupKey)
                                                && o.Ownerid.Equals(_owner)
                                                select o;

            var showFilterGroup = qryFilterGroup.FirstOrDefault();

            if (showFilterGroup is not null)
            {
                showFilterGroup.ConfigValue = value ? "X" : null;
                if (_context.Entry(showFilterGroup).State == EntityState.Modified)
                {
                    //bookcover.Moddate = DateTime.Now;
                }
            }
            else
            {
                _context.Options.Add(new()
                {
                    Configcategory = OptionCategory,
                    ConfigKey = ShowFilterGroupKey,
                    ConfigValue = value ? "X" : null,
                    Ownerid = _owner
                });
            }

            _context.SaveChanges();

        }
    }
    public string Banner
    {
        get
        {
            var qryBanner = from o in _context.Options
                            where o.Configcategory.Equals(OptionCategory)
                            && o.ConfigKey.Equals(BannerKey)
                            && o.Ownerid == "ALL"
                            select o.ConfigValue;

            return qryBanner.AsNoTracking().FirstOrDefault();
        }

        set
        {
            IQueryable<Option> qryBanner = from o in _context.Options
                                           where o.Configcategory.Equals(OptionCategory)
                                           && o.ConfigKey.Equals(BannerKey)
                                           && o.Ownerid.Equals("ALL")
                                           select o;

            var banner = qryBanner.FirstOrDefault();

            if (banner is not null)
            {
                banner.ConfigValue = value;
                if (_context.Entry(banner).State == EntityState.Modified)
                {
                    //banner.Moddate = DateTime.Now;
                }
            }
            else
            {
                _context.Options.Add(new()
                {
                    Configcategory = OptionCategory,
                    ConfigKey = BannerKey,
                    ConfigValue = value,
                    Ownerid = "ALL"
                });
            }

            _context.SaveChanges();
        }
    }
    public bool ShowColumnCounts
    {
        get
        {
            if (string.IsNullOrEmpty(_owner))
            {
                throw new InvalidOperationException(ExceptionMessage);
            }

            var qryOptions = from o in _context.Options
                             where o.Configcategory.Equals(OptionCategory)
                             && o.ConfigKey.Equals(ShowColumnCountsKey)
                             && o.Ownerid == _owner
                             select o.ConfigValue;

            if (bool.TryParse(qryOptions.AsNoTracking().FirstOrDefault(), out bool ShowCounts))
            {
                return ShowCounts;
            }
            else return false;
        }

        set
        {
            if (string.IsNullOrEmpty(_owner))
            {
                throw new InvalidOperationException(ExceptionMessage);
            }

            IQueryable<Option> qryOptions = from o in _context.Options
                                            where o.Configcategory.Equals(OptionCategory)
                                            && o.ConfigKey.Equals(ShowColumnCountsKey)
                                            && o.Ownerid.Equals(_owner)
                                            select o;

            if (qryOptions.FirstOrDefault() is Option ShowCounts)
            {
                ShowCounts.ConfigValue = value.ToString();
                if (_context.Entry(ShowCounts).State == EntityState.Modified)
                {
                    //ShowCounts.Moddate = DateTime.Now;
                }
            }
            else
            {
                _context.Options.Add(new()
                {
                    Configcategory = OptionCategory,
                    ConfigKey = ShowColumnCountsKey,
                    ConfigValue = value.ToString(),
                    Ownerid = _owner
                });
            }

            _context.SaveChanges();

        }
    }
}


[BindProperties]
public class OptionsModel : BasePageModel
{
    public OptionsModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService, IOptionsValues options, ILogger<OptionsModel> logger)
        : base(context, configuration, authorizationService, options, logger)
    {
    }

    #region Properties
    public bool IsSaved { get; set; }

    [Display(Name = "Show popup descriptions on titles")]
    public bool chkDescriptions { get; set; }
    public bool chkDescriptionsOriginal { get; private set; }

    [Display(Name = "Show popup Queries on Filters")]
    public bool chkQueries { get; set; }
    public bool chkQueriesOriginal { get; private set; }

    [Display(Name = "Show book covers")]
    public bool chkBookCover { get; set; }
    public bool chkBookCoverOriginal { get; private set; }

    [Display(Name = "Max Authors Fetch")]
    public int? MaxAuthorsFetch { get; set; }
    public int? MaxAuthorsFetchOriginal { get; private set; }

    [Display(Name = "Max Books Fetch")]
    public int? MaxBooksFetch { get; set; }
    public int? MaxBooksFetchOriginal { get; private set; }

    [Display(Name = "Show Active Filter Group")]
    public bool chkShowFilterGroup { get; set; }
    public bool chkShowFilterGroupOriginal { get; private set; }
    public string Banner { get; set; }
    public string BannerOriginal { get; private set; }

    [Display(Name = "Show Column Counts")]
    public bool chkColumnCounts { get; set; }
    public bool chkColumnCountsOriginal { get; private set; }
    #endregion
    public IActionResult OnGet()
    {
        //Options

        chkDescriptionsOriginal = chkDescriptions = _options.DescPopup;

        chkQueriesOriginal = chkQueries = _options.QueryPopup;

        chkBookCoverOriginal = chkBookCover = _options.BookCover;

        MaxAuthorsFetchOriginal = MaxAuthorsFetch = _options.MaxAuthors;

        MaxBooksFetchOriginal = MaxBooksFetch = _options.MaxBooks;

        chkShowFilterGroupOriginal = chkShowFilterGroup = _options.ShowFilterGroup;

        BannerOriginal = Banner = _options.Banner;

        chkColumnCountsOriginal = chkColumnCounts = _options.ShowColumnCounts;

        return Page();

    }

    public IActionResult OnPostSave()
    {
        try
        {
            //Save the options

            _options.DescPopup = chkDescriptions;
            _options.QueryPopup = chkQueries;
            _options.BookCover = chkBookCover;
            _options.MaxAuthors = MaxAuthorsFetch;
            _options.MaxBooks = MaxBooksFetch;
            _options.ShowFilterGroup = chkShowFilterGroup;
            _options.Banner = Banner;
            _options.ShowColumnCounts = chkColumnCounts;

            Banner ??= "None";

            Response.Cookies.Append(OptionsConfig.BannerKey, Banner, new CookieOptions
            {
                Expires = DateTime.Now.AddMinutes(_settings.BannerExpiration)
            });

            IsSaved = true;
        }
        catch (DbUpdateException ex)
        {
            if (ex.GetBaseException() is OracleException exInner)
            {
                ShowError(exInner.Message, exInner.InnerException?.Message);
                _logger.LogError(BIRLEventId.DbUpdateException, exInner, exInner.Message + " Details: {details}", exInner.InnerException?.Message);
            }
            else
            {
                ShowError(ex.Message, ex.InnerException?.Message);
                _logger.LogError(BIRLEventId.DbUpdateException, ex, ex.Message + " Details: {details}", ex.InnerException?.Message);
            }

            return Page();
        }
        catch (InvalidOperationException ex)
        {
            ShowError(ex.Message);
            _logger.LogError(BIRLEventId.InvalidOperationException, ex, ex.Message);
        }
        catch (Exception ex)
        {
            ShowError(ex.Message, ex.InnerException?.Message);
            _logger.LogError(ex, ex.Message + " Details: {details}", ex.InnerException?.Message);

            return Page();
        }

        return Page();
    }
}
