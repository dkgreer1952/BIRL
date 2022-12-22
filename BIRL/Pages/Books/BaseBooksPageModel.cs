using Microsoft.AspNetCore.Mvc.Rendering;
using BIRL_Lib;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.Text.RegularExpressions;

namespace BIRL.Pages.Books;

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

[BindProperties]
public partial class BaseBooksPageModel : BasePageModel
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
    public string msgInfo { get; set; }

    [BindProperty(SupportsGet = true)]
    public Book Book { get; set; }
    public bool chkHardcover { get; set; }
    public bool chkPaperback { get; set; }
    public bool chkKindle { get; set; }
    public bool chkNook { get; set; }
    public int SelectedAuthorId { get; set; }
    public int SelectedListId { get; set; }
    public int SelectedGenreId { get; set; }
    public List<Genre> AssignedGenres { get; set; }
    public List<Author> AssignedAuthors { get; set; }
    public List<Booklist> AssignedLists { get; set; }
    public List<string> NewAuthors { get; set; }
    public string Mode { get; set; }

    [DateValidator(ErrorMessage = "Invalid date")]
    [Display(Name = "Acquired")]
    public string AcquiredStr { get; set; }

    [DateValidator(ErrorMessage = "Invalid date")]
    [Display(Name = "Read")]
    public string ReadStr { get; set; }

    public BookInfo[] Volumes { get; set; }
    public int? SelectedVolume { get; set; } = null;

    [BindNever]
    public SelectList UnassignedAuthors { get; set; }

    [BindNever]
    public SelectList UnassignedLists { get; set; }

    [BindNever]
    public SelectList UnassignedGenres { get; set; }

    #endregion

    #region Methods

    [GeneratedRegex("[“”]")]
    private static partial Regex MyRegex();

    [GeneratedRegex("[`‘’]")]
    private static partial Regex MyRegex1();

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
                                                  orderby a.Authorname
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
    protected async Task GetAssignmentsAsync()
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
    private async Task<AssignedAuthorsList> RefreshAssignedAuthorsAsync()
    {
        Author refAuthor;

        for (int i = 0; i < AssignedAuthors.Count; i++)
        {
            refAuthor = await _context.Authors.FindAsync(AssignedAuthors[i].Authorid, AssignedAuthors[i].Ownerid);
            if (refAuthor != null)
            {
                AssignedAuthors[i].Authorname = refAuthor.Authorname;
            }
            else
            {
                AssignedAuthors.RemoveAt(i);
            }
        }

        return new AssignedAuthorsList();
    }
    private async Task<AssignedListsList> RefreshAssignedListsAsync()
    {
        List refList;

        for (int i = 0; i < AssignedLists.Count; i++)
        {
            refList = await _context.Lists.FindAsync(AssignedLists[i].Listid, AssignedLists[i].Ownerid);
            if (refList != null)
            {
                AssignedLists[i].ListName = refList.Listname;
                AssignedLists[i].Description = refList.Description;
            }
            else
            {
                AssignedLists.RemoveAt(i);
            }
        }

        return new AssignedListsList();
    }
    private async Task<AssignedGenresList> RefreshAssignedGenresAsync()
    {
        Genre refGenre;

        for (int i = 0; i < AssignedGenres.Count; i++)
        {
            refGenre = await _context.Genres.FindAsync(AssignedGenres[i].Genreid, AssignedGenres[i].Ownerid);
            if (refGenre != null)
            {
                AssignedGenres[i].Genrename = refGenre.Genrename;
            }
            else
            {
                AssignedGenres.RemoveAt(i);
            }
        }

        return new AssignedGenresList();
    }
    private async Task RefreshAssignmentsAsync()
    {
        //On Oracle, process these in parallel...

        Task<AssignedAuthorsList> AssignedAuthorsTask = RefreshAssignedAuthorsAsync();
        Task<AssignedListsList> AssignedListsTask = RefreshAssignedListsAsync();
        Task<AssignedGenresList> AssignedGenresTask = RefreshAssignedGenresAsync();

        await Task.WhenAll(AssignedAuthorsTask, AssignedListsTask, AssignedGenresTask);
    }
    protected string ProcessTitle(in string title)
    {
        return MyRegex().Replace(MyRegex1().Replace(StringOps.CompactWhitespace(title), "'"), "\"");
    }

    #endregion

    //Handlers for UI element interactions
    #region Handlers
    public async Task<IActionResult> OnPostAssignAuthorAsync()
    {
        if (SelectedAuthorId != 0)
        {
            var theAuthor = await _context.Authors.FindAsync(SelectedAuthorId, Book.Ownerid);

            if (theAuthor != null)
            {
                AssignedAuthors.Add(theAuthor);

                AssignedAuthors.Sort((a, b) => a.Authorname.CompareTo(b.Authorname));

                SetDirty();
            }
            else
            {
                ReportError($"Author with id: {SelectedAuthorId} not found");
            }
        }

        await LoadDropListsAsync();

        return Page();

    }
    public async Task<IActionResult> OnPostUnassignAuthorAsync(int id)
    {
        AssignedAuthors.Remove(AssignedAuthors.Find(a => a.Authorid.Equals(id)));

        SetDirty();

        await LoadDropListsAsync();

        return Page();
    }
    public async Task<IActionResult> OnPostAssignListAsync()
    {
        if (SelectedListId != 0)
        {
            var theList = await _context.Lists.FindAsync(SelectedListId, Book.Ownerid);

            if (theList != null)
            {
                AssignedLists.Add(new(theList, null, true));

                SetDirty();

                AssignedLists.Sort((a, b) => a.ListName.CompareTo(b.ListName));
            }
            else
            {
                ReportError($"List with id: {SelectedListId} was not found");
            }
        }

        await LoadDropListsAsync();

        return Page();
    }
    public async Task<IActionResult> OnPostUnassignListAsync(int id)
    {
        AssignedLists.Remove(AssignedLists.Find(a => a.Listid.Equals(id)));

        SetDirty();

        await LoadDropListsAsync();

        return Page();

    }
    public async Task<IActionResult> OnPostAssignGenreAsync()
    {
        if (SelectedGenreId != 0)
        {
            var theGenre = await _context.Genres.FindAsync(SelectedGenreId, Book.Ownerid);

            if (theGenre != null)
            {
                AssignedGenres.Add(theGenre);

                SetDirty();

                AssignedGenres.Sort((a, b) => a.Genrename.CompareTo(b.Genrename));
            }
            else
            {
                ReportError($"Genre with id {SelectedGenreId} not found");
            }
        }

        await LoadDropListsAsync();

        return Page();
    }
    public async Task<IActionResult> OnPostUnassignGenreAsync(int id)
    {
        AssignedGenres.Remove(AssignedGenres.Find(g => g.Genreid.Equals(id)));

        SetDirty();

        await LoadDropListsAsync();

        return Page();
    }
    public async Task<IActionResult> OnPostNewAuthorAsync(string author)
    {
        _context.Authors.Add(new Author
        {
            Authorname = author,
            Ownerid = Book.Ownerid
        });

        _context.SaveChanges();

        var qryNewAuthor = from a in _context.Authors.AsNoTracking()
                           where a.Authorname.Equals(author) && a.Ownerid.Equals(Book.Ownerid)
                           select a;

        var theAuthor = await qryNewAuthor.FirstOrDefaultAsync();

        if (theAuthor != null)
        {
            AssignedAuthors.Add(theAuthor);

            NewAuthors.Remove(author);

            SetDirty();

            AssignedAuthors.Sort((a, b) => a.Authorname.CompareTo(b.Authorname));
        }

        await LoadDropListsAsync();

        return Page();
    }
    public async Task<IActionResult> OnPostSearchISBNAsync()
    {
        if (!string.IsNullOrWhiteSpace(Book.Isbn))
        {
            Volumes = BookService.SearchISBN(_settings.Google.ApplicationName, _settings.Google.APIKey, ISBN.StripISBN(Book.Isbn), out string ISBNError);

            if (!string.IsNullOrEmpty(ISBNError))
            {
                ModelState.AddModelError("Book.Isbn", ISBNError);
            }
            else if (Volumes != null)
            {
                if (Volumes.Length == 1)
                {
                    SelectedVolume = 0;
                    await OnPostAssignVolumeAsync();
                }
            }
        }

        return Page();

    }
    public async Task<IActionResult> OnPostAssignVolumeAsync()
    {
        await LoadDropListsAsync();

        BookInfo volume = null;

        if (Volumes != null && SelectedVolume != null && SelectedVolume < Volumes.Length)
        {

            volume = Volumes[(int)SelectedVolume];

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

            if (volume.Authors != null)
            {
                foreach (string author in volume.Authors)
                {
                    //Try to locate this author in lstUnassignedAuthors, and assign it

                    string authorLast = string.Empty;
                    string authorMI = string.Empty;
                    string authorFirst = string.Empty;

                    //Put the author name in the form "last, first [MI]"
                    string[] splitted = author.Split(' ', StringSplitOptions.TrimEntries);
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

                            var qryExistingAuthor = from x in _context.Authors.AsNoTracking()
                                                    where x.Ownerid.Equals(Book.Ownerid)
                                                    select x;

                            var ExistingAuthor = await qryExistingAuthor.Where(x => x.Authorname.Equals(authorSearch)).FirstOrDefaultAsync();

                            if (ExistingAuthor == null)
                            {
                                //The search failed.  
                                //If there's a MI, we may not have it in the database.  Try omitting it, and search again.

                                authorName = $"{authorLast}, {authorFirst}".Trim();

                                ExistingAuthor = await qryExistingAuthor.Where(x => x.Authorname.Equals(authorName)).FirstOrDefaultAsync();

                                if (ExistingAuthor == null)
                                {
                                    //Still no match.  As a last attempt, consider that the last name may
                                    //be in two parts.

                                    authorName = $"{authorMI} {authorLast}, {authorFirst}".Trim();
                                    ExistingAuthor = await qryExistingAuthor.Where(x => x.Authorname.Equals(authorName)).FirstOrDefaultAsync();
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
                                NewAuthors.Add(authorName);
                            }
                        }
                    }
                }
            }

            if (volume.Genres != null)
            {
                foreach (string genre in volume.Genres)
                {
                    //If this genre is not already assigned, see if we have it in the database
                    if (!AssignedGenres.Any(g => g.Genrename.Equals(genre, StringComparison.OrdinalIgnoreCase)))
                    {
                        var qryGenre = from x in _context.Genres
                                       where x.Genrename.Equals(genre) && x.Ownerid.Equals(Book.Ownerid)
                                       select x;

                        var ExistingGenre = await qryGenre.FirstOrDefaultAsync();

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

            string Authors = volume.Authors != null ? string.Join(", ", volume.Authors) : string.Empty;
            string Genres = volume.Genres != null ? string.Join(", ", volume.Genres) : string.Empty;

            msgInfo = $"Title: {volume.Title}\r\nAuthor(s): {Authors}\r\nGenre(s): {Genres}\r\nEBook: {isEBook}";

            Volumes = null;

            SetDirty();
        }
        else
        {
            ModelState.AddModelError("Book.Isbn", "No record selected");
        }

        //These two lines are required to get the html textarea fields to update properly.
        //Comments is also a textarea, but is never updated by server-side code.

        ModelState["Book.Title"].AttemptedValue = Book.Title;
        ModelState["Book.Description"].AttemptedValue = Book.Description;

        return Page();
    }
    public async Task<IActionResult> OnPostRefresh()
    {
        await RefreshAssignmentsAsync();
        await LoadDropListsAsync();
        return Page();
    }
    #endregion
}

