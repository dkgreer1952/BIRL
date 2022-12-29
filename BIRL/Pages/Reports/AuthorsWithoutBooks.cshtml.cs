using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BIRL.Pages.Reports
{
    public class AuthorsWithoutBooksModel : BasePageModel
    {
        public AuthorsWithoutBooksModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) : base(context, configuration, authorizationService)
        {
        }

        public List<Author> Authors;

        public void OnGet()
        {
            var qryAuthorsWithoutBooks = from a in _context.Authors
                                         .Where(a => a.Ownerid == DataOwner).OrderByDescending(a => a.Authorid)
                                         .Include(l => l.Booksauthorslinks)
                                         .Where(l => l.Booksauthorslinks.Count == 0)
                                         select a;

            Authors = qryAuthorsWithoutBooks.ToList();
        }
    }
}
