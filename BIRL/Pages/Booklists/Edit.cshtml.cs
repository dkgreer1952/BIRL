using Microsoft.AspNetCore.Mvc.Rendering;
using Oracle.ManagedDataAccess.Client;

namespace BIRL.Pages.Booklists;

public class EditModel : BooklistBasePageModel
{
    public EditModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService)
        : base(context, configuration, authorizationService) { }
    public async Task<IActionResult> OnGetAsync(int Listid, string OwnerId)
    {
        if ((booklist = await _context.Lists.FindAsync(Listid, OwnerId)) is null)
        {
            ReportError($"Booklist with Listid {Listid} not found.");
            return Page();
        }

        var isAuthorized = await _authorizationService.AuthorizeAsync(
                                        User, booklist,
                                        BIRLOperations.Update);
        if (!isAuthorized.Succeeded)
        {
            return RedirectToPage("/Errors/Forbid");
        }

        IQueryable<String> qryStatus = from l in _context.Lists
                                       where l.Ownerid == ConfigOwner
                                       && l.Status != null && !YesOrNo.Contains(l.Status)
                                       select l.Status;

        List<string> list = [.. qryStatus.AsNoTracking().Distinct()];

        if (list.Count > 0)
        {
            statusList = new SelectList(list);
        }

        return Page();
    }
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        booklist.Moddate = DateTime.Now;

        try
        {
            _context.Attach(booklist).State = EntityState.Modified;

            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException ex)
        {
            ReportError($"Booklist: {booklist.Listname} was deleted by another process.", typeof(EditModel).ToString(),
               BIRLEventId.DbUpdateConcurrencyException, ex);
            return Page();
        }
        catch (DbUpdateException ex)
        {
            if (ex.GetBaseException() is OracleException exInner)
            {
                if (exInner.Number == 1)
                {
                    ModelState.AddModelError("booklist.Listname", "Booklist name already exists");
                }
                else
                {
                    ReportError(exInner.Message, typeof(EditModel).ToString(), BIRLEventId.DbUpdateException, exInner, exInner.StackTrace);
                }
            }
            else
            {
                ReportError(ex.Message, typeof(EditModel).ToString(), BIRLEventId.None, ex, ex.StackTrace);
            }

            return Page();
        }

        return RedirectToPage("/ConfirmDatabaseOperation", new { Item = DataItems.Booklist, Action = DataActions.Updated, Id = booklist.Listid, Owner = booklist.Ownerid, Message = booklist.Listname });

    }
}

