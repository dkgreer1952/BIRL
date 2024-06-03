using BIRL_Lib;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;

namespace BIRL.Pages.Books;

public class Booklist
{
    public Booklist() { }

    public Booklist(List inList, int? inRank, bool bAdded = false, bool focusme = false)
    {
        Listid = inList.Listid;
        ListName = inList.Listname;
        Description = inList.Description;
        Rank = inRank;
        Ownerid = inList.Ownerid;
        Added = bAdded;
        FocusMe = focusme;
    }
    public int Listid { get; set; }
    public string ListName { get; set; }
    public string Description { get; set; }
    public int? Rank { get; set; }
    public string Ownerid { get; set; }
    public bool Added { get; set; }
    public bool FocusMe { get; set; }
}

public class Authors
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string OwnerId { get; set; }
}


[BindProperties]
public partial class BaseBooksPageModel : BasePageModel
{
    public BaseBooksPageModel(BIRLContext context,
        IConfiguration configuration,
        IAuthorizationService authorizationService,
        IOptionsValues options)
        : base(context, configuration, authorizationService, options)
    {
    }

    // The DateValidator implementation below is adequate for server-side validation at post
    // If client-side validation is desired, see
    // https://docs.microsoft.com/en-us/aspnet/core/mvc/models/validation?view=aspnetcore-6.0#custom-client-side-validation
    //specifically the IClientModelValidator for client-side validation paragraph
    public class DateValidator : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (!string.IsNullOrEmpty(value?.ToString()))
            {
                if (DateTime.TryParse(value.ToString(), out DateTime theDate))
                {
                    if (theDate > DateTime.Now)
                    {
                        return new ValidationResult("No future date");
                    }
                }
                else
                {
                    return new ValidationResult("Invalid date");
                }
            }

            return ValidationResult.Success;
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

    //[BindProperty]
    public bool chkBookCover { get; set; }
    public int SelectedAuthorId { get; set; }
    public int SelectedListId { get; set; }
    public int SelectedGenreId { get; set; }

    [BindNever]
    public List<Authors> AssignedAuthors { get; set; }

    [BindNever]
    public List<Booklist> AssignedLists { get; set; }
    public List<Genre> AssignedGenres { get; set; }
    public List<string> NewAuthors { get; set; }

    [DateValidator]
    [Display(Name = "Acquired")]
    public string AcquiredStr { get; set; }

    [DateValidator]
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

    [BindProperty(SupportsGet = true)]
    public string jsonAssignedAuthors { get; set; }

    [BindProperty(SupportsGet = true)]
    public string jsonAssignedLists { get; set; }

    #endregion

    #region Methods
    private class UnassignedAuthorsList { }
    private class UnassignedListsList { }
    private class UnassignedGenresList { }
    private class AssignedAuthorsList { }
    private class AssignedListsList { }
    private class AssignedGenresList { }

    private async Task<AssignedAuthorsList> GetAssignedAuthorsAsync()
    {

        var qryAssignedAuthors = from l in _context.Booksauthorslinks
                                   .Include(l => l.Author).AsNoTracking()
                                 where l.Bookid.Equals(Book.Bookid) && l.Ownerid.Equals(Book.Ownerid)
                                 orderby l.Author.Authorname
                                 select new Authors { Id = l.Authorid, Name = l.Author.Authorname, OwnerId = l.Ownerid };

        AssignedAuthors = await qryAssignedAuthors.ToListAsync();

        jsonAssignedAuthors = Uri.EscapeDataString(JsonSerializer.Serialize(AssignedAuthors));

        return new AssignedAuthorsList();

    }
    private async Task<UnassignedListsList> LoadUnassignedListsAsync()
    {
        //Refresh booklists droplist

        IQueryable<List> qryUnassignedLists = from l in _context.Lists.AsNoTracking()
                                              where l.Ownerid.Equals(Book.Ownerid)
                                              orderby l.Listname
                                              select l;


        if (AssignedLists is not null)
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

        if (AssignedGenres is not null)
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
        if (!string.IsNullOrEmpty(jsonAssignedAuthors))
        {
            AssignedAuthors = JsonSerializer.Deserialize<List<Authors>>(Uri.UnescapeDataString(jsonAssignedAuthors));
        }
        else
        {
            AssignedAuthors = [];
        }

        if(!string.IsNullOrEmpty(jsonAssignedLists))
        {
            AssignedLists = JsonSerializer.Deserialize<List<Booklist>>(Uri.UnescapeDataString(jsonAssignedLists));
        }

        await LoadUnassignedGenresAsync();
    }
    private async Task<AssignedListsList> GetAssignedListsAsync()
    {
        var qryAssignedLists = from l in _context.Bookslistslinks
                               .Include(l => l.List).AsNoTracking()
                               where l.Bookid.Equals(Book.Bookid) && l.Ownerid.Equals(Book.Ownerid)
                               orderby l.List.Listname
                               select new Booklist(l.List, l.Rank, false, false);

        AssignedLists = await qryAssignedLists.ToListAsync();

        jsonAssignedLists = Uri.EscapeDataString(JsonSerializer.Serialize(AssignedLists));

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
        await GetAssignedAuthorsAsync();
        await GetAssignedListsAsync();
        await GetAssignedGenresAsync();
    }
    private async Task RefreshAssignmentsAsync()
    {

        for (int i = 0; i < AssignedGenres.Count; i++)
        {
            if (await _context.Genres.FindAsync(AssignedGenres[i].Genreid, AssignedGenres[i].Ownerid) is Genre refGenre)
            {
                AssignedGenres[i].Genrename = refGenre.Genrename;
            }
            else
            {
                AssignedGenres.RemoveAt(i);
            }
        }

    }

    #endregion

    //Handlers for UI element interactions
    #region Handlers

    public PartialViewResult OnGetAssignedAuthorsPartial()
    {
        if (!string.IsNullOrEmpty(jsonAssignedAuthors))
        {
            AssignedAuthors = JsonSerializer.Deserialize<List<Authors>>(jsonAssignedAuthors);
        }

        return Partial("_AssignedAuthorsPartial", this);
    }

    public PartialViewResult OnGetAuthorsPartial(string authorPattern)
    {
        List<int> assignedAuthorIds = [];

        if (!string.IsNullOrEmpty(jsonAssignedAuthors))
        {
            AssignedAuthors = JsonSerializer.Deserialize<List<Authors>>(jsonAssignedAuthors);
            assignedAuthorIds = AssignedAuthors.Select(a => a.Id).ToList();
        }

        // Refresh authors dropist
        var qryUnassignedAuthors = from a in _context.Authors.AsNoTracking()
                                   where a.Ownerid.Equals(Book.Ownerid)
                                   orderby a.Authorname
                                   select new Authors { Id = a.Authorid, Name = a.Authorname, OwnerId = a.Ownerid };

        if (!string.IsNullOrEmpty(authorPattern))
        {
            qryUnassignedAuthors = qryUnassignedAuthors.Where(a => a.Name.Contains(authorPattern));
        }

        if (assignedAuthorIds.Count > 0)
        {
            qryUnassignedAuthors = qryUnassignedAuthors.Where(a => !assignedAuthorIds.Contains(a.Id));
        }


        UnassignedAuthors = new SelectList(qryUnassignedAuthors.ToList(), nameof(Authors.Id), nameof(Authors.Name));

        return Partial("_AuthorsPartial", this);
    }

    public PartialViewResult OnGetListsPartial()
    {
        //Refresh booklists droplist
        List<int> assignedListIds = [];

        if (!string.IsNullOrEmpty(jsonAssignedLists))
        {
            AssignedLists = JsonSerializer.Deserialize<List<Booklist>>(jsonAssignedLists);
            assignedListIds = AssignedLists.Select(l => l.Listid).ToList();
        }

        IQueryable<List> qryUnassignedLists = from l in _context.Lists.AsNoTracking()
                                              where l.Ownerid.Equals(Book.Ownerid)
                                              orderby l.Listname
                                              select l;


        if (assignedListIds.Count > 0)
        {
            qryUnassignedLists = qryUnassignedLists.Where(l => !assignedListIds.Contains(l.Listid));
        }

        UnassignedLists = new SelectList(qryUnassignedLists.ToList(), nameof(List.Listid), nameof(List.Listname));


        return Partial("_ListsPartial", this);
    }

    public PartialViewResult OnGetAssignedListsPartial()
    {
        if (!string.IsNullOrEmpty(jsonAssignedLists))
        {
            AssignedLists = JsonSerializer.Deserialize<List<Booklist>>(jsonAssignedLists);
        }

        return Partial("_AssignedListsPartial", this);
    }

    public IActionResult OnGetAssignAuthor(int id)
    {
        if (!string.IsNullOrEmpty(jsonAssignedAuthors))
        {
            AssignedAuthors = JsonSerializer.Deserialize<List<Authors>>(jsonAssignedAuthors);
        }
        else
        {
            AssignedAuthors = [];
        }

        if (_context.Authors.Find(id, Book.Ownerid) is Author theAuthor)
        {
            AssignedAuthors.Add(new() { Id = theAuthor.Authorid, Name = theAuthor.Authorname, OwnerId = theAuthor.Ownerid });

            AssignedAuthors.Sort((a, b) => a.Name.CompareTo(b.Name));

            jsonAssignedAuthors = Uri.EscapeDataString(JsonSerializer.Serialize(AssignedAuthors));
        }
        else
        {
            ReportError($"Author with id: {SelectedAuthorId} not found");
        }

        return new JsonResult(jsonAssignedAuthors);

    }
    public IActionResult OnGetUnassignAuthor(int id)
    {
        if (!string.IsNullOrEmpty(jsonAssignedAuthors))
        {
            AssignedAuthors = JsonSerializer.Deserialize<List<Authors>>(jsonAssignedAuthors);
        }
        else
        {
            AssignedAuthors = [];
        }

        AssignedAuthors.Remove(AssignedAuthors.Find(a => a.Id.Equals(id)));

        jsonAssignedAuthors = Uri.EscapeDataString(JsonSerializer.Serialize(AssignedAuthors));

        return new JsonResult(jsonAssignedAuthors);

    }
    public IActionResult OnGetRefreshAssignedAuthors()
    {
        AssignedAuthors = JsonSerializer.Deserialize<List<Authors>>(Uri.UnescapeDataString(jsonAssignedAuthors));

        for (int i = 0; i < AssignedAuthors.Count; i++)
        {
            if (_context.Authors.Find(AssignedAuthors[i].Id, AssignedAuthors[i].OwnerId) is Author refAuthor)
            {
                AssignedAuthors[i].Name = refAuthor.Authorname;
            }
            else
            {
                AssignedAuthors.RemoveAt(i);
            }
        }

        jsonAssignedAuthors = Uri.EscapeDataString(JsonSerializer.Serialize(AssignedAuthors));

        return new JsonResult(jsonAssignedAuthors);

    }
    public IActionResult OnGetAssignList(int id)
    {
        if (!string.IsNullOrEmpty(jsonAssignedLists))
        {
            AssignedLists = JsonSerializer.Deserialize<List<Booklist>>(jsonAssignedLists);
        }
        else
        {
            AssignedLists = [];
        }

        if (_context.Lists.Find(id, Book.Ownerid) is List theList)
        {
            AssignedLists.Add(new(theList, null, true, true));

            AssignedLists.Sort((a, b) => a.ListName.CompareTo(b.ListName));

            jsonAssignedLists = Uri.EscapeDataString(JsonSerializer.Serialize(AssignedLists));
        }
        else
        {
            ReportError($"List with id: {SelectedListId} was not found");
        }

        return new JsonResult(jsonAssignedLists);

    }

    public IActionResult OnGetUnassignList(int id)
    {
        if (!string.IsNullOrEmpty(jsonAssignedLists))
        {
            AssignedLists = JsonSerializer.Deserialize<List<Booklist>>(jsonAssignedLists);
        }
        else
        {
            AssignedLists = [];
        }

        AssignedLists.Remove(AssignedLists.Find(l => l.Listid.Equals(id)));

        jsonAssignedLists = Uri.EscapeDataString(JsonSerializer.Serialize(AssignedLists));

        return new JsonResult(jsonAssignedLists);
    }

    public IActionResult OnGetRankChanged(int id, int rank)
    {
        if (!string.IsNullOrEmpty(jsonAssignedLists))
        {
            AssignedLists = JsonSerializer.Deserialize<List<Booklist>>(jsonAssignedLists);
        }
        else
        {
            AssignedLists = [];
        }

        if(AssignedLists.Find(l => l.Listid == id) is Booklist theList)
        {
            theList.Rank = rank == 0 ? null : rank;
            theList.FocusMe = false;
            jsonAssignedLists = Uri.EscapeDataString(JsonSerializer.Serialize(AssignedLists));
        }

        return new JsonResult(jsonAssignedLists);
    }

    public IActionResult OnGetRefreshAssignedLists()
    {
        AssignedLists = JsonSerializer.Deserialize<List<Booklist>>(Uri.UnescapeDataString(jsonAssignedLists));

        for (int i = 0; i < AssignedLists.Count; i++)
        {
            if (_context.Lists.Find(AssignedLists[i].Listid, AssignedLists[i].Ownerid) is List refList)
            {
                AssignedLists[i].ListName = refList.Listname;
                AssignedLists[i].Description = refList.Description;
            }
            else
            {
                AssignedLists.RemoveAt(i);
            }
        }

        jsonAssignedLists = Uri.EscapeDataString(JsonSerializer.Serialize(AssignedLists));

        return new JsonResult(jsonAssignedLists);
    }
    public async Task<IActionResult> OnPostAssignGenreAsync()
    {
        if (SelectedGenreId != 0)
        {
            if (await _context.Genres.FindAsync(SelectedGenreId, Book.Ownerid) is Genre theGenre)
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

        if (!string.IsNullOrEmpty(jsonAssignedAuthors))
        {
            AssignedAuthors = JsonSerializer.Deserialize<List<Authors>>(Uri.UnescapeDataString(jsonAssignedAuthors));
        }
        else
        {
            AssignedAuthors = [];
        }

        var qryNewAuthor = from a in _context.Authors.AsNoTracking()
                           where a.Authorname.Equals(author) && a.Ownerid.Equals(Book.Ownerid)
                           select a;

        if (await qryNewAuthor.FirstOrDefaultAsync() is Author theAuthor)
        {
            AssignedAuthors.Add(new() { Id = theAuthor.Authorid, Name = theAuthor.Authorname, OwnerId = theAuthor.Ownerid });

            jsonAssignedAuthors = Uri.EscapeDataString(JsonSerializer.Serialize(AssignedAuthors));

            NewAuthors.Remove(author);

            SetDirty();

            AssignedAuthors.Sort((a, b) => a.Name.CompareTo(b.Name));
        }

        await LoadDropListsAsync();

        return Page();
    }
    public async Task<IActionResult> OnPostSearchISBNAsync([FromServices] IBookService bookService)
    {
        if (!string.IsNullOrWhiteSpace(Book.Isbn))
        {
            Volumes = bookService.SearchISBN(Book.Isbn, out string ISBNError);

            if (!string.IsNullOrEmpty(ISBNError))
            {
                ModelState.AddModelError("Book.Isbn", ISBNError);
            }
            else if (Volumes is not null)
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

        if (Volumes is not null && SelectedVolume is not null && SelectedVolume < Volumes.Length)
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

            if (volume.Authors is not null)
            {
                foreach (string author in volume.Authors)
                {
                    //Try to locate this author in lstUnassignedAuthors, and assign it

                    string authorLast = string.Empty;
                    string authorMI = string.Empty;
                    string authorFirst = string.Empty;

                    //Put the author name in the form "last, first [MI]"
                    string[] splitted = author.Split(' ', StringSplitOptions.TrimEntries);
                    if (splitted is not null)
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

                        if (!AssignedAuthors.Any(a => a.Name.Equals(authorSearch, StringComparison.OrdinalIgnoreCase) && a.OwnerId.Equals(Book.Ownerid)))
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

                            if (ExistingAuthor is not null) //Found a matching author in the database.
                            {
                                //Verify that the author just found is not already in AssignedAuthors
                                //before we add them.

                                if (!AssignedAuthors.Any(a => a.Id.Equals(ExistingAuthor.Authorid)
                                                                            && a.OwnerId.Equals(ExistingAuthor.Ownerid)))
                                {
                                    AssignedAuthors.Add(new()
                                    {
                                        Id = ExistingAuthor.Authorid,
                                        Name = ExistingAuthor.Authorname,
                                        OwnerId = ExistingAuthor.Ownerid
                                    }
                                    );

                                    jsonAssignedAuthors = Uri.EscapeDataString(JsonSerializer.Serialize(AssignedAuthors)); jsonAssignedAuthors = Uri.EscapeDataString(JsonSerializer.Serialize(AssignedAuthors));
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

            if (volume.Genres is not null)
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

                        if (ExistingGenre is not null) //Found it.  Assign it
                        {
                            AssignedGenres.Add(ExistingGenre);
                        }
                        //If not found, do nothing
                    }
                }
            }

            //Display a toast message.

            string isEBook = volume.IsEBook?.ToString();

            string Authors = volume.Authors is not null ? string.Join(", ", volume.Authors) : string.Empty;
            string Genres = volume.Genres is not null ? string.Join(", ", volume.Genres) : string.Empty;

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

