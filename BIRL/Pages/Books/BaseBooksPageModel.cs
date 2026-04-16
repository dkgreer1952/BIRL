using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;

namespace BIRL.Pages.Books;

public class Booklist
{
    public Booklist() { }

    public Booklist(List inList, int? inRank, DateTime? createDate, bool bAdded)
    {
        Listid = inList.Listid;
        ListName = inList.Listname;
        Description = inList.Description;
        Rank = inRank;
        Ownerid = inList.Ownerid;
        Added = bAdded;
        CreateDate = createDate;
    }
    public int Listid { get; set; }
    public string ListName { get; set; }
    public string Description { get; set; }
    public int? Rank { get; set; }
    public string Ownerid { get; set; }
    public bool Added { get; set; }
    public DateTime? CreateDate { get; set; }
}

//Manually synchronize Author class in globals.ts with this class
public class Authors
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Role { get; set; }
    public string OwnerId { get; set; }

    public Authors() { }
    public Authors(Author theAuthor)
    {
        Id = theAuthor.Authorid;
        Name = theAuthor.Authorname;
        Role = theAuthor.Role;
        OwnerId = theAuthor.Ownerid;
    }
}


public partial class BaseBooksPageModel : BasePageModel
{
    public BaseBooksPageModel(BIRLContext context,
        IConfiguration configuration,
        IAuthorizationService authorizationService,
        ILogger logger,
        IOptionsValues options)
        : base(context, configuration, authorizationService, options, logger)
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

    [BindProperty]
    public string msgInfo { get; set; }

    [BindProperty(SupportsGet = true)]
    public Book book { get; set; }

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
        //The serialization of the content in these json* properties was done by the Response.Ok functions in the
        //Minimal API functions in Program.cs.  Response.Ok produces different case for property names
        //than JsonSerializer.Deserialize normally expects, thus set the deserialization to be case-insensitive here.

        var options = new JsonSerializerOptions(JsonSerializerDefaults.Web);

        AssignedAuthors = string.IsNullOrEmpty(jsonAssignedAuthors) ? [] : JsonSerializer.Deserialize<List<Authors>>(jsonAssignedAuthors, options);

        AssignedLists = string.IsNullOrEmpty(jsonAssignedLists) ? [] : JsonSerializer.Deserialize<List<Booklist>>(jsonAssignedLists, options);

        AssignedGenres = string.IsNullOrEmpty(jsonAssignedGenres) ? [] : JsonSerializer.Deserialize<List<Genre>>(jsonAssignedGenres, options);

    }

    #endregion

    //Handlers for UI element interactions
    #region Handlers

    //In the View handlers below, the choice to use POST requests over GET is driven by the potentially large inbound json data,
    //particularly in the case of AssignedListsPartial.  POST has no limits on request data, whereas GET does.
    //Thus for consistency, all these handlers use POST.

    #region Authors

    public PartialViewResult OnPostAssignedAuthorsPartial([FromBody] List<Authors> authors)
    {
        return Partial("_AssignedAuthorsPartial", authors);
    }
    public PartialViewResult OnPostAuthorsPartial(string authorPattern, [FromBody] List<Authors> authors, bool clearList = false)
    {
        if (clearList)
        {
            List<Authors> empty = [];
            UnassignedAuthors = new(empty, nameof(Authors.Id), nameof(Authors.Name));
            return Partial("_AuthorsPartial", this);
        }

        List<int> assignedAuthorIds = authors != null ? authors.Select(a => a.Id).ToList() : [];

        // Refresh authors dropist
        var qryUnassignedAuthors = from a in _context.Authors.AsNoTracking()
                                   where a.Ownerid.Equals(DataOwner)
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


        UnassignedAuthors = new(qryUnassignedAuthors.ToList(), nameof(Authors.Id), nameof(Authors.Name));

        return Partial("_AuthorsPartial", this);
    }
    #endregion

    #region Lists

    public PartialViewResult OnPostListsPartial([FromBody] List<Booklist> lists)
    {
        //Refresh booklists droplist

        List<int> assignedListIds = lists != null ? lists.Select(l => l.Listid).ToList() : [];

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
    public PartialViewResult OnPostAssignedListsPartial(string SortCol, string SortDir, [FromBody] List<Booklist> lists)
    {
        if (lists != null)
        {
            if (SortCol == "Name")
            {
                if (SortDir == "Asc")
                {
                    lists.Sort((a, b) => a.ListName.CompareTo(b.ListName));
                }
                else
                {
                    lists.Sort((b, a) => a.ListName.CompareTo(b.ListName));
                }
            }
            else if (SortCol == "Date")
            {
                //Note: Newly added lists will not have a CreateDate, so use Nullable compare to avoid fault
                if (SortDir == "Asc")
                {
                    lists.Sort((a, b) =>
                    {
                        var ret = Nullable.Compare<DateTime>(a.CreateDate, b.CreateDate);
                        if (ret == 0) ret = a.ListName.CompareTo((b.ListName));
                        return ret;

                    });
                }
                else
                {
                    lists.Sort((b, a) =>
                    {
                        var ret = Nullable.Compare<DateTime>(a.CreateDate, b.CreateDate);
                        if (ret == 0) ret = b.ListName.CompareTo((a.ListName));
                        return ret;
                    });
                }

            }
        }

        return Partial("_AssignedListsPartial", lists);
    }
    #endregion

    #region Genres

    public PartialViewResult OnPostAssignedGenresPartial([FromBody] List<Genre> genres)
    {
        return Partial("_AssignedGenresPartial", genres);
    }
    public PartialViewResult OnPostGenresPartial([FromBody] List<Genre> genres)
    {
        AssignedGenres = genres;

        List<int> assignedGenreIds = AssignedGenres != null ? AssignedGenres.Select(g => g.Genreid).ToList() : [];

        //Refresh Genres droplist

        IQueryable<Genre> qryUnassignedGenres = from g in _context.Genres.AsNoTracking()
                                                where g.Ownerid.Equals(DataOwner)
                                                orderby g.Genrename
                                                select g;

        if (assignedGenreIds.Count > 0)
        {
            qryUnassignedGenres = qryUnassignedGenres.Where(g => !assignedGenreIds.ToList().Contains(g.Genreid));
        }

        UnassignedGenres = new SelectList(qryUnassignedGenres.ToList(), nameof(Genre.Genreid), nameof(Genre.Genrename));

        return Partial("_GenresPartial", this);
    }
    #endregion

    public async Task<IActionResult> OnPostNewAuthorAsync(string author)
    {
        _context.Authors.Add(new Author
        {
            Authorname = author,
            Ownerid = book.Ownerid
        });

        _context.SaveChanges();

        var options = new JsonSerializerOptions(JsonSerializerDefaults.Web);

        if (!string.IsNullOrEmpty(jsonAssignedAuthors))
        {
            AssignedAuthors = JsonSerializer.Deserialize<List<Authors>>(jsonAssignedAuthors, options);
        }
        else
        {
            AssignedAuthors = [];
        }

        var qryNewAuthor = from a in _context.Authors.AsNoTracking()
                           where a.Authorname.Equals(author) && a.Ownerid.Equals(book.Ownerid)
                           select a;

        if (await qryNewAuthor.FirstOrDefaultAsync() is Author theAuthor)
        {
            AssignedAuthors.Add(new(theAuthor));


            jsonAssignedAuthors = JsonSerializer.Serialize(AssignedAuthors, options);

            NewAuthors.Remove(author);

            SetDirty();

            AssignedAuthors.Sort((a, b) => {
                var ret = String.Compare(a.Role, b.Role);
                if (ret == 0) ret = a.Name.CompareTo(b.Name);
                return ret;
                });
        }

        RebuildAssignments();

        return Page();
    }
    public async Task<IActionResult> OnPostSearchISBNAsync([FromServices] IBookService bookService)
    {
        if (!string.IsNullOrWhiteSpace(book.Isbn))
        {
            Volumes = bookService.SearchISBN(book.Isbn, out string ISBNError);

            if (!string.IsNullOrEmpty(ISBNError))
            {
                ModelState.AddModelError("book.Isbn", ISBNError);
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
        var options = new JsonSerializerOptions(JsonSerializerDefaults.Web);

        RebuildAssignments();

        BookInfo volume = null;

        if (Volumes is not null && SelectedVolume.HasValue && SelectedVolume.Value < Volumes.Length)
        {

            volume = Volumes[SelectedVolume.Value];

            if (string.IsNullOrEmpty(book.Title?.Trim()) || book.Title.Equals("Searching for Title"))
            {
                book.Title = volume.Title;
            }

            if (string.IsNullOrEmpty(book.Description))
            {
                book.Description = volume.Description;
            }
            else if (book.Description != volume.Description)
            {
                book.Description = $"{book.Description}\r\n\r\n{volume.Description}";
            }

            if (DateTime.TryParse(volume.Published, out DateTime dtPublished))
            {
                book.Published = dtPublished.ToShortDateString();
            }
            else
            {
                book.Published = volume.Published;
            }

            if (!string.IsNullOrEmpty(volume.PreviewLink))
            {
                book.PreviewUrl = volume.PreviewLink;
                book.ThumbnailUrl = volume.Thumbnail;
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

                        if (!AssignedAuthors.Any(a => a.Name.Equals(authorSearch, StringComparison.OrdinalIgnoreCase) && a.OwnerId.Equals(book.Ownerid)))
                        {
                            //See if we have an author by this name in the database

                            var qryExistingAuthor = from x in _context.Authors.AsNoTracking()
                                                    where x.Ownerid.Equals(book.Ownerid)
                                                    select x;

                            var ExistingAuthor = await qryExistingAuthor.FirstOrDefaultAsync(x => x.Authorname.Equals(authorSearch));

                            if (ExistingAuthor == null)
                            {
                                //The search failed.  
                                //If there's a MI, we may not have it in the database.  Try omitting it, and search again.

                                authorName = $"{authorLast}, {authorFirst}".Trim();

                                ExistingAuthor = await qryExistingAuthor.FirstOrDefaultAsync(x => x.Authorname.Equals(authorName));

                                if (ExistingAuthor == null)
                                {
                                    //Still no match.  As a last attempt, consider that the last name may
                                    //be in two parts.

                                    authorName = $"{authorMI} {authorLast}, {authorFirst}".Trim();
                                    ExistingAuthor = await qryExistingAuthor.FirstOrDefaultAsync(x => x.Authorname.Equals(authorName));
                                }
                            }

                            if (ExistingAuthor is not null) //Found a matching author in the database.
                            {
                                //Verify that the author just found is not already in AssignedAuthors
                                //before we add them.

                                if (!AssignedAuthors.Any(a => a.Id.Equals(ExistingAuthor.Authorid) && a.OwnerId.Equals(ExistingAuthor.Ownerid)))
                                {
                                    AssignedAuthors.Add(new()
                                    {
                                        Id = ExistingAuthor.Authorid,
                                        Name = ExistingAuthor.Authorname,
                                        OwnerId = ExistingAuthor.Ownerid
                                    }
                                    );

                                    jsonAssignedAuthors = JsonSerializer.Serialize(AssignedAuthors, options);
                                }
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
                                       where x.Genrename.Equals(genre) && x.Ownerid.Equals(book.Ownerid)
                                       select x;

                        var ExistingGenre = await qryGenre.FirstOrDefaultAsync();

                        if (ExistingGenre is not null) //Found it.  Assign it
                        {
                            AssignedGenres.Add(ExistingGenre);
                            jsonAssignedGenres = JsonSerializer.Serialize(AssignedGenres, options);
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
            ModelState.AddModelError("book.Isbn", "No record selected");
        }
        /*
                These two lines are required to get the html textarea fields to update properly.
                Comments is also a textarea, but is never updated by server-side code.
                See: https://github.com/dotnet/aspnetcore/issues/3193
        */
        ModelState["book.Title"].AttemptedValue = book.Title;
        ModelState["book.Description"].AttemptedValue = book.Description;

        return Page();
    }
    #endregion
}

