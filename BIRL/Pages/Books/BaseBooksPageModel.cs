using Microsoft.AspNetCore.Mvc.Rendering;
using BIRL_Lib;
using System.ComponentModel.DataAnnotations;

namespace BIRL.Pages.Books;

static public class Actions
{
    public const string Save = "Save";
    public const string SearchISBN = "SearchISBN";
    public const string AssignVolume = "AssignVolume";
    public const string AssignAuthor = "AssignAuthor";
    public const string UnassignAuthor = "UnassignAuthor";
    public const string AssignList = "AssignList";
    public const string UnassignList = "UnassignList";
    public const string AssignGenre = "AssignGenre";
    public const string UnassignGenre = "UnassignGenre";
    public const string AddNewAuthor = "AddNewAuthor";
}

public class Booklist
{
    public Booklist() { }

    public Booklist(List inList, int? inRank, bool bAdded = false)
    {
        Listid = inList.Listid;
        ListName = inList.Listname;
        Description = inList.Description;
        Rank = inRank;
        Ownerid = inList.Ownerid;
        Added = bAdded;
    }
    public int Listid { get; set; }
    public string ListName { get; set; }
    public string Description { get; set; }
    public int? Rank { get; set; }
    public string Ownerid { get; set; }
    public bool Added { get; set; }
}

public class BaseBooksPageModel : BasePageModel
{
    public BaseBooksPageModel(BIRLContext context,
        IConfiguration configuration,
        IAuthorizationService authorizationService) : base(context, configuration, authorizationService)
    {

    }

    // The DateValidator implementation below is adequate for server-side validation at post
    // If client-side validation is desired, see
    // https://docs.microsoft.com/en-us/aspnet/core/mvc/models/validation?view=aspnetcore-6.0#custom-client-side-validation
    //specifically the IClientModelValidator for client-side validation paragraph
    public class DateValidator : ValidationAttribute
    {
        public override bool IsValid(object value)
        {
            return string.IsNullOrWhiteSpace((string)value) || DateTime.TryParse((string)value, out _);
        }
    }

    #region Properties
    [BindProperty(SupportsGet = true)]
    public string msgInfo { get; set; }

    [BindProperty(SupportsGet = true)]
    public Book Book { get; set; }

    [BindProperty(SupportsGet = true)]
    public bool chkHardcover { get; set; }

    [BindProperty(SupportsGet = true)]
    public bool chkPaperback { get; set; }

    [BindProperty(SupportsGet = true)]
    public bool chkKindle { get; set; }

    [BindProperty(SupportsGet = true)]
    public bool chkNook { get; set; }

    [BindProperty(SupportsGet = true)]
    public int SelectedAuthorId { get; set; }

    [BindProperty(SupportsGet = true)]
    public int SelectedListId { get; set; }

    [BindProperty(SupportsGet = true)]
    public int SelectedGenreId { get; set; }

    [BindProperty(SupportsGet = true)]
    public List<Genre> AssignedGenres { get; set; }

    [BindProperty(SupportsGet = true)]
    public List<Author> AssignedAuthors { get; set; }

    [BindProperty(SupportsGet = true)]
    public List<Booklist> AssignedLists { get; set; }

    [BindProperty(SupportsGet = true)]
    public string NewAuthors { get; set; }

    [BindProperty(SupportsGet = true)]
    public string Mode { get; set; }

    [BindProperty(SupportsGet = true)]
    public string Message { get; set; }

    [BindProperty(SupportsGet = true)]
    public string Action { get; set; }

    [BindProperty(SupportsGet = true)]
    public int DeleteAuthorID { get; set; }

    [BindProperty(SupportsGet = true)]
    public int DeleteListID { get; set; }

    [BindProperty(SupportsGet = true)]
    public int DeleteGenreID { get; set; }

    [BindProperty(SupportsGet = true)]
    [DateValidator(ErrorMessage = "Invalid date")]
    [Display(Name = "Acquired")]
    public string AcquiredStr { get; set; }

    [BindProperty(SupportsGet = true)]
    [DateValidator(ErrorMessage = "Invalid date")]
    [Display(Name = "Read")]
    public string ReadStr { get; set; }

    public BookInfo[] Volumes { get; set; }

    public int? SelectedVolume { get; set; } = null;
    #endregion

    public SelectList UnassignedAuthors { get; set; }
    public SelectList UnassignedLists { get; set; }
    public SelectList UnassignedGenres { get; set; }

    private class UnassignedAuthorsList { }
    private class UnassignedListsList { }
    private class UnassignedGenresList { }

    private class AssignedAuthorsList { }
    private class AssignedListsList { }
    private class AssignedGenresList { }
    private async Task<UnassignedAuthorsList> LoadUnassignedAuthorsAsync()
    {
        // Refresh authors dropist
        IQueryable<Author> qryUnassignedAuthors = from a in _context.Authors.AsNoTracking()
                                                  where a.Ownerid.Equals(Book.Ownerid)
                                                  orderby a.Authorname.ToLower()
                                                  select a;

        if (AssignedAuthors != null)
        {
            var AssignedAuthorIds = from a in AssignedAuthors
                                    select a.Authorid;

            qryUnassignedAuthors = qryUnassignedAuthors.Where(a => !AssignedAuthorIds.ToList().Contains(a.Authorid));
        }

        UnassignedAuthors = new SelectList(await qryUnassignedAuthors.ToListAsync(), nameof(Author.Authorid), nameof(Author.Authorname));

        return new UnassignedAuthorsList();
    }
    private async Task<UnassignedListsList> LoadUnassignedListsAsync()
    {
        //Refresh booklists droplist

        IQueryable<List> qryUnassignedLists = from l in _context.Lists.AsNoTracking()
                                              where l.Ownerid.Equals(Book.Ownerid)
                                              orderby l.Listname
                                              select l;


        if (AssignedLists != null)
        {
            var AssignedListIds = from l in AssignedLists
                                  select l.Listid;

            qryUnassignedLists = qryUnassignedLists.Where(l => !AssignedListIds.ToList().Contains(l.Listid));
        }

        UnassignedLists = new SelectList(await qryUnassignedLists.ToListAsync(), nameof(List.Listid), nameof(List.Listname));

        return new UnassignedListsList();

    }
    private async Task<UnassignedGenresList> LoadUnassignedGenresAsync()
    {
        //Refresh Genres droplist

        IQueryable<Genre> qryUnassignedGenres = from g in _context.Genres.AsNoTracking()
                                                where g.Ownerid.Equals(Book.Ownerid)
                                                orderby g.Genrename
                                                select g;

        if (AssignedGenres != null)
        {
            var AssignedGenreIds = from g in AssignedGenres
                                   select g.Genreid;

            qryUnassignedGenres = qryUnassignedGenres.Where(g => !AssignedGenreIds.ToList().Contains(g.Genreid));
        }

        UnassignedGenres = new SelectList(await qryUnassignedGenres.ToListAsync(), nameof(Genre.Genreid), nameof(Genre.Genrename));

        return new UnassignedGenresList();

    }
    protected async Task LoadDropListsAsync()
    {
        //The parallel, asynchronous code below isn't supported on SQL Server.
        //It will throw an InvalidOperation fault.  It does however seem to
        //work on Oracle. 😊
        //See: https://docs.microsoft.com/en-us/ef/core/miscellaneous/async

        Task<UnassignedAuthorsList> UnassignedAuthorsTask = LoadUnassignedAuthorsAsync();
        Task<UnassignedListsList> UnassignedListsTask = LoadUnassignedListsAsync();
        Task<UnassignedGenresList> UnassignedGenresTask = LoadUnassignedGenresAsync();

        await Task.WhenAll(UnassignedAuthorsTask, UnassignedListsTask, UnassignedGenresTask);
    }
    private async Task<AssignedAuthorsList> GetAssignedAuthorsAsync()
    {

        var qryAssignedAuthors = from l in _context.Booksauthorslinks
                                   .Include(l => l.Author).AsNoTracking()
                                 where l.Bookid.Equals(Book.Bookid) && l.Ownerid.Equals(Book.Ownerid)
                                 orderby l.Author.Authorname
                                 select l.Author;

        AssignedAuthors = await qryAssignedAuthors.ToListAsync();

        return new AssignedAuthorsList();

    }
    private async Task<AssignedListsList> GetAssignedListsAsync()
    {
        var qryAssignedLists = from l in _context.Bookslistslinks
                               .Include(l => l.List).AsNoTracking()
                               where l.Bookid.Equals(Book.Bookid) && l.Ownerid.Equals(Book.Ownerid)
                               orderby l.List.Listname
                               select new Booklist(l.List, l.Rank, false);

        AssignedLists = await qryAssignedLists.ToListAsync();

        return new AssignedListsList();
    }
    private async Task<AssignedGenresList> GetAssignedGenresAsync()
    {
        var qryAssignedGenres = from g in _context.Booksgenrelinks
                                  .Include(g => g.Genre).AsNoTracking()
                                where g.Bookid.Equals(Book.Bookid) && g.Ownerid.Equals(Book.Ownerid)
                                orderby g.Genre.Genrename
                                select g.Genre;

        AssignedGenres = await qryAssignedGenres.ToListAsync();

        return new AssignedGenresList();

    }

    protected async Task GetAssignments()
    {
        //The parallel, asynchronous code below isn't supported on SQL Server.
        //It will throw an InvalidOperation fault.  It does however seem to
        //work on Oracle. 😊
        //See: https://docs.microsoft.com/en-us/ef/core/miscellaneous/async

        Task<AssignedAuthorsList> AssignedAuthorsTask = GetAssignedAuthorsAsync();
        Task<AssignedListsList> AssignedListsTask = GetAssignedListsAsync();
        Task<AssignedGenresList> AssignedGenresTask = GetAssignedGenresAsync();

        await Task.WhenAll(AssignedAuthorsTask, AssignedListsTask, AssignedGenresTask);
    }


    //This function is responsible for responding to drop list selections for Authors, Book Lists, and Genres
    //and also to Delete buttons for these.
    protected void InitForm()
    {
        //Fetch form values for the dynamic fields (i.e. read the screen) from the POST
        //and put them into the model variables for the screen to redraw.

        foreach (var key in Request.Form.Keys)
        {
            if (key.StartsWith("list.id") && int.TryParse(Request.Form[key], out int listid))
            {
                //Another page or process could have deleted this list out from under us since the last form load
                //Verify it still exists before adding it to the AssignedLists

                var theList = _context.Lists.Find(listid, Book.Ownerid);

                if (theList != null)
                {
                    var rank = Request.Form[$"list.rank.{listid}"];

                    int? nrank = null;

                    if (!string.IsNullOrEmpty(rank))
                    {
                        //This parse should always succeed because the input is type number
                        if (int.TryParse(rank, out int irank))
                        {
                            nrank = irank;
                        }
                        else
                        {
                            ReportError($"Rank for list id {listid} must be numeric");
                        }
                    }

                    var IsAdded = Request.Form[$"list.added.{listid}"];

                    AssignedLists.Add(new Booklist
                    {
                        Listid = theList.Listid,
                        ListName = theList.Listname,
                        Rank = nrank,
                        Description = theList.Description,
                        Ownerid = theList.Ownerid,
                        Added = !string.IsNullOrEmpty(IsAdded)
                    });
                }
            }
            else if (key.StartsWith("author.id") && int.TryParse(Request.Form[key], out int authorid))
            {
                //Another page or process could have deleted this author out from under us since the last form load
                //Verify it still exists before adding it to the AssignedAuthors

                var theAuthor = _context.Authors.Find(authorid, Book.Ownerid);

                if (theAuthor != null)
                {
                    AssignedAuthors.Add(new Author
                    {
                        Authorname = theAuthor.Authorname, //Author name may have been edited
                        Authorid = authorid,
                        Ownerid = Book.Ownerid
                    });
                }
            }
            else if (key.StartsWith("genre.id") && int.TryParse(Request.Form[key], out int genreid))
            {
                //Another page or process could have deleted this genre out from under us since the last form load
                //Verify it still exists before adding it to the AssignedGenres

                var theGenre = _context.Genres.Find(genreid, Book.Ownerid);

                if (theGenre != null)
                {
                    AssignedGenres.Add(theGenre);
                }
            }
            else if (key == "volume" && int.TryParse(Request.Form[key], out int volume))
            {
                SelectedVolume = volume;
            }
        }

        //Dispatch actions

        switch (Action)
        {
            case Actions.SearchISBN:
                if (!string.IsNullOrWhiteSpace(Book.Isbn))
                {
                    if (ISBN.IsValid(Book.Isbn, out string ISBNError))
                    {
                        Volumes = BookService.SearchISBN(_settings.Google.ApplicationName, _settings.Google.APIKey, ISBN.StripISBN(Book.Isbn), out ISBNError);

                        if (!string.IsNullOrEmpty(ISBNError))
                        {
                            ModelState.AddModelError("Book.Isbn", ISBNError);
                        }
                        else if (Volumes != null)
                        {
                            if (Volumes.Length == 1)
                            {
                                AssignVolume(Volumes[0]);
                            }
                        }
                    }
                }
                break;
            case Actions.AssignVolume:
                if (SelectedVolume != null)
                {
                    Volumes = BookService.SearchISBN(_settings.Google.ApplicationName, _settings.Google.APIKey, ISBN.StripISBN(Book.Isbn), out _);
                    AssignVolume(Volumes[(int)SelectedVolume]);
                }
                else
                {
                    ModelState.AddModelError("Book.Isbn", "No record selected");
                }
                break;
            case Actions.AddNewAuthor: AddNewAuthor(); break;
            case Actions.AssignAuthor: AssignAuthor(); break;
            case Actions.UnassignAuthor: UnassignAuthor(); break;
            case Actions.AssignList: AssignList(); break;
            case Actions.UnassignList: UnassignList(); break;
            case Actions.AssignGenre: AssignGenre(); break;
            case Actions.UnassignGenre: UnassignGenre(); break;
            default:
                break;
        }

        //Here if a post was made which modified the form content
        SetDirty();

    }
    protected void AssignVolume(BookInfo volume)
    {
        if (string.IsNullOrEmpty(Book.Title.Trim()) || Book.Title.Equals("Searching for Title"))
        {
            Book.Title = volume.Title;
        }

        if (string.IsNullOrEmpty(Book.Description))
        {
            Book.Description = volume.Description;
        }
        else if (Book.Description != volume.Description)
        {
            Book.Description = $"{Book.Description}\r\n\r\n{volume.Description}";
        }

        if (DateTime.TryParse(volume.Published, out DateTime dtPublished))
        {
            Book.Published = dtPublished.ToString("MM/dd/yyyy");
        }
        else
        {
            Book.Published = volume.Published;
        }

        if (!string.IsNullOrEmpty(volume.PreviewLink))
        {
            Book.PreviewUrl = volume.PreviewLink;
            Book.ThumbnailUrl = volume.Thumbnail;
        }

        string Authors = string.Empty;

        if (volume.Authors != null)
        {
            int a = 0;

            foreach (string author in volume.Authors)
            {
                if (a == 0)
                {
                    Authors = author;
                }
                else
                {
                    Authors += ", " + author;
                }

                a++;

                //Try to locate this author in lstUnassignedAuthors, and assign it

                string authorLast = string.Empty;
                string authorMI = string.Empty;
                string authorFirst = string.Empty;

                //Put the author name in the form "last, first [MI]"
                string[] splitted = author.Split(' ');
                if (splitted != null)
                {
                    authorLast = splitted[^1];
                    authorFirst = splitted[0];

                    if (splitted.Length > 2) //There's a MI
                    {
                        authorMI = splitted[1];
                    }

                    string authorName = $"{authorLast}, {authorFirst} {authorMI}".Trim();

                    string authorSearch = authorName;

                    //See if this author is already assigned to this book

                    if (!AssignedAuthors.Any(a => a.Authorname.Equals(authorSearch, StringComparison.OrdinalIgnoreCase) && a.Ownerid.Equals(Book.Ownerid)))
                    {
                        //See if we have an author by this name in the database

                        var qryExistingAuthor = from x in _context.Authors
                                                where x.Ownerid.Equals(Book.Ownerid)
                                                select x;

                        var ExistingAuthor = qryExistingAuthor.Where(x => x.Authorname.Equals(authorSearch)).FirstOrDefault();

                        if (ExistingAuthor == null)
                        {
                            //The search failed.  
                            //If there's a MI, we may not have it in the database.  Try omitting it, and search again.

                            authorName = $"{authorLast}, {authorFirst}".Trim();

                            ExistingAuthor = qryExistingAuthor.Where(x => x.Authorname.Equals(authorName)).FirstOrDefault();

                            if (ExistingAuthor == null)
                            {
                                //Still no match.  As a last attempt, consider that the last name may
                                //be in two parts.

                                authorName = $"{authorMI} {authorLast}, {authorFirst}".Trim();
                                ExistingAuthor = qryExistingAuthor.Where(x => x.Authorname.Equals(authorName)).FirstOrDefault();
                            }
                        }

                        if (ExistingAuthor != null) //Found a matching author in the database.
                        {
                            //Verify that the author just found is not already in AssignedAuthors
                            //before we add them.

                            if (!AssignedAuthors.Any(a => a.Authorid.Equals(ExistingAuthor.Authorid)
                                                                        && a.Ownerid.Equals(ExistingAuthor.Ownerid)))
                            {
                                AssignedAuthors.Add(new Author
                                {
                                    Authorid = ExistingAuthor.Authorid,
                                    Authorname = ExistingAuthor.Authorname,
                                    Ownerid = ExistingAuthor.Ownerid
                                });
                            };
                        }
                        else
                        {
                            if (a > 1)
                            {
                                NewAuthors += $";{authorName}";
                            }
                            else
                            {
                                NewAuthors += authorName;
                            }

                        }
                    }
                }
            }
        }

        string Genres = string.Empty;

        if (volume.Genres != null)
        {
            int g = 0;

            foreach (string genre in volume.Genres)
            {
                if (g == 0)
                {
                    Genres = genre;
                }
                else
                {
                    Genres += ", " + genre;
                }

                g++;

                //If this genre is not already assigned, see if we have it in the database
                if (!AssignedGenres.Any(g => g.Genrename.Equals(genre, StringComparison.OrdinalIgnoreCase)))
                {
                    var qryGenre = from x in _context.Genres
                                   where x.Genrename.Equals(genre) && x.Ownerid.Equals(Book.Ownerid)
                                   select x;

                    var ExistingGenre = qryGenre.FirstOrDefault();

                    if (ExistingGenre != null) //Found it.  Assign it
                    {
                        AssignedGenres.Add(ExistingGenre);
                    }
                    //If not found, do nothing
                }
            }
        }

        //Display a toast message.

        string isEBook = string.Empty;

        if (volume.IsEBook != null)
        {
            isEBook = volume.IsEBook.ToString();
        }

        msgInfo = $"Title: {volume.Title}\r\nAuthor(s): {Authors}\r\nGenre(s): {Genres}\r\nEBook: {isEBook}";

        Volumes = null;

    }
    protected void AddNewAuthor()
    {
        //Add this author to the database and assign them to the book
        string NewAuthor = Request.Form["newauthor"];

        _context.Authors.Add(new Author
        {
            Authorname = NewAuthor,
            Ownerid = Book.Ownerid
        });

        _context.SaveChanges();

        var qryNewAuthor = from a in _context.Authors
                           where a.Authorname.Equals(NewAuthor) && a.Ownerid.Equals(Book.Ownerid)
                           select a;

        var theAuthor = qryNewAuthor.FirstOrDefault();

        if (theAuthor != null)
        {
            AssignedAuthors.Add(theAuthor);

            AssignedAuthors.Sort((a, b) => a.Authorname.CompareTo(b.Authorname));
        }

        //Rebuild NewAuthors

        string[] theAuthors = NewAuthors.Split(';');
        NewAuthors = string.Empty;

        int i = 0;
        foreach (string author in theAuthors)
        {
            if (author != NewAuthor)
            {
                if (i > 0)
                {
                    NewAuthors += $";{author}";
                }
                else
                {
                    NewAuthors = author;
                }
                i++;
            }
        }
    }
    protected void AssignAuthor()
    {
        if (SelectedAuthorId != 0)
        {
            var theAuthor = _context.Authors.Find(SelectedAuthorId, Book.Ownerid);

            if (theAuthor != null)
            {
                AssignedAuthors.Add(theAuthor);

                AssignedAuthors.Sort((a, b) => a.Authorname.CompareTo(b.Authorname));
            }
            else
            {
                ReportError($"Author with id: {SelectedAuthorId} not found");
            }
        }
    }
    protected void UnassignAuthor()
    {
        if (DeleteAuthorID != 0)
        {
            AssignedAuthors.Remove(AssignedAuthors.Find(a => a.Authorid.Equals(DeleteAuthorID)));
        }
    }
    protected void AssignList()
    {
        if (SelectedListId != 0)
        {
            var theList = _context.Lists.Find(SelectedListId, Book.Ownerid);

            if (theList != null)
            {
                AssignedLists.Add(new(theList, null, true));

                AssignedLists.Sort((a, b) => a.ListName.CompareTo(b.ListName));
            }
            else
            {
                ReportError($"List with id: {SelectedListId} was not found");
            }
        }
    }
    protected void UnassignList()
    {
        if (DeleteListID != 0)
        {
            AssignedLists.Remove(AssignedLists.Find(a => a.Listid.Equals(DeleteListID)));
        }
    }
    protected void AssignGenre()
    {
        if (SelectedGenreId != 0)
        {
            var theGenre = _context.Genres.Find(SelectedGenreId, Book.Ownerid);

            if (theGenre != null)
            {
                AssignedGenres.Add(theGenre);

                AssignedGenres.Sort((a, b) => a.Genrename.CompareTo(b.Genrename));
            }
            else
            {
                ReportError($"Genre with id {SelectedGenreId} not found");
            }
        }
    }
    protected void UnassignGenre()
    {
        if (DeleteGenreID != 0)
        {
            AssignedGenres.Remove(AssignedGenres.Find(g => g.Genreid.Equals(DeleteGenreID)));
        }
    }

}

