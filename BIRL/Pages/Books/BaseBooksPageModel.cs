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


public partial class BaseBooksPageModel : BasePageModel
{
    public BaseBooksPageModel(BIRLContext context,
        IConfiguration configuration,
        IAuthorizationService authorizationService,
        IOptionsValues options)
        : base(context, configuration, authorizationService)
    {
        _options = options;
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

    protected IOptionsValues _options;

    [BindProperty]
    public string msgInfo { get; set; }

    [BindProperty(SupportsGet = true)]
    public Book Book { get; set; }

    [BindProperty]
    public bool chkHardcover { get; set; }
    [BindProperty]
    public bool chkPaperback { get; set; }
    [BindProperty]
    public bool chkKindle { get; set; }
    [BindProperty]
    public bool chkNook { get; set; }
    [BindProperty]
    public bool chkBookCover { get; set; }

    public int SelectedAuthorId { get; set; }
    public int SelectedListId { get; set; }
    public int SelectedGenreId { get; set; }

    public List<Authors> AssignedAuthors { get; set; }
    public List<Booklist> AssignedLists { get; set; }
    public List<Genre> AssignedGenres { get; set; }

    [BindProperty]
    public List<string> NewAuthors { get; set; }

    [BindProperty]
    [DateValidator]
    [Display(Name = "Acquired")]
    public string AcquiredStr { get; set; }

    [BindProperty]
    [DateValidator]
    [Display(Name = "Read")]
    public string ReadStr { get; set; }

    [BindProperty]
    public BookInfo[] Volumes { get; set; }

    [BindProperty]
    public int? SelectedVolume { get; set; } = null;

    public SelectList UnassignedAuthors { get; set; }
    public SelectList UnassignedLists { get; set; }
    public SelectList UnassignedGenres { get; set; }

    [BindProperty]
    public string jsonAssignedAuthors { get; set; }

    [BindProperty]
    public string jsonAssignedLists { get; set; }

    [BindProperty]
    public string jsonAssignedGenres { get; set; }

    #endregion

    #region Methods

    protected void RebuildAssignments()
    {
        AssignedAuthors = string.IsNullOrEmpty(jsonAssignedAuthors) ? [] : JsonSerializer.Deserialize<List<Authors>>(jsonAssignedAuthors);

        AssignedLists = string.IsNullOrEmpty(jsonAssignedLists) ? [] : JsonSerializer.Deserialize<List<Booklist>>(jsonAssignedLists);

        AssignedGenres = string.IsNullOrEmpty(jsonAssignedGenres) ? [] : JsonSerializer.Deserialize<List<Genre>>(jsonAssignedGenres);

    }

    #endregion

    //Handlers for UI element interactions
    #region Handlers

    #region Authors

    public class JsonAssignedAuthors
    {
        public string jsonAssignedAuthors { get; set; }
        public string authorPattern { get; set; }
        public int id { get; set; }
    }
    public PartialViewResult OnPostAssignedAuthorsPartial([FromBody] JsonAssignedAuthors theData)
    {
        if (!string.IsNullOrEmpty(theData.jsonAssignedAuthors))
        {
            AssignedAuthors = JsonSerializer.Deserialize<List<Authors>>(theData.jsonAssignedAuthors);
        }

        return Partial("_AssignedAuthorsPartial", this);
    }
    public PartialViewResult OnPostAuthorsPartial([FromBody] JsonAssignedAuthors theData)
    {
        List<int> assignedAuthorIds = [];

        if (!string.IsNullOrEmpty(theData.jsonAssignedAuthors))
        {
            AssignedAuthors = JsonSerializer.Deserialize<List<Authors>>(theData.jsonAssignedAuthors);
            assignedAuthorIds = AssignedAuthors.Select(a => a.Id).ToList();
        }

        // Refresh authors dropist
        var qryUnassignedAuthors = from a in _context.Authors.AsNoTracking()
                                   where a.Ownerid.Equals(DataOwner)
                                   orderby a.Authorname
                                   select new Authors { Id = a.Authorid, Name = a.Authorname, OwnerId = a.Ownerid };

        if (!string.IsNullOrEmpty(theData.authorPattern))
        {
            qryUnassignedAuthors = qryUnassignedAuthors.Where(a => a.Name.Contains(theData.authorPattern));
        }

        if (assignedAuthorIds.Count > 0)
        {
            qryUnassignedAuthors = qryUnassignedAuthors.Where(a => !assignedAuthorIds.Contains(a.Id));
        }


        UnassignedAuthors = new SelectList(qryUnassignedAuthors.ToList(), nameof(Authors.Id), nameof(Authors.Name));

        return Partial("_AuthorsPartial", this);
    }

    public IActionResult OnPostAssignAuthor([FromBody] JsonAssignedAuthors theData)
    {
        AssignedAuthors = string.IsNullOrEmpty(theData.jsonAssignedAuthors) ? [] : JsonSerializer.Deserialize<List<Authors>>(theData.jsonAssignedAuthors);

        if (_context.Authors.Find(theData.id, DataOwner) is Author theAuthor)
        {
            AssignedAuthors.Add(new() { Id = theAuthor.Authorid, Name = theAuthor.Authorname, OwnerId = theAuthor.Ownerid });

            AssignedAuthors.Sort((a, b) => a.Name.CompareTo(b.Name));

            jsonAssignedAuthors = JsonSerializer.Serialize(AssignedAuthors);
        }
        else
        {
            ReportError($"Author with id: {SelectedAuthorId} not found");
        }

        return new JsonResult(jsonAssignedAuthors);

    }
    public IActionResult OnPostUnassignAuthor([FromBody] JsonAssignedAuthors theData)
    {
        AssignedAuthors = string.IsNullOrEmpty(theData.jsonAssignedAuthors) ? [] : JsonSerializer.Deserialize<List<Authors>>(theData.jsonAssignedAuthors);

        AssignedAuthors.Remove(AssignedAuthors.Find(a => a.Id.Equals(theData.id)));

        jsonAssignedAuthors = JsonSerializer.Serialize(AssignedAuthors);

        return new JsonResult(jsonAssignedAuthors);

    }
    public IActionResult OnPostRefreshAssignedAuthors([FromBody] JsonAssignedAuthors theData)
    {
        AssignedAuthors = string.IsNullOrEmpty(theData.jsonAssignedAuthors) ? [] : JsonSerializer.Deserialize<List<Authors>>(theData.jsonAssignedAuthors);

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

        jsonAssignedAuthors = JsonSerializer.Serialize(AssignedAuthors);

        return new JsonResult(jsonAssignedAuthors);

    }

    public IActionResult OnPostAuthorLastName([FromBody] JsonAssignedAuthors theData)
    {
        string lastName = string.Empty;
        AssignedAuthors = string.IsNullOrEmpty(theData.jsonAssignedAuthors) ? [] : JsonSerializer.Deserialize<List<Authors>>(theData.jsonAssignedAuthors);

        if (AssignedAuthors is not null && AssignedAuthors.Count > 0)
        {
            int comma = AssignedAuthors[0].Name.IndexOf(',');
            lastName = comma != -1 ? AssignedAuthors[0].Name.Substring(0, comma) : AssignedAuthors[0].Name;
        }

        return new JsonResult(lastName);
    }
    #endregion

    #region Lists

    public class JsonAssignedLists
    {
        public string jsonAssignedLists { get; set; }
        public int id { get; set; }
        public int rank { get; set; }
    }
    public PartialViewResult OnPostListsPartial([FromBody] JsonAssignedLists theData)
    {
        //Refresh booklists droplist
        List<int> assignedListIds = [];

        if (!string.IsNullOrEmpty(theData.jsonAssignedLists))
        {
            AssignedLists = JsonSerializer.Deserialize<List<Booklist>>(theData.jsonAssignedLists);
            assignedListIds = AssignedLists.Select(l => l.Listid).ToList();
        }

        IQueryable<List> qryUnassignedLists = from l in _context.Lists.AsNoTracking()
                                              where l.Ownerid.Equals(DataOwner)
                                              orderby l.Listname
                                              select l;


        if (assignedListIds.Count > 0)
        {
            qryUnassignedLists = qryUnassignedLists.Where(l => !assignedListIds.Contains(l.Listid));
        }

        UnassignedLists = new SelectList(qryUnassignedLists.ToList(), nameof(List.Listid), nameof(List.Listname));


        return Partial("_ListsPartial", this);
    }
    public PartialViewResult OnPostAssignedListsPartial([FromBody] JsonAssignedLists theData)
    {
        if (!string.IsNullOrEmpty(theData.jsonAssignedLists))
        {
            AssignedLists = JsonSerializer.Deserialize<List<Booklist>>(theData.jsonAssignedLists);
        }

        return Partial("_AssignedListsPartial", this);
    }
    public IActionResult OnPostAssignList([FromBody] JsonAssignedLists theData)
    {
        if (!string.IsNullOrEmpty(theData.jsonAssignedLists))
        {
            AssignedLists = JsonSerializer.Deserialize<List<Booklist>>(theData.jsonAssignedLists);
        }
        else
        {
            AssignedLists = [];
        }

        if (_context.Lists.Find(theData.id, DataOwner) is List theList)
        {
            AssignedLists.Add(new(theList, null, true, true));

            AssignedLists.Sort((a, b) => a.ListName.CompareTo(b.ListName));

            jsonAssignedLists = JsonSerializer.Serialize(AssignedLists);
        }
        else
        {
            ReportError($"List with id: {SelectedListId} was not found");
        }

        return new JsonResult(jsonAssignedLists);

    }
    public IActionResult OnPostUnassignList([FromBody] JsonAssignedLists theData)
    {
        if (!string.IsNullOrEmpty(theData.jsonAssignedLists))
        {
            AssignedLists = JsonSerializer.Deserialize<List<Booklist>>(theData.jsonAssignedLists);
        }
        else
        {
            AssignedLists = [];
        }

        AssignedLists.Remove(AssignedLists.Find(l => l.Listid.Equals(theData.id)));

        jsonAssignedLists = JsonSerializer.Serialize(AssignedLists);

        return new JsonResult(jsonAssignedLists);
    }
    public IActionResult OnPostRankChanged([FromBody] JsonAssignedLists theData)
    {
        if (!string.IsNullOrEmpty(theData.jsonAssignedLists))
        {
            AssignedLists = JsonSerializer.Deserialize<List<Booklist>>(theData.jsonAssignedLists);
        }
        else
        {
            AssignedLists = [];
        }

        if (AssignedLists.Find(l => l.Listid == theData.id) is Booklist theList)
        {
            theList.Rank = theData.rank == 0 ? null : theData.rank;
            theList.FocusMe = false;
            jsonAssignedLists = JsonSerializer.Serialize(AssignedLists);
        }

        return new JsonResult(jsonAssignedLists);
    }
    public IActionResult OnPostRefreshAssignedLists([FromBody] JsonAssignedLists theData)
    {
        AssignedLists = string.IsNullOrEmpty(theData.jsonAssignedLists) ? [] : JsonSerializer.Deserialize<List<Booklist>>(theData.jsonAssignedLists);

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

        jsonAssignedLists = JsonSerializer.Serialize(AssignedLists);

        return new JsonResult(jsonAssignedLists);
    }
    #endregion

    #region Genres

    public class JsonAssignedGenres
    {
        public string jsonAssignedGenres { get; set; }
        public int id { get; set; }
    }
    public PartialViewResult OnPostAssignedGenresPartial([FromBody] JsonAssignedGenres theData)
    {
        if (!string.IsNullOrEmpty(theData.jsonAssignedGenres))
        {
            AssignedGenres = JsonSerializer.Deserialize<List<Genre>>(theData.jsonAssignedGenres);
        }

        return Partial("_AssignedGenresPartial", this);

    }
    public PartialViewResult OnPostGenresPartial([FromBody] JsonAssignedGenres theData)
    {
        List<int> assignedGenreIds = [];

        if (!string.IsNullOrEmpty(theData.jsonAssignedGenres))
        {
            AssignedGenres = JsonSerializer.Deserialize<List<Genre>>(theData.jsonAssignedGenres);
            assignedGenreIds = AssignedGenres.Select(g => g.Genreid).ToList();
        }

        //Refresh Genres droplist

        IQueryable<Genre> qryUnassignedGenres = from g in _context.Genres.AsNoTracking()
                                                where g.Ownerid.Equals(DataOwner)
                                                orderby g.Genrename
                                                select g;

        if (AssignedGenres is not null)
        {
            qryUnassignedGenres = qryUnassignedGenres.Where(g => !assignedGenreIds.ToList().Contains(g.Genreid));
        }

        UnassignedGenres = new SelectList(qryUnassignedGenres.ToList(), nameof(Genre.Genreid), nameof(Genre.Genrename));


        return Partial("_GenresPartial", this);
    }

    public IActionResult OnPostAssignGenre([FromBody] JsonAssignedGenres theData)
    {

        AssignedGenres = string.IsNullOrEmpty(theData.jsonAssignedGenres) ? [] : JsonSerializer.Deserialize<List<Genre>>(theData.jsonAssignedGenres);

        if (_context.Genres.Find(theData.id, DataOwner) is Genre theGenre)
        {
            AssignedGenres.Add(theGenre);

            AssignedGenres.Sort((a, b) => a.Genrename.CompareTo(b.Genrename));

            jsonAssignedGenres = JsonSerializer.Serialize(AssignedGenres);
        }
        else
        {
            ReportError($"Genre with id {SelectedGenreId} not found");
        }

        return new JsonResult(jsonAssignedGenres);
    }
    public IActionResult OnPostUnassignGenre([FromBody] JsonAssignedGenres theData)
    {
        AssignedGenres = string.IsNullOrEmpty(theData.jsonAssignedGenres) ? [] : JsonSerializer.Deserialize<List<Genre>>(theData.jsonAssignedGenres);

        AssignedGenres.Remove(AssignedGenres.Find(g => g.Genreid.Equals(theData.id)));

        jsonAssignedGenres = JsonSerializer.Serialize(AssignedGenres);

        return new JsonResult(jsonAssignedGenres);
    }
    public IActionResult OnPostRefreshAssignedGenres([FromBody] JsonAssignedGenres theData)
    {
        AssignedGenres = string.IsNullOrEmpty(theData.jsonAssignedGenres) ? [] : JsonSerializer.Deserialize<List<Genre>>(theData.jsonAssignedGenres);

        for (int i = 0; i < AssignedGenres.Count; i++)
        {
            if (_context.Genres.Find(AssignedGenres[i].Genreid, AssignedGenres[i].Ownerid) is Genre refGenre)
            {
                AssignedGenres[i].Genrename = refGenre.Genrename;
            }
            else
            {
                AssignedGenres.RemoveAt(i);
            }
        }

        jsonAssignedGenres = JsonSerializer.Serialize(AssignedGenres);

        return new JsonResult(jsonAssignedGenres);
    }
    #endregion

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
            AssignedAuthors = JsonSerializer.Deserialize<List<Authors>>(jsonAssignedAuthors);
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

            jsonAssignedAuthors = JsonSerializer.Serialize(AssignedAuthors);

            NewAuthors.Remove(author);

            SetDirty();

            AssignedAuthors.Sort((a, b) => a.Name.CompareTo(b.Name));
        }

        RebuildAssignments();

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
        RebuildAssignments();

        BookInfo volume = null;

        if (Volumes is not null && SelectedVolume.HasValue && SelectedVolume.Value < Volumes.Length)
        {

            volume = Volumes[SelectedVolume.Value];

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
                Book.Published = dtPublished.ToString(StringOps.DateFormat);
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

                                    jsonAssignedAuthors = JsonSerializer.Serialize(AssignedAuthors);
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
                            jsonAssignedGenres = JsonSerializer.Serialize(AssignedGenres);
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
        /*
                These two lines are required to get the html textarea fields to update properly.
                Comments is also a textarea, but is never updated by server-side code.
                See: https://github.com/dotnet/aspnetcore/issues/3193
        */
        ModelState["Book.Title"].AttemptedValue = Book.Title;
        ModelState["Book.Description"].AttemptedValue = Book.Description;

        return Page();
    }
    #endregion
}

