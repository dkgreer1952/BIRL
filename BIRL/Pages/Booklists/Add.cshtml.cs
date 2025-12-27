using Microsoft.AspNetCore.Mvc.Rendering;
using Oracle.ManagedDataAccess.Client;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
namespace BIRL.Pages.Booklists;

public class AddModel : BooklistBasePageModel
{
    public AddModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService, IOptionsValues options, ILogger<AddModel> logger)
        : base(context, configuration, authorizationService, options, logger) { }
    public IActionResult OnGet()
    {
        _logger.LogInformation("AddBooklist opened");

        var OwnerLists = _context.Lists.Where(q => q.Ownerid == DataOwner);
        booklist.Ownerid = ConfigOwner;
        booklist.Listid = OwnerLists.Any() ? OwnerLists.Max(b => b.Listid) + 1 : 1;

        var qryStatus = from l in _context.Lists
                        where l.Ownerid == ConfigOwner
                         && l.Status != null && !YesOrNo.Contains(l.Status)
                        select l.Status;

        List<string> list = [.. qryStatus.AsNoTracking().Distinct()];

        if (list.Count > 0)
        {
            statusList = new SelectList(list);
        }

        qtys = [];
        jsonQtys = JsonSerializer.Serialize(qtys);

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        try
        {
            await _context.Lists.AddAsync(booklist);

            var jsonOptions = new JsonSerializerOptions
            {
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
                WriteIndented = false,
                PropertyNameCaseInsensitive = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                NumberHandling = JsonNumberHandling.AllowReadingFromString
            };

            qtys = JsonSerializer.Deserialize<List<QtyElement>>(jsonQtys, jsonOptions);

            foreach (var qty in qtys)
            {
                _context.ListsQtys.Add(new()
                {
                    Listid = qty.Listid,
                    Rank = qty.Rank,
                    Qty = qty.Qty,
                    Ownerid = qty.Ownerid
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
                    ModelState.AddModelError("booklist.Listname", "Booklist name already exists");
                }
                else
                {
                    ShowError(exInner.Message, exInner.InnerException?.Message);
                }

                _logger.LogError(BIRLEventId.DbUpdateException, exInner, exInner.Message + " Details: {details}", exInner.InnerException?.Message);

            }
            else
            {
                ShowError(ex.Message, ex.InnerException?.Message);
                _logger.LogError(BIRLEventId.DbUpdateException, ex, ex.Message + " Details: {details}", ex.InnerException?.Message);
            }

            return Page();
        }

        if (_context.Lists.Where(l => l.Ownerid == booklist.Ownerid && l.Listname == booklist.Listname).FirstOrDefault() is List theList)
        {
            booklist.Listid = theList.Listid;
        }

        return RedirectToPage(ConfirmPage, new BCMessage(DataItems.Booklist, DataActions.Added, booklist.Listid, booklist.Ownerid, booklist.Listname));
    }

}

