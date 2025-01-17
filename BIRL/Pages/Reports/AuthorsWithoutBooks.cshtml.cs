namespace BIRL.Pages.Reports;

public class AuthorsWithoutBooksModel : BasePageModel
{
    public AuthorsWithoutBooksModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService, ILogger<AuthorsWithoutBooksModel> logger)
        : base(context, configuration, authorizationService, logger) { }

    public List<Author> Authors;

    public void OnGet()
    {
        var qryAuthorsWithoutBooks = from a in _context.Authors
                                     where a.Ownerid == DataOwner && a.Booksauthorslinks.Count == 0
                                     orderby a.Authorid descending
                                     select a;

        _logger.LogInformation("OnGet AuthorsWithoutBooks:\n{sql}", qryAuthorsWithoutBooks.ToQueryString());

        Authors = [.. qryAuthorsWithoutBooks];
    }
}
