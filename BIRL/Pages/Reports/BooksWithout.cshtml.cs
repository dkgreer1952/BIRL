namespace BIRL.Pages.Reports
{
    public enum RefDataType
    {
        Authors,
        Genres,
        Lists
    }

    public class BooksWithoutModel : BasePageModel
    {
        [BindProperty(SupportsGet = true)]
        public RefDataType refDataType { get; set; }

        public List<Book> Books;
        public BooksWithoutModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) : base(context, configuration, authorizationService)
        {
        }
        public void OnGet()
        {
            IQueryable<Book> qry = from b in _context.Books.AsNoTracking()
                                   where b.Ownerid == DataOwner
                                   orderby b.Title
                                   select b;

            switch (refDataType)
            {
                case RefDataType.Authors:
                    qry = qry.Where(a => a.Booksauthorslinks.Count == 0); break;
                case RefDataType.Genres:
                    qry = qry.Where(g => g.Booksgenrelinks.Count == 0); break;
                case RefDataType.Lists:
                    qry = qry.Where(l => l.Bookslistslinks.Count == 0); break;
                default: break;
            }

            Books = qry.ToList();

        }
    }
}
