using Oracle.ManagedDataAccess.Client;

namespace BIRL.Pages.Configuration;

[BindProperties]
public class GroupsModel : BasePageModel
{
    public GroupsModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService)
    : base(context, configuration, authorizationService)
    {
    }

    public List<FilterGroup> Groups { get; set; }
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

        Groups = await _context.FilterGroups.Where(g => g.Ownerid == FormOwner)
            .OrderBy(g => g.SortOrder)
            .ThenBy(g => g.GroupName).ToListAsync();

        return Page();
    }

    public async Task<IActionResult> OnPostSaveAsync()
    {
        IQueryable<FilterGroup> qryGroups = from g in _context.FilterGroups
                                            where g.Ownerid == FormOwner
                                            select g;
        try
        {
            foreach (FilterGroup group in Groups)
            {
                var dbGroup = qryGroups.Where(g => g.Groupid == group.Groupid).FirstOrDefault();
                if (dbGroup != null)
                {
                    dbGroup.SortOrder = group.SortOrder;
                    dbGroup.GroupName = group.GroupName;
                }
                else
                {
                    _context.FilterGroups.Add(new()
                    {
                        Groupid = group.Groupid,
                        GroupName = group.GroupName,
                        SortOrder = group.SortOrder,
                        Ownerid = group.Ownerid
                    });
                }
            }

            var qryIds = from f in Groups
                         select f.Groupid;

            var GroupIds = qryIds.ToList();

            var qryGroupsToDelete = from f in _context.FilterGroups
                                     where f.Ownerid == FormOwner
                                     && !GroupIds.Contains(f.Groupid)
                                     select f;

            _context.FilterGroups.RemoveRange(qryGroupsToDelete);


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

    public void OnPostAddGroup()
    {
        var ownerGroups = _context.FilterGroups.Where(f => f.Ownerid == FormOwner);

        int newId = ownerGroups.Any() ? ownerGroups.Max(b => b.Groupid) + 1 : 1;

        Groups.Add(new()
        {
            Groupid = newId,
            Ownerid = FormOwner,
            SortOrder = 50
        });

        SetDirty();

    }
}
