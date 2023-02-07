
using Oracle.ManagedDataAccess.Client;

namespace BIRL.Pages.Configuration
{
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
        public List<Filter> Filters { get; set; }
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

            var qryFilters = from f in _context.Filters
                             where f.Ownerid == Ownerid && f.Groupid == GroupId
                             orderby f.SortOrder, f.Description
                             select f;

            if (await qryFilters.AnyAsync())
            {
                Filters = await qryFilters.ToListAsync();
            }

            return Page();
        }

        public async Task<IActionResult> OnPostSaveAsync()
        {
            try
            {
                foreach (var filter in Filters)
                {
                    var dbFilter = _context.Filters.Where(
                        f => f.Ownerid == filter.Ownerid &&
                        f.Groupid == filter.Groupid &&
                        f.Filterid == filter.Filterid).FirstOrDefault();

                    if (dbFilter != null)
                    {
                        dbFilter.SortOrder = filter.SortOrder;
                        dbFilter.Description = filter.Description;
                        dbFilter.Query = filter.Query;
                    }
                    else
                    {
                        _context.Filters.Add(filter);
                    }
                }

                var qryIds = from f in Filters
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
                    if(groupId == GroupId2 && filterId == id)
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

            SetDirty();

            ModelState.Clear();
        }

        public void OnPostAddFilter()
        {
            Filters.Insert(0,new()
            {
                Groupid = GroupId2,
                Ownerid = Ownerid2,
                SortOrder = 50
            });

            SetDirty();

            ModelState.Clear();
        }
    }
}
