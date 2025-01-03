using Microsoft.AspNetCore.Mvc.Rendering;
using Oracle.ManagedDataAccess.Client;
using System.Text.Json;

namespace BIRL.Pages.Configuration;

public class GroupEx : FilterGroup
{
    public GroupEx() : base()
    {
    }

    public GroupEx(FilterGroup group) : base()
    {
        Groupid = group.Groupid;
        GroupName = group.GroupName;
        SortOrder = group.SortOrder;
        Ownerid = group.Ownerid;
    }
    public int NextFilterId { get; set; }

    public List<FilterEx> LstFilterEx { get; set; }
}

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
    }
    public SelectList GroupSelect { get; set; }
}

[BindProperties]
[RequestFormLimits(ValueCountLimit = 5000)]
public class FiltersModel : BasePageModel
{
    public FiltersModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService, ILogger<FiltersModel> logger)
        : base(context, configuration, authorizationService, logger) { }
    public List<GroupEx> Groups { get; set; }
    public int nextGroupId { get; set; }

    public async Task<IActionResult> OnGetAsync()
    {
        //If you're not an Administrator, you can only edit your own filters

        Groups = [];

        nextGroupId = _context.FilterGroups.Where(g => g.Ownerid == ConfigOwner).Select(g => g.Groupid).Max() + 1;

        var groups = await _context.FilterGroups.AsNoTracking().Where(g => g.Ownerid == ConfigOwner)
            .OrderBy(g => g.SortOrder)
            .ThenBy(g => g.GroupName).ToListAsync();

        IQueryable<Filter> qryFilters = from f in _context.Filters.AsNoTracking()
                                        where f.Ownerid == ConfigOwner
                                        orderby f.SortOrder, f.Description
                                        select f;

        var filters = await qryFilters.ToListAsync();

        foreach (var group in groups)
        {
            var groupFilters = filters.Where(f => f.Groupid == group.Groupid);

            GroupEx groupEx = new(group)
            {
                NextFilterId = groupFilters.Any() ? groupFilters.Select(f => f.Filterid).Max() + 1 : 1
            };

            Groups.Add(groupEx);

            //Load the Filters for this group

            foreach (var filter in groupFilters)
            {
                FilterEx filterEx = new(filter)
                {
                    GroupSelect = new(Groups, nameof(FilterGroup.Groupid), nameof(FilterGroup.GroupName))
                };

                groupEx.LstFilterEx ??= [];

                groupEx.LstFilterEx.Add(filterEx);
            }
        }

        return Page();
    }

    public async Task<IActionResult> OnPostSaveAsync()
    {
        var qryGroup = from g in _context.FilterGroups
                       where g.Ownerid == ConfigOwner
                       select g;
        try
        {
            foreach (var thegroup in Groups)
            {
                if (qryGroup.Where(g => g.Groupid == thegroup.Groupid).FirstOrDefault() is FilterGroup dbGroup)
                {
                    dbGroup.SortOrder = thegroup.SortOrder;
                    dbGroup.GroupName = thegroup.GroupName;

                    if (_context.Entry(dbGroup).State == EntityState.Modified)
                    {
                        dbGroup.Moddate = DateTime.Now;
                    }
                }
                else
                {
                    //New group
                    _context.FilterGroups.Add(thegroup);
                }

                IQueryable<Filter> qryFilter = from f in _context.Filters
                                               where f.Ownerid == ConfigOwner
                                               select f;

                if (thegroup.LstFilterEx is not null)
                {
                    foreach (var filter in thegroup.LstFilterEx)
                    {
                        if (filter.Groupid == thegroup.Groupid)
                        {
                            //Filter is being updated or added to the current group

                            if (qryFilter.Where(f => f.Groupid == thegroup.Groupid &&
                                f.Filterid == filter.Filterid).FirstOrDefault() is Filter dbFilter)
                            {
                                dbFilter.SortOrder = filter.SortOrder;
                                dbFilter.Description = filter.Description;
                                dbFilter.Query = filter.Query;

                                if (_context.Entry(dbFilter).State == EntityState.Modified)
                                {
                                    dbFilter.Moddate = DateTime.Now;
                                }
                            }
                            else
                            {
                                filter.Filterid = thegroup.NextFilterId++;

                                _context.Filters.Add(filter);
                            }
                        }
                        else //Filter is being moved to a different group
                        {
                            //Add it to new group

                            filter.Filterid = Groups.Find(g => g.Groupid == filter.Groupid).NextFilterId++;

                            _context.Filters.Add(filter);

                        }
                    }
                }

                //Updates and Adds complete.  Now check if there are any filters in the database
                //that are NOT in the filters list for this group, and delete them.

                if (thegroup.LstFilterEx is not null)
                {
                    var qryIds = from f in thegroup.LstFilterEx
                                 where f.Groupid == thegroup.Groupid
                                 select f.Filterid;

                    var FilterIds = qryIds.ToList();

                    var qryFiltersToDelete = from f in _context.Filters
                                             where f.Ownerid == ConfigOwner
                                             && f.Groupid == thegroup.Groupid
                                             && !FilterIds.Contains(f.Filterid)
                                             select f;

                    _context.Filters.RemoveRange(qryFiltersToDelete);
                }
                else
                {
                    var qryFiltersToDelete = from f in _context.Filters
                                             where f.Ownerid == ConfigOwner
                                             && f.Groupid == thegroup.Groupid
                                             select f;

                    _context.Filters.RemoveRange(qryFiltersToDelete);

                }
            }

            await _context.SaveChangesAsync(); //Commit everything to the database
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
        catch (Exception ex)
        {
            ShowError(ex.Message, ex.InnerException?.Message);
            _logger.LogError(ex, ex.Message + " Details: {details}", ex.InnerException?.Message);

            return Page();
        }

        return RedirectToPage("/ConfirmDatabaseOperation", new { Item = DataItems.Configuration, Action = DataActions.Updated }); ;
    }

    public void OnPostAddGroup()
    {
        Groups.Insert(0, new()
        {
            Groupid = nextGroupId++,
            Ownerid = ConfigOwner,
            SortOrder = 50
        });

        SetDirty();

        RebuildGroupSelects();

        ModelState.Clear();

    }
    private void RebuildGroupSelects()
    {
        foreach (var group in Groups)
        {
            if (group.LstFilterEx is not null)
            {
                foreach (var filter in group.LstFilterEx)
                {
                    filter.GroupSelect = new(Groups, nameof(FilterGroup.Groupid), nameof(FilterGroup.GroupName));
                }
            }
        }
    }
    public void OnPostDeleteFilter(int GroupId, int FilterId)
    {
        var configFilter = _context.Options.Where(f => f.Configcategory == "FILTER" && f.ConfigKey == "BOOKS" && f.Ownerid == ConfigOwner).FirstOrDefault()?.ConfigValue;

        if (!string.IsNullOrEmpty(configFilter))
        {
            if (JsonSerializer.Deserialize<OptionBookFilter>(configFilter) is OptionBookFilter bookFilter)
            {
                if (bookFilter.GroupId == GroupId && bookFilter.FilterId == FilterId)
                {
                    //This is the active filter.  Warn the user and abort.
                    ShowError("Cannot delete the currently active filter.");

                    RebuildGroupSelects();

                    return;
                }

            }
        }

        if (Groups.Find(g => g.Groupid == GroupId) is GroupEx group)
        {
            if (group.LstFilterEx.Find(f => f.Filterid == FilterId) is FilterEx filter)
            {
                group.LstFilterEx.Remove(filter);
            }

        }

        RebuildGroupSelects();

        SetDirty();

        ModelState.Clear();
    }
    public void OnPostAddFilter(int ToGroup)
    {
        if (Groups.Find(g => g.Groupid == ToGroup) is GroupEx theGroup)
        {
            theGroup.LstFilterEx ??= [];

            theGroup.LstFilterEx.Insert(0, new()
            {
                Groupid = ToGroup,
                Ownerid = ConfigOwner,
                SortOrder = 50
            });

            RebuildGroupSelects();

            SetDirty();
        }

        ModelState.Clear();

    }

}
