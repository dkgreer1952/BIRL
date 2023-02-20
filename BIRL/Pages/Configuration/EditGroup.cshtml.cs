
using Microsoft.AspNetCore.Mvc.Rendering;
using Oracle.ManagedDataAccess.Client;

namespace BIRL.Pages.Configuration;

public class FilterEx : Filter
{
    public FilterEx() { }

    public FilterEx(Filter filter)
    {
        Filterid = filter.Filterid;
        Groupid = filter.Groupid;
        SortOrder = filter.SortOrder;
        Description = filter.Description;
        Query = filter.Query;
        Ownerid = filter.Ownerid;
        Createdate = filter.Createdate;
        Moddate = filter.Moddate;
    }
    public SelectList GroupSelect { get; set; }
}

internal class MaxFilterId
{
    public int GroupId { get; set; }
    public int FilterId { get; set; }
}

[BindProperties]
public class EditGroupModel : BasePageModel
{
    public EditGroupModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService)
        : base(context, configuration, authorizationService)
    {
    }

    public string Ownerid2 { get; set; }
    public int GroupId2 { get; set; }
    public string GroupName { get; set; }
    public List<FilterEx> Filters { get; set; }
    public List<FilterGroup> Groups { get; set; }
    public string PageTitle { get; set; }

    public async Task<IActionResult> OnGetAsync(string Ownerid, int GroupId)
    {
        Ownerid2 = Ownerid;
        GroupId2 = GroupId;
        FilterGroup group = await _context.FilterGroups.Where(g => g.Ownerid == Ownerid && g.Groupid == GroupId).FirstOrDefaultAsync();
        if (group != null)
        {
            GroupName = group.GroupName;

            PageTitle = $"Filter Group: {GroupName}";
        }
        else
        {
            ReportError($"Group with Ownerid {Ownerid} and GroupId {GroupId} not found");
        }

        Groups = _context.FilterGroups.Where(g => g.Ownerid == Ownerid)
            .OrderBy(g => g.SortOrder).ThenBy(g => g.GroupName)
            .ToList();

        var qryFilters = from f in _context.Filters
                         where f.Ownerid == Ownerid && f.Groupid == GroupId
                         orderby f.SortOrder, f.Description
                         select f;

        Filters = new();

        foreach (var filter in qryFilters)
        {
            Filters.Add(new(filter)
            {
                GroupSelect = new(Groups, nameof(FilterGroup.Groupid), nameof(FilterGroup.GroupName))
            });
        }

        return Page();
    }

    public async Task<IActionResult> OnPostSaveAsync()
    {
        //Get the next available FilterId for each group
        IQueryable<Filter> qryFilterIds = from f in _context.Filters
                                          where f.Ownerid == Ownerid2
                                          select f;

        List<MaxFilterId> MaxIds = new();

        try
        {
            foreach (var group in Groups)
            {
                var qryFilters = qryFilterIds.Where(f => f.Groupid == group.Groupid);

                MaxIds.Add(new()
                {
                    FilterId = qryFilters.Any() ? qryFilters.Select(f => f.Filterid).Max() + 1 : 1,
                    GroupId = group.Groupid
                });

            }

            foreach (var filter in Filters)
            {
                var dbFilter = _context.Filters.Where(
                    f => f.Ownerid == filter.Ownerid &&
                    f.Groupid == filter.Groupid &&
                    f.Filterid == filter.Filterid).FirstOrDefault();

                if (dbFilter != null) //Found it.  Update fields
                {
                    dbFilter.SortOrder = filter.SortOrder;
                    dbFilter.Description = filter.Description;
                    dbFilter.Query = filter.Query;
                }
                else //Filter not found
                {
                    //Add it

                    filter.Filterid = MaxIds.Find(f => f.GroupId == filter.Groupid).FilterId++;

                    _context.Filters.Add(filter);

                }
            }

            //Updates and Adds complete.  Now check if there are any filters in the database
            //That are not in the Filters list, and delete them.

            var qryIds = from f in Filters
                         where f.Ownerid == Ownerid2 && f.Groupid == GroupId2
                         select f.Filterid;

            var FilterIds = qryIds.ToList();

            var qryFiltersToDelete = from f in _context.Filters
                                     where f.Ownerid == Ownerid2 && f.Groupid == GroupId2
                                     && !FilterIds.Contains(f.Filterid)
                                     select f;

            _context.Filters.RemoveRange(qryFiltersToDelete);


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

    public void OnPostDeleteFilter(int id)
    {
        var filter = Filters.Find(f => f.Ownerid == Ownerid2 && f.Groupid == GroupId2 && f.Filterid == id);

        var config = _context.Birlconfigs.Where(f => f.Configcategory == "FILTER" && f.ConfigKey == "BOOKS" && f.Ownerid == Ownerid2).FirstOrDefault();

        var configFilter = config?.ConfigValue;

        if (!string.IsNullOrEmpty(configFilter))
        {
            string[] configValues = configFilter.Split('/', StringSplitOptions.TrimEntries);

            if (configValues.Length == 2 && int.TryParse(configValues[0], out int groupId) && int.TryParse(configValues[1], out int filterId))
            {
                if (groupId == GroupId2 && filterId == id)
                {
                    //This is the active filter.  Warn the user and abort.
                    ReportError("Cannot delete the currently active filter.");
                    return;
                }
            }
        }

        if (filter != null)
        {
            Filters.Remove(filter);
        }

        //Rebuild the group select lists

        foreach (var filterEx in Filters)
        {
            filterEx.GroupSelect = new(Groups, nameof(FilterGroup.Groupid), nameof(FilterGroup.GroupName));
        }

        SetDirty();

        ModelState.Clear();
    }

    public void OnPostAddFilter()
    {
        Filters.Insert(0, new()
        {
            Groupid = GroupId2,
            Ownerid = Ownerid2,
            SortOrder = 50
        });

        //Rebuild the group select lists

        foreach (var filterEx in Filters)
        {
            filterEx.GroupSelect = new(Groups, nameof(FilterGroup.Groupid), nameof(FilterGroup.GroupName));
        }

        SetDirty();

        ModelState.Clear();
    }
}
