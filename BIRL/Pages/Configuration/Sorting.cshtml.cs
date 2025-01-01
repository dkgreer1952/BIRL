using Oracle.ManagedDataAccess.Client;

namespace BIRL.Pages.Configuration;

[BindProperties]
public class SortingModel : BasePageModel
{
    public SortingModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService)
        : base(context, configuration, authorizationService) { }
    public List<Sort> SortList { get; set; }
    public async Task<IActionResult> OnGetAsync()
    {
        //If you're not an Administrator, you can only edit your own sorting values

        var qrySort = from s in _context.Sorts
                      where s.Ownerid.Equals(ConfigOwner)
                      orderby s.Colorder, s.Sortcol
                      select s;

        SortList = await qrySort.ToListAsync();

        return Page();

    }

    public async Task<IActionResult> OnPostSaveAsync()
    {
        try
        {
            //Update the column sort values

            IQueryable<Sort> qrySort = from s in _context.Sorts
                                       where s.Ownerid.Equals(ConfigOwner)
                                       orderby s.Colorder, s.Sortcol
                                       select s;

            foreach (var sort in SortList)
            {
                if (qrySort.Where(s => s.Sortcol == sort.Sortcol).FirstOrDefault() is Sort dbSort)
                {
                    dbSort.AscOrder = sort.AscOrder;
                    dbSort.DescOrder = sort.DescOrder;

                    if (_context.Entry(dbSort).State == EntityState.Modified)
                    {
                        dbSort.Moddate = DateTime.Now;
                    }
                }
            }

            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            if (ex.GetBaseException() is OracleException exInner)
            {
                ReportError(ex.Message, typeof(SortingModel).ToString(), BIRLEventId.DbUpdateException,
                    exInner, exInner.StackTrace);
            }
            else
            {
                ReportError(ex.Message, typeof(SortingModel).ToString(), BIRLEventId.DbUpdateException,
                   ex, ex.StackTrace);
            }

            return Page();
        }
        catch (Exception ex)
        {
            ReportError(ex.Message, typeof(SortingModel).ToString(), BIRLEventId.None, ex, ex.StackTrace);

            return Page();
        }

        return RedirectToPage("/ConfirmDatabaseOperation", new { Item = DataItems.Configuration, Action = DataActions.Updated });
    }

}
