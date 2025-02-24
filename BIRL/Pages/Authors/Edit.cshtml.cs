using Oracle.ManagedDataAccess.Client;

namespace BIRL.Pages.Authors;
public class EditModel : BaseAuthorsPageModel
{
    public EditModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService, ILogger<EditModel> logger)
        : base(context, configuration, authorizationService, logger) { }
    public async Task<IActionResult> OnGetAsync(int AuthorId, string OwnerId)
    {
        _logger.LogInformation("Edit Author id={id}, owner={owner}", AuthorId, OwnerId);

        if ((Author = await _context.Authors.FindAsync(AuthorId, OwnerId)) is null)
        {
            ShowError($"Author with id: {AuthorId} was not found!");
            return Page();
        }

        var isAuthorized = await _authorizationService.AuthorizeAsync(
                                        User, Author,
                                        BIRLOperations.Update);
        if (!isAuthorized.Succeeded)
        {
            return StatusCode(StatusCodes.Status403Forbidden);
        }

        NumBooks = _context.Booksauthorslinks.AsNoTracking().Where(l => l.Ownerid == Author.Ownerid && l.Authorid == Author.Authorid).Count();

        return Page();
    }

    public async Task<IActionResult> OnPostSave()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        string error = null;

        Author.Authorname = StringOps.Process(Author.Authorname);
        //Author.Moddate = DateTime.Now;

        try
        {
            _context.Attach(Author).State = EntityState.Modified;

            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException ex)
        {
            //var entry = ex.Entries.Single();
            //error = HandleAuthorConcurrency(_context, entry);

            //if (error == null)
            //    _context.SaveChanges();

            ShowError("This record has been updated or deleted since this form was loaded. Cancel this form and re-edit.");
            _logger.LogError(BIRLEventId.DbUpdateConcurrencyException, "Concurrency error while attempting to save author id: {id} ownerid: {owner}", Author.Authorid, Author.Ownerid);

            return Page();
        }
        catch (DbUpdateException ex)
        {
            if (ex.GetBaseException() is OracleException exInner)
            {
                if (exInner.Number == 1)
                {
                    ModelState.AddModelError("Author.Authorname", "Author already exists");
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

        return RedirectToPage("/ConfirmDatabaseOperation", new { Item = DataItems.Author, Action = DataActions.Updated, Id = Author.Authorid, Owner = Author.Ownerid, Message = Author.Authorname });

    }

    //public static string HandleAuthorConcurrency(BIRLContext context, EntityEntry entry)
    //{
    //    var author = entry.Entity as Author ?? throw new NotSupportedException("Don't know how to handle concurrency conflicts for " +
    //        entry.Metadata.Name);

    //    var whatTheDatabaseHasNow =
    //         context.Set<Author>().AsNoTracking()
    //         .Where(p => p.Authorid == author.Authorid && p.Ownerid == author.Ownerid)
    //         .SingleOrDefault();
    //    if (whatTheDatabaseHasNow == null)
    //        return "Unable to save changes.The author was deleted by another user.";

    //    var otherUserData =
    //        context.Entry(whatTheDatabaseHasNow);

    //    foreach (var property in entry.Metadata.GetProperties())
    //    {
    //        var theOriginalValue = entry
    //            .Property(property.Name).OriginalValue;
    //        var otherUserValue = otherUserData
    //            .Property(property.Name).CurrentValue;
    //        var whatIWantedItToBe = entry
    //            .Property(property.Name).CurrentValue;

    //        // TODO: Logic to decide which value should be written to database
    //        //    if (property.Name ==
    //        //        nameof(Author.Authorname))
    //        //    {
    //        //        entry.Property(property.Name).CurrentValue =
    //        //        //... your code to pick which PublishedOn to use
    //        //}

    //        entry.Property(property.Name).OriginalValue =
    //            otherUserData.Property(property.Name)
    //                .CurrentValue;
    //    }

    //    return null;
    //}

}

