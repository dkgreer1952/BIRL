using System.Data;
using System.Globalization;
using System.Text;
using Oracle.ManagedDataAccess.Client;

namespace BIRL.Pages.Configuration;

[BindProperties]
public class IndexModel : BasePageModel
{
    public IndexModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService)
        : base(context, configuration, authorizationService)
    {
    }

    #region Properties
    public List<Filter> FilterList { get; set; }
    public string showOptions { get; set; }
    public string showFilterExamples { get; set; }
    public string RowNum { get; set; }
    public string ScrollPos { get; set; }
    public string FormOwner { get; set; }
    #endregion

    //Initial load
    public async Task<IActionResult> OnGetAsync()
    {
        FormOwner = ConfigOwner;

        var qrySort = from s in _context.Birlconfigs
                      where s.Ownerid.Equals(FormOwner)
                      && s.Configcategory.Equals("SORT")
                      orderby s.ConfigKey
                      select s;

        var configRec = qrySort.AsNoTracking().FirstOrDefault();

        var isAuthorized = await AuthorizationService.AuthorizeAsync(
                                        User, configRec,
                                        BIRLOperations.Update);
        if (!isAuthorized.Succeeded)
        {
            return RedirectToPage("/Errors/Forbid",
                new
                {
                    Message = "Set Data Owner to your ID before attempting to access Configuration"
                });
        }

        //Filters

        var qryFilters = from f in _context.Filters
                         where f.Ownerid.Equals(FormOwner)
                         orderby f.Filterid
                         select f;

        FilterList = new List<Filter>();

        foreach (var filter in qryFilters)
        {
            FilterList.Add(new Filter
            {
                Filterid = filter.Filterid,
                Description = filter.Description,
                Query = filter.Query
            });
        }


        return Page();
    }

    #region Handlers
    public async Task<IActionResult> OnPostSaveAsync()
    {
        //Make sure we don't have any duplicate filter descriptions before proceeding

        TextInfo textInfo = new CultureInfo("en-US", false).TextInfo;

        var dups = FilterList.GroupBy(d => textInfo.ToTitleCase(d.Description))
                   .Where(d => d.Count() > 1)
                   .Select(d => d.Key)
                   .ToList();

        if (dups.Count > 0)
        {
            StringBuilder thedups = new();
            foreach (var dup in dups)
            {
                thedups.Append($"{dup}, ");
            }
            ReportError("No duplicate descriptions allowed", thedups.ToString()[0..^2]);
            return Page();
        }

        try
        {
            var qryDeleteFilters = from f in _context.Filters
                                   where f.Ownerid.Equals(FormOwner)
                                   select f;

            //Delete all the filters for this user...
            _context.Filters.RemoveRange(qryDeleteFilters);

            //Add the filters from the form

            foreach (var filter in FilterList)
            {
                _context.Filters.Add(new Filter
                {
                    Filterid = filter.Filterid + 1, //Entity Framework will not tolerate an id value of 0
                    Description = filter.Description,
                    Query = filter.Query,
                    Ownerid = FormOwner
                });
            }


            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            if (ex.GetBaseException() is OracleException exInner)
            {
                if (exInner.Number == 1)
                {
                    ReportError("This filter description already exists.", exInner.Message);
                }
                else if (exInner.Number == 1407)
                {
                    ReportError("Filter description and query must not be empty.", exInner.Message);
                }
                else
                {
                    ReportError(ex.Message, exInner.Message);
                }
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

        return RedirectToPage("/ConfirmDatabaseOperation", new { Item = DataItems.Configuration, Action = "Updated" });
    }
    public void OnPostAddRow(int iRow)
    {
        //Rows are zero-based.  Insert a row below this one

        if (iRow == -1)
        {
            foreach (var filter in FilterList)
            {
                filter.Filterid += 1;
            }

            FilterList.Insert(0, new Filter
            {
                Filterid = 0
            });

        }
        else if (iRow == FilterList.Count - 1)
        {
            FilterList.Add(new Filter
            {
                Filterid = iRow + 1
            });
        }
        else
        {
            FilterList.Insert(iRow + 1, new Filter());

            int i = 0;
            foreach (var filter in FilterList)
            {
                filter.Filterid = i++;
            }
        }

        ModelState.Clear();
    }
    public void OnPostDelRow(int iRow)
    {
        //Rows are zero-based.  Delete this row
        FilterList.RemoveAt(iRow);

        ModelState.Clear();

    }
    public void OnPostRowUp(int iRow)
    {
        //Rows are zero-based.  Move this row up
        FilterList[iRow].Filterid = iRow - 1;
        FilterList[iRow - 1].Filterid = iRow;

        FilterList.Sort((a, b) => a.Filterid.CompareTo(b.Filterid));

        ModelState.Clear();
    }
    public void OnPostRowDown(int iRow)
    {
        //Rows are zero-based.  Move this row down
        FilterList[iRow].Filterid = iRow + 1;
        FilterList[iRow + 1].Filterid = iRow;

        FilterList.Sort((a, b) => a.Filterid.CompareTo(b.Filterid));

        ModelState.Clear();
    }
    public void OnPostToggleOptions()
    {
        ModelState.Clear();
    }
    #endregion
}

