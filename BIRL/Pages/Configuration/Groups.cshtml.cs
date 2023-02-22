using Microsoft.AspNetCore.Mvc.Rendering;
using Oracle.ManagedDataAccess.Client;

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
public class GroupsModel : BasePageModel
{
    public GroupsModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService)
    : base(context, configuration, authorizationService)
    {
    }

    public List<GroupEx> Groups { get; set; }
    public string FormOwner { get; set; }

    public async Task<IActionResult> OnGetAsync()
    {
        FormOwner = ConfigOwner;

        var qryFilter = from s in _context.Birlconfigs
                        where s.Ownerid.Equals(FormOwner)
                        && s.Configcategory.Equals("FILTER")
                        orderby s.ConfigKey
                        select s;

        var configRec = qryFilter.AsNoTracking().FirstOrDefault();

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

        Groups = new();

        var groups = await _context.FilterGroups.Where(g => g.Ownerid == FormOwner)
            .OrderBy(g => g.SortOrder)
            .ThenBy(g => g.GroupName).ToListAsync();

        IQueryable<Filter> qryFilters = from f in _context.Filters
                                        where f.Ownerid == FormOwner
                                        select f;

        foreach (var group in groups)
        {
            GroupEx groupEx = new(group);

            Groups.Add(groupEx);

            var qry = qryFilters.Where(f => f.Groupid == group.Groupid);

            groupEx.NextFilterId = qry.Any() ? qry.Select(f => f.Filterid).Max() + 1 : 1;

            //Load the Filters for this group

            var lstFilters = qry.OrderBy(f => f.SortOrder).ThenBy(f => f.Description).ToList();

            groupEx.LstFilterEx = new();

            foreach (var filter in lstFilters)
            {
                FilterEx filterEx = new(filter)
                {
                    GroupSelect = new(Groups, nameof(FilterGroup.Groupid), nameof(FilterGroup.GroupName))
                };

                groupEx.LstFilterEx.Add(filterEx);
            }
        }

        return Page();
    }

    public async Task<IActionResult> OnPostSaveAsync()
    {
        var qryGroup = from g in _context.FilterGroups
                       where g.Ownerid == FormOwner
                       select g;
        try
        {
            foreach (var thegroup in Groups)
            {
                var dbGroup = qryGroup.Where(g => g.Groupid == thegroup.Groupid).FirstOrDefault();

                if (dbGroup != null)
                {
                    dbGroup.SortOrder = thegroup.SortOrder;
                    dbGroup.GroupName = thegroup.GroupName;
                }
                else
                {
                    //New group
                    _context.FilterGroups.Add(thegroup);
                }

                IQueryable<Filter> qryFilter = from f in _context.Filters
                                               where f.Ownerid == FormOwner
                                               select f;

                if (thegroup.LstFilterEx != null)
                {
                    foreach (var filter in thegroup.LstFilterEx)
                    {
                        if (filter.Groupid == thegroup.Groupid)
                        {
                            //Filter is being updated or added to the current group

                            var dbFilter = qryFilter.Where(f =>
                                f.Groupid == thegroup.Groupid &&
                                f.Filterid == filter.Filterid).FirstOrDefault();

                            if (dbFilter != null) //Found it.  Update fields
                            {
                                dbFilter.SortOrder = filter.SortOrder;
                                dbFilter.Description = filter.Description;
                                dbFilter.Query = filter.Query;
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

                if (thegroup.LstFilterEx != null)
                {
                    var qryIds = from f in thegroup.LstFilterEx
                                 where f.Groupid == thegroup.Groupid
                                 select f.Filterid;

                    var FilterIds = qryIds.ToList();

                    var qryFiltersToDelete = from f in _context.Filters
                                             where f.Ownerid == FormOwner 
                                             && f.Groupid == thegroup.Groupid
                                             && !FilterIds.Contains(f.Filterid)
                                             select f;

                    _context.Filters.RemoveRange(qryFiltersToDelete);
                }
                else
                {
                    var qryFiltersToDelete = from f in _context.Filters
                                             where f.Ownerid == FormOwner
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

        return RedirectToPage("/ConfirmDatabaseOperation", new { Item = DataItems.Configuration, Action = "Updated" }); ;
    }

    public void OnPostAddGroup()
    {
        int nextId = _context.FilterGroups.Where(g => g.Ownerid == FormOwner).Select(g => g.Groupid).Max() + 1;

        Groups.Insert(0, new()
        {
            Groupid= nextId,
            Ownerid = FormOwner,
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
            if (group.LstFilterEx != null)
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
        var config = _context.Birlconfigs.Where(f => f.Configcategory == "FILTER" && f.ConfigKey == "BOOKS" && f.Ownerid == FormOwner).FirstOrDefault();

        var configFilter = config?.ConfigValue;

        if (!string.IsNullOrEmpty(configFilter))
        {
            string[] configValues = configFilter.Split('/', StringSplitOptions.TrimEntries);

            if (configValues.Length == 2 && int.TryParse(configValues[0], out int groupId) && int.TryParse(configValues[1], out int filterId))
            {
                if (groupId == GroupId && filterId == FilterId)
                {
                    //This is the active filter.  Warn the user and abort.
                    ReportError("Cannot delete the currently active filter.");

                    RebuildGroupSelects();

                    return;
                }
            }
        }

        var group = Groups.Find(g => g.Groupid == GroupId);

        if (group != null)
        {
            var filter = group.LstFilterEx.Find(f => f.Filterid == FilterId);

            if (filter != null)
            {
                group.LstFilterEx.Remove(filter);
            }

        }

        RebuildGroupSelects();

        SetDirty();

        ModelState.Clear();
    }

    public void OnPostAddFilter(int groupId)
    {
        //groupId will always be 1 as filters are always initially inserted into the default group

        var theGroup = Groups.Find(g => g.Groupid == groupId);

        if (theGroup != null)
        {
            theGroup.LstFilterEx ??= new();

            theGroup.LstFilterEx.Insert(0, new()
            {
                Groupid = groupId,
                Ownerid = FormOwner,
                SortOrder = 50
            });

            RebuildGroupSelects();

            SetDirty();
        }


        ModelState.Clear();
    }

}
