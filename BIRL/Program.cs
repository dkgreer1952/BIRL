global using BIRL.Authorization;
global using BIRL.Logger;
global using BIRL.Models;
global using BIRL_Lib;
global using Microsoft.AspNetCore.Identity;
global using Microsoft.AspNetCore.Mvc.RazorPages;
global using Microsoft.EntityFrameworkCore;
using BIRL;
using BIRL.Pages.Authors;
using BIRL.Pages.Booklists;
using BIRL.Pages.Books;
using BIRL.Pages.Genres;
using IdentitySample.Logger;
#if COMPRESSION
using Microsoft.AspNetCore.ResponseCompression;
using System.IO.Compression;
#endif
using Microsoft.Extensions.Logging.EventLog;
using Oracle.ManagedDataAccess.Client;
using System.Collections.Specialized;
using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Web;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("BIRLContext");

builder.Services.AddDbContext<BIRLContext>(options =>
    options.UseOracle(connectionString,
        b => b.UseOracleSQLCompatibility(OracleSQLCompatibility.DatabaseVersion21)));

builder.Services.AddDbContext<LogContext>(options =>
    options.UseOracle(connectionString,
        b => b.UseOracleSQLCompatibility(OracleSQLCompatibility.DatabaseVersion21)));

builder.Logging.ClearProviders();

builder.Logging.AddDebug();

builder.Logging.AddColorConsoleLogger();

//builder.Logging.AddColorConsoleLogger(configuration =>
//{
//    // Replace warning value from appsettings.json of "Cyan"
//    configuration.LogLevelToColorMap[LogLevel.Warning] = ConsoleColor.DarkYellow;
//    // Replace warning value from appsettings.json of "Red"
//    configuration.LogLevelToColorMap[LogLevel.Error] = ConsoleColor.DarkRed;
//});

builder.Logging.AddDBLogger(options =>
        options.ConnectionString = connectionString
);
#if COMPRESSION
builder.Services.AddResponseCompression(options =>
{
    options.EnableForHttps = true;
    options.Providers.Add<BrotliCompressionProvider>(); //Priortize Brotli for modern browsers...
    options.Providers.Add<GzipCompressionProvider>(); //...then Gzip for older browsers
    options.MimeTypes = ResponseCompressionDefaults.MimeTypes.Concat([
        "application/json",
        "application/api+json",
        "text/csv",
        "text/javascript",
        "image/svg+xml",
        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
        "application/xhtml+xml"
    ]);
});

builder.Services.Configure<BrotliCompressionProviderOptions>(options =>
{
    options.Level = CompressionLevel.Fastest;
});

builder.Services.Configure<GzipCompressionProviderOptions>(options =>
{
    options.Level = CompressionLevel.SmallestSize;
});
#endif
if (OperatingSystem.IsWindows()) //Runtime OS detection
{
    builder.Logging.AddEventLog(new EventLogSettings()
    {
        SourceName = "BIRL",
        LogName = "BIRL_Oracle"
    });
}

var appSettings = builder.Configuration.GetSection("AppSettings").Get<AppSettings>();

builder.Services.AddScoped<IOptionsValues, OptionsJson>();

#if DEBUG
builder.Services.AddDatabaseDeveloperPageExceptionFilter();
#else
// The default HSTS value is 30 days. See https://aka.ms/aspnetcore-hsts.
builder.Services.AddHsts(options =>
{
    options.Preload = true;
    options.IncludeSubDomains = true;
    options.MaxAge = TimeSpan.FromDays(730);
}
);
#endif

builder.Services.AddRazorPages(options =>
{
    options.Conventions.AllowAnonymousToPage("/DatabaseDown");
})
    .AddViewOptions(options =>
    {
        options.HtmlHelperOptions.ClientValidationEnabled = false;
    });

var app = builder.Build();


await using (var scope = app.Services.CreateAsyncScope())
{
    var services = scope.ServiceProvider;

    try
    {
        using var context = services.GetRequiredService<BIRLContext>();

        if (context.Database.CanConnect())
        {
            BIRLRoles.Initialize(services, "BIRLAdminchangeme2!").Wait();

            SeedData.Initialize(services).Wait();
        }
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Database error: {Message}", ex.Message);
    }

}

// Set global culture and date format
var cultureInfo = new CultureInfo("en-US")
{
    DateTimeFormat =
    {
        ShortDatePattern = appSettings.ShortDatePattern,
        LongDatePattern = appSettings.LongDatePattern
    }
};

// Apply culture globally
CultureInfo.DefaultThreadCurrentCulture = cultureInfo;
CultureInfo.DefaultThreadCurrentUICulture = cultureInfo;

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Errors/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
    app.UseHttpsRedirection();
}
#if COMPRESSION
app.UseResponseCompression(); //Do  this first...
#endif
app.UseStaticFiles(); //then this

app.UseStatusCodePagesWithReExecute("/Errors/{0}");

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

#region MinimalAPIs

var apiGrp = app.MapGroup("/api");
var bookGrp = apiGrp.MapGroup("/books");
var authorGrp = apiGrp.MapGroup("/authors");
var listGrp = apiGrp.MapGroup("/lists");
var genreGrp = apiGrp.MapGroup("/genres");
var configGrp = apiGrp.MapGroup("/config");

//Note: The [From*] attributes below may be omitted.  The Razor framework will search for the sources.
//Adding the attributes explicitly improves efficiency.

//Called from books_index.ts when a book is added or updated to update the column header counts on the Books page
//if this option is on
bookGrp.MapPost("/updatecolumncounts/{jsonParams}", (string jsonParams, [FromBody] string sql, [FromServices] BIRLContext context) =>
{
    BirlParam[] birlParams = JsonSerializer.Deserialize<BirlParam[]>(jsonParams);

    //Because OracleParameter cannot be safely serialized, re-construct a local array from birlParams and pass it to FromSqlRaw

    OracleParameter[] oracleParams = Array.ConvertAll(birlParams, element =>
    {
        return element.pType switch
        {
            ParamType.Int32 => new OracleParameter(element.pName, element.iValue),
            ParamType.String => new OracleParameter(element.pName, element.sValue),
            _ => null
        };
    });

    var qryBooks = context.BirlTitlesandauthors.FromSqlRaw(sql, oracleParams);

    var books = qryBooks.Select(b => new
    {
        b.Bookid,
        b.Ownerid,
        b.Hardcover,
        b.Paperback,
        b.Kindle,
        b.Nook,
        b.Acquired,
        b.Read
    }).ToArray();

    ColumnCounts columnCounts = new()
    {
        ShowColumnCounts = true,

        NumHardcover = books.Count(b => b.Hardcover != null),
        NumPaperback = books.Count(b => b.Paperback != null),
        NumKindle = books.Count(b => b.Kindle != null),
        NumNook = books.Count(b => b.Nook != null),
        NumAcquired = books.Count(b => b.Acquired != null),
        NumRead = books.Count(b => b.Read != null)
    };

    return Results.Ok(columnCounts);
});

//Called from books_index.ts when a book is added or updated to determine whether the book should be displayed (i.e. is not filtered out) on the Books page
bookGrp.MapPost("/isbookvisible/{id:min(1)}/{jsonParams}", (int id, string jsonParams, [FromBody] string sql, [FromServices] BIRLContext context) =>
{
    BirlParam[] birlParams = JsonSerializer.Deserialize<BirlParam[]>(jsonParams);

    //Because OracleParameter cannot be safely serialized, re-construct a local array from birlParams and pass it to FromSqlRaw

    OracleParameter[] oracleParams = Array.ConvertAll(birlParams, element =>
    {
        return element.pType switch
        {
            ParamType.Int32 => new OracleParameter(element.pName, element.iValue),
            ParamType.String => new OracleParameter(element.pName, element.sValue),
            _ => null
        };
    });

    var qryBooks = context.BirlTitlesandauthors.FromSqlRaw(sql, oracleParams);
    var IsVisible = qryBooks.AsNoTracking().Any(b => b.Bookid == id);

    return Results.Ok(IsVisible);
});

//Called from books_addedit.ts during Author assignment
bookGrp.MapPut("/addauthor/{id:min(1)}/{DataOwner}", (int id, string DataOwner, [FromBody] List<Authors> AssignedAuthors, [FromServices] BIRLContext context) =>
{
    AssignedAuthors ??= [];

    if (context.Authors.Find(id, DataOwner) is Author theAuthor)
    {
        AssignedAuthors.Add(new(theAuthor));

        AssignedAuthors.Sort((a, b) =>
        {
            var ret = String.Compare(a.Role, b.Role);
            if (ret == 0) ret = a.Name.CompareTo(b.Name);
            return ret;
        });
    }

    return Results.Ok(AssignedAuthors);
});

//Called from books_addedit.ts during Author unassignment
bookGrp.MapDelete("/removeauthor/{id:min(1)}/{DataOwner}", (int id, string DataOwner, [FromBody] List<Authors> AssignedAuthors) =>
{
    AssignedAuthors.Remove(AssignedAuthors.Find(a => a.Id == id && a.OwnerId == DataOwner));

    return Results.Ok(AssignedAuthors);
});

//Called from books_addedit.ts during Author refresh
bookGrp.MapPost("/refreshassignedauthors", ([FromBody] List<Authors> AssignedAuthors, [FromServices] BIRLContext context) =>
{
    AssignedAuthors ??= [];

    for (int i = 0; i < AssignedAuthors.Count; i++)
    {
        if (context.Authors.Find(AssignedAuthors[i].Id, AssignedAuthors[i].OwnerId) is Author refAuthor)
        {
            AssignedAuthors[i].Name = refAuthor.Authorname;
            AssignedAuthors[i].Role = refAuthor.Role;
        }
        else
        {
            AssignedAuthors.RemoveAt(i);
        }
    }

    AssignedAuthors.Sort((a, b) =>
    {
        var ret = String.Compare(a.Role, b.Role);
        if (ret == 0) ret = a.Name.CompareTo(b.Name);
        return ret;
    });

    return Results.Ok(AssignedAuthors);
});

//Called from books_addedit.ts during List assignment
bookGrp.MapPut("/addlist/{id:min(1)}/{DataOwner}", (int id, string DataOwner, [FromBody] List<Booklist> AssignedLists, [FromServices] BIRLContext context) =>
{
    AssignedLists ??= [];

    if (context.Lists.Find(id, DataOwner) is List theList)
    {
        AssignedLists.Add(new(theList, null, null, true));

        AssignedLists.Sort((a, b) => a.ListName.CompareTo(b.ListName));
    }

    return Results.Ok(AssignedLists);
});

//Called from books_addedit.ts during List unassignment
bookGrp.MapDelete("/removelist/{id:min(1)}/{DataOwner}", (int id, string DataOwner, [FromBody] List<Booklist> AssignedLists) =>
{
    AssignedLists.Remove(AssignedLists.Find(l => l.Listid.Equals(id) && l.Ownerid.Equals(DataOwner)));

    return Results.Ok(AssignedLists);
});

//Called from books_addedit.ts during List rank change
//Note: min(1) constraint on rank route parameter is a backstop to, and should match, min="1" constraint on the input in _AssignedListsPartial.cshtml
bookGrp.MapPut("/rankchanged/{id:min(1)}/{Ownerid}/{rank:min(1)?}", (int id, string Ownerid, int? rank, [FromBody] List<Booklist> AssignedLists) =>
{
    if (AssignedLists.Find(l => l.Listid == id && l.Ownerid == Ownerid) is Booklist theList)
    {
        theList.Rank = rank;
    }

    return Results.Ok(AssignedLists);
});

//Called from books_addedit.ts during Lists refresh
bookGrp.MapPost("/refreshlists", ([FromBody] List<Booklist> AssignedLists, [FromServices] BIRLContext context) =>
{
    AssignedLists ??= [];

    for (int i = 0; i < AssignedLists.Count; i++)
    {
        if (context.Lists.Find(AssignedLists[i].Listid, AssignedLists[i].Ownerid) is List refList)
        {
            AssignedLists[i].ListName = refList.Listname;
            AssignedLists[i].Description = refList.Description;
        }
        else
        {
            AssignedLists.RemoveAt(i);
        }
    }

    return Results.Ok(AssignedLists);
});

//Called from books_addedit.ts during Genre assignment
bookGrp.MapPut("/addgenre/{id:min(1)}/{DataOwner}", (int id, string DataOwner, [FromBody] List<Genre> AssignedGenres, [FromServices] BIRLContext context) =>
{
    AssignedGenres ??= [];

    if (context.Genres.Find(id, DataOwner) is Genre theGenre)
    {
        AssignedGenres.Add(theGenre);

        AssignedGenres.Sort((a, b) => a.Genrename.CompareTo(b.Genrename));
    }

    return Results.Ok(AssignedGenres);
});

//Called from books_addedit.ts during Genre unassignment
bookGrp.MapDelete("/removegenre/{id:min(1)}/{DataOwner}", (int id, string DataOwner, [FromBody] List<Genre> AssignedGenres) =>
{
    AssignedGenres.Remove(AssignedGenres.Find(g => g.Genreid.Equals(id) && g.Ownerid.Equals(DataOwner)));

    return Results.Ok(AssignedGenres);
});

//Called from books_index.ts during Genre refresh
bookGrp.MapPost("/refreshgenres", ([FromBody] List<Genre> AssignedGenres, [FromServices] BIRLContext context) =>
{
    AssignedGenres ??= [];

    for (int i = 0; i < AssignedGenres.Count; i++)
    {
        if (context.Genres.Find(AssignedGenres[i].Genreid, AssignedGenres[i].Ownerid) is Genre refGenre)
        {
            AssignedGenres[i].Genrename = refGenre.Genrename;
        }
        else
        {
            AssignedGenres.RemoveAt(i);
        }
    }

    return Results.Ok(AssignedGenres);
});

//Called from books_addedit.ts LoadUnassignedAuthors function
bookGrp.MapPost("/unassignedauthors/{OwnerId}/{AuthorPattern}", (string OwnerId, string AuthorPattern, [FromBody] Authors[] AssignedAuthors, [FromServices] BIRLContext context) =>
{
    var decodedPattern = Uri.UnescapeDataString(AuthorPattern);

    List<int> assignedAuthorIds = AssignedAuthors != null ? [.. AssignedAuthors.Select(a => a.Id)] : [];

    // Refresh authors dropist
    var qryUnassignedAuthors = from a in context.Authors.AsNoTracking()
                               where a.Ownerid.Equals(OwnerId)
                               orderby a.Authorname
                               select new Authors { Id = a.Authorid, Name = a.Authorname, OwnerId = a.Ownerid };

    if (decodedPattern != "*") // "*" passed from LoadUnassignedAuthors indicates no pattern
    {
        qryUnassignedAuthors = qryUnassignedAuthors.Where(a => a.Name.Contains(decodedPattern));
    }

    if (assignedAuthorIds.Count > 0)
    {
        qryUnassignedAuthors = qryUnassignedAuthors.Where(a => !assignedAuthorIds.Contains(a.Id));
    }

    var UnassignedAuthors = qryUnassignedAuthors.ToArray();

    return Results.Ok(UnassignedAuthors);
});

//Called from books_addedit.ts LoadUnassignedLists function
bookGrp.MapPost("/unassignedlists/{OwnerId}", (string OwnerId, [FromBody] Booklist[] AssignedLists, [FromServices] BIRLContext context) =>
{
    List<int> assignedListIds = AssignedLists != null ? AssignedLists.Select(l => l.Listid).ToList() : [];

    IQueryable<List> qryUnassignedLists = from l in context.Lists.AsNoTracking()
                                          where l.Ownerid.Equals(OwnerId)
                                          orderby l.Listname
                                          select l;

    if (assignedListIds.Count > 0)
    {
        qryUnassignedLists = qryUnassignedLists.Where(l => !assignedListIds.Contains(l.Listid));
    }

    var UnassignedLists = qryUnassignedLists.Select(l => new Booklist
    {
        //This is all we need for the droplist
        Listid = l.Listid,
        ListName = l.Listname
    }).ToArray();

    return Results.Ok(UnassignedLists);
});

//Called from books_addedit.ts LoadUnassignedGenres function
bookGrp.MapPost("/unassignedgenres/{OwnerId}", (string OwnerId, [FromBody] Genre[] AssignedGenres, [FromServices] BIRLContext context) =>
{
    List<int> assignedGenreIds = AssignedGenres != null ? AssignedGenres.Select(g => g.Genreid).ToList() : [];

    //Refresh Genres droplist

    IQueryable<Genre> qryUnassignedGenres = from g in context.Genres.AsNoTracking()
                                            where g.Ownerid.Equals(OwnerId)
                                            orderby g.Genrename
                                            select g;

    if (assignedGenreIds.Count > 0)
    {
        qryUnassignedGenres = qryUnassignedGenres.Where(g => !assignedGenreIds.ToList().Contains(g.Genreid));
    }

    var UnassignedGenres = qryUnassignedGenres.ToArray();

    return Results.Ok(UnassignedGenres);
});

//Called from books_addedit.ts to obtain the base64 string representing an image
bookGrp.MapPost("/imagebase64", async ([FromBody] BookCoverModel image) =>
{
    try
    {
        var imageBytes = await BaseBooksPageModel.GetImageBytesAsync(image.imageUrl);
        return Results.Text(Convert.ToBase64String(imageBytes));
    }
    catch (Exception ex)
    {
        return Results.Problem($"Exception:{ex.Message}\nDetails: {ex.InnerException?.Message}");
    }
});

//Called from Authors/Index.cshtml to update the number of books for each author
authorGrp.MapGet("/authorsnumbooks/{OwnerId}", (string OwnerId, [FromServices] BIRLContext context) =>
{
    IQueryable<AuthorNumBooks> qryAuthors = context.Authors.Where(a => a.Ownerid == OwnerId)
        .LeftJoin(context.Booksauthorslinks,
        author => new { author.Ownerid, author.Authorid },
        authorLink => new { authorLink.Ownerid, authorLink.Authorid },
        (author, authorLink) => new { author, authorLink })
        .GroupBy(x => new { x.author.Authorid, x.author.Ownerid })
        .Select(a => new
        {
            a.Key.Authorid,
            a.Key.Ownerid,
            numBooks = a.Count(x => x.authorLink != null)
        })
        .OrderByDescending(a => a.Authorid)
        .Select(grp => new AuthorNumBooks(grp.Authorid, grp.numBooks));

    try
    {
        var result = qryAuthors.ToList();
        return Results.Ok(result);

    }
    catch (Exception ex)
    {
        return Results.Problem($"Exception:{ex.Message}\nDetails: {ex.InnerException?.Message}");
    }
});

//Called from Authors/Edit page to update the number of books for the author
authorGrp.MapGet("/updatebooks/{AuthorId:min(1)}/{Ownerid}", (int AuthorId, string Ownerid, [FromServices] BIRLContext context) =>
{
    try
    {
        int NumBooks = context.Booksauthorslinks.Where(a => a.Ownerid == Ownerid && a.Authorid == AuthorId).Count();

        return Results.Ok(NumBooks);
    }
    catch (Exception ex)
    {
        return Results.Problem($"Exception:{ex.Message}\nDetails: {ex.InnerException?.Message}");
    }
});

//Called from Authors Add or Edit page when pasting into the Description field
authorGrp.MapPost("/striprefs", ([FromBody] string instr) =>
{
    return Results.Text(Refs.StripRefs(instr).outstr);
});

//Called from books_index.ts and booksandlists.tsto get author record for a given authorid and ownerid
authorGrp.MapGet("/author/{Id:min(1)}/{OwnerId}", (int Id, string OwnerId, [FromServices] BIRLContext context) =>
{
    if (context.Authors.AsNoTracking().FirstOrDefault(a => a.Authorid == Id && a.Ownerid == OwnerId) is Author author)
    {
        var authorRecord = new AuthorRecord(
            author.Authorid,
            author.Authorname,
            author.Aka,
            author.Role,
            author.Born,
            author.Died,
            author.AuthorAndRole
            );

        return Results.Ok(authorRecord);
    }
    else
    {
        return Results.Problem($"Author with Id {Id} and OwnerId {OwnerId} not found.", statusCode: 404);
    }
});

//Called from authors_index.ts to determine whether an author should be displayed (i.e. is not filtered out) on the Authors page
authorGrp.MapGet("/isauthorvisible/{AuthorId:min(1)}/{OwnerId}/{AuthorFilter:int}/{*others}", (int AuthorId, string OwnerId, int AuthorFilter, string others, [FromServices] BIRLContext context) =>
{
    bool isVisible = false;
    int? MinBooks = null;
    int? MaxBooks = null;
    string Search = null;
    string SearchIn = null;

    if (others != null)
    {
        Uri uri = new($"https://example.com?param1=1{others}");
        NameValueCollection queryParams = HttpUtility.ParseQueryString(uri.Query);
        MinBooks = int.TryParse(queryParams["MinBooks"], out int minBooks) ? minBooks : null;
        MaxBooks = int.TryParse(queryParams["MaxBooks"], out int maxBooks) ? maxBooks : null;
        Search = queryParams["Search"];
        SearchIn = queryParams["SearchIn"];
    }

    IQueryable<AuthorItem> qry = AuthorsModel.GetQuery(context, OwnerId, MinBooks, MaxBooks, Search, SearchIn);

    AuthorItem author = qry.AsNoTracking().FirstOrDefault(a => a.Authorid == AuthorId);
    if (author != null)
    {
        isVisible = (AuthorFilterType)AuthorFilter switch
        {
            AuthorFilterType.References => !author.Description.IsEmpty() && Refs.RegexReferences().IsMatch(author.Description),
            AuthorFilterType.NoDescription => author.Description.IsEmpty(),
            AuthorFilterType.NoBorn => author.Born.IsEmpty(),
            _ => true
        };
    }

    return Results.Ok(isVisible);
});

//Called from authors_index.ts to get the list of authorids that are visible (i.e. not filtered out) on the Authors page
authorGrp.MapGet("/allvisibleids/{OwnerId}/{AuthorFilter:int}/{*others}", (string OwnerId, int AuthorFilter, string others, [FromServices] BIRLContext context) =>
{
    int? MinBooks = null;
    int? MaxBooks = null;
    string Search = null;
    string SearchIn = null;


    if (others != null)
    {
        Uri uri = new($"https://example.com?param1=1{others}");
        NameValueCollection queryParams = HttpUtility.ParseQueryString(uri.Query);
        MinBooks = int.TryParse(queryParams["MinBooks"], out int minBooks) ? minBooks : null;
        MaxBooks = int.TryParse(queryParams["MaxBooks"], out int maxBooks) ? maxBooks : null;
        Search = queryParams["Search"];
        SearchIn = queryParams["SearchIn"];
    }

    int[] AuthorIds = [];
    List<AuthorItem> AuthorList = [];

    IQueryable<AuthorItem> qry = AuthorsModel.GetQuery(context, OwnerId, MinBooks, MaxBooks, Search, SearchIn);
    AuthorList = [.. qry.AsNoTracking()];

    AuthorList = (AuthorFilterType)AuthorFilter switch
    {
        AuthorFilterType.NoDescription => [.. AuthorList.Where(a => a.Description.IsEmpty())],
        AuthorFilterType.NoBorn => [.. AuthorList.Where(a => a.Born.IsEmpty())],
        AuthorFilterType.References => [.. AuthorList.Where(a => !a.Description.IsEmpty() && Refs.RegexReferences().IsMatch(a.Description))],
        _ => AuthorList
    };

    AuthorIds = [.. AuthorList.Select(a => a.Authorid)];
    return Results.Ok(AuthorIds);
});

//Called from BooksAndLists report when a book list has been updated
listGrp.MapGet("/list/{Id:min(1)}/{OwnerId}", (int Id, string OwnerId, [FromServices] BIRLContext context) =>
{
    var list = context.Lists.Find(Id, OwnerId);

    return Results.Ok(list);
});

//Called from Booklists/Index.cshtml to update the number of books for each list
listGrp.MapGet("/listsnumbooks/{Ownerid}", (string Ownerid, [FromServices] BIRLContext context) =>
{
    IQueryable<ListNumBooks> qryLists = context.Lists.Where(l => l.Ownerid == Ownerid)
        .LeftJoin(context.Bookslistslinks,
        list => new { list.Ownerid, list.Listid },
        listLink => new { listLink.Ownerid, listLink.Listid },
        (list, listLink) => new { list, listLink })
        .GroupBy(x => new { x.list.Listid, x.list.Ownerid })
        .Select(l => new
        {
            l.Key.Listid,
            l.Key.Ownerid,
            numBooks = l.Count(x => x.listLink != null)
        })
        .OrderByDescending(l => l.Listid)
        .Select(grp => new ListNumBooks(grp.Listid, grp.numBooks));

    try
    {
        var result = qryLists.ToList();

        return Results.Ok(result);

    }
    catch (Exception ex)
    {
        return Results.Problem($"Exception:{ex.Message}\nDetails: {ex.InnerException?.Message}");
    }
});

//Called from booklists_addedit.ts
listGrp.MapPut("/updateqtys/{ListId:min(1)}/{OwnerId}/{Rank:int}/{Qty:int?}", (int ListId, string OwnerId, int Rank, int? Qty, [FromBody] List<QtyElement> Qtys, [FromServices] BIRLContext context) =>
{
    //Locate the record in Qtys
    var theQty = Qtys.FirstOrDefault(q => q.Listid == ListId && q.Ownerid == OwnerId && q.Rank == Rank);

    if (theQty is not null)
    {
        theQty.Qty = Qty;
    }
    else
    {
        Qtys.Add(new()
        {
            Listid = ListId,
            Ownerid = OwnerId,
            Rank = Rank,
            Qty = Qty
        });

        Qtys.Sort((a, b) => a.Rank.CompareTo(b.Rank));
    }

    //Now save to database

    try
    {
        var deleteThese = context.ListsQtys.Where(q => q.Ownerid == OwnerId && q.Listid == ListId);

        context.ListsQtys.RemoveRange(deleteThese);

        foreach (var qty in Qtys)
        {
            context.ListsQtys.Add(new ListsQty
            {
                Listid = qty.Listid,
                Ownerid = qty.Ownerid,
                Rank = qty.Rank,
                Qty = qty.Qty
            });
        }

        context.SaveChanges();
    }
    catch (Exception ex)
    {
        return Results.Problem($"Exception:{ex.Message}\nDetails: {ex.InnerException.Message}");
    }

    return Results.Ok(Qtys);
});

//Called from booklists_addedit.ts
listGrp.MapPut("/deleteqty/{ListId:min(1)}/{OwnerId}/{Rank:int}", (int ListId, string OwnerId, int Rank, [FromBody] List<QtyElement> Qtys, [FromServices] BIRLContext context) =>
{
    //Locate the record in Qtys
    var theQty = Qtys.FirstOrDefault(q => q.Listid == ListId && q.Ownerid == OwnerId && q.Rank == Rank);

    if (theQty is not null)
    {
        Qtys.Remove(theQty);
    }

    try
    {
        var deleteThis = context.ListsQtys.Where(q => q.Ownerid == OwnerId && q.Listid == ListId && q.Rank == Rank).FirstOrDefault();

        context.ListsQtys.Remove(deleteThis);

        context.SaveChanges();
    }
    catch (Exception ex)
    {
        return Results.Problem($"Exception:{ex.Message}\nDetails: {ex.InnerException.Message}");
    }

    return Results.Ok(Qtys);
});

//Called from Books/Index.cshtml to get name of genre
genreGrp.MapGet("/genrename/{Id:min(1)}/{OwnerId}", (int Id, string OwnerId, [FromServices] BIRLContext context) =>
{
    var genre = context.Genres.Find(Id, OwnerId);

    return Results.Text(genre?.Genrename);
});

//Called from Genres/Index.cshtml to update the number of books for each genre
genreGrp.MapGet("/genresnumbooks/{Ownerid}", (string Ownerid, [FromServices] BIRLContext context) =>
{
    IQueryable<GenreNumBooks> qryGenres = context.Genres.Where(g => g.Ownerid == Ownerid)
        .LeftJoin(context.Booksgenrelinks,
        genre => new { genre.Ownerid, genre.Genreid },
        genreLink => new { genreLink.Ownerid, genreLink.Genreid },
        (genre, genreLink) => new { genre, genreLink })
        .GroupBy(x => new { x.genre.Genreid, x.genre.Ownerid })
        .Select(g => new
        {
            g.Key.Genreid,
            g.Key.Ownerid,
            numBooks = g.Count(x => x.genreLink != null)
        })
        .OrderByDescending(g => g.Genreid)
        .Select(grp => new GenreNumBooks(grp.Genreid, grp.numBooks));
    try
    {
        var result = qryGenres.ToList();
        return Results.Ok(result);
    }
    catch (Exception ex)
    {
        return Results.Problem($"Exception:{ex.Message}\nDetails: {ex.InnerException?.Message}");
    }
});

//Called from filters.ts to get the current BookFilter
apiGrp.MapGet("/getfilter/{OwnerId}", (string OwnerId, [FromServices] IOptionsValues options) =>
{
    options.Initialize(OwnerId);

    var filter = options.BookFilter;

    return filter != null ? Results.Ok(filter) : Results.NoContent();

});

//Called from books_index.ts to save a newly selected filter
apiGrp.MapPut("/selectfilter/{GroupId:int}/{FilterId:int}/{OwnerId?}", (int GroupId, int FilterId, string OwnerId, [FromServices] IOptionsValues options) =>
{
    if (OwnerId is null)
    {
        return Results.Problem("OwnerId is missing", statusCode: 400);
    }

    if (GroupId < 0 || FilterId < 0)
    {
        return Results.Problem("GroupId and FilterId must be >= 0", statusCode: 400);
    }

    try
    {
        options.Initialize(OwnerId);

        options.BookFilter = (GroupId, FilterId) == (0, 0) ? null : new(GroupId, FilterId);
    }
    catch (Exception ex)
    {
        return Results.Problem($"Exception:{ex.Message}\nDetails: {ex.InnerException.Message}");
    }

    return Results.NoContent();
});

//Called from Reports/BooksAndLists.cshtml to save the report settings
apiGrp.MapPut("/listsreport/{OwnerId}/{oldListAge:int}/{maxModAge:int?}", (string OwnerId, int oldListAge, int? maxModAge, [FromServices] IOptionsValues options) =>
{
    try
    {
        options.Initialize(OwnerId);
        options.MaxModAge = maxModAge; options.OldListAge = oldListAge;
    }
    catch (Exception ex)
    {
        return Results.InternalServerError(ex.Message);
    }

    return Results.NoContent();
});

//Called from filters.ts to save a filter
configGrp.MapPut("/savefilter/{OwnerId}/{GroupId:int}/{FilterId:int}/{NewGroup:int}", (string OwnerId, int GroupId, int FilterId, int NewGroup, [FromBody] FilterUpdate filterUpdate, [FromServices] BIRLContext context) =>
{
    Filter filter = null;

    if (OwnerId == "*")
    {
        return Results.Problem("OwnerId is missing", statusCode: 400);
    }

    if (filterUpdate.Order < 1 || filterUpdate.Description.IsEmpty() || filterUpdate.Query.IsEmpty())
    {
        return Results.Problem("Filter order must be a positive integer, and description and query cannot be empty", statusCode: 400);
    }

    try
    {
        // Implementation for saving filter
        filter = context.Filters.FirstOrDefault(f => f.Ownerid == OwnerId && f.Groupid == GroupId && f.Filterid == FilterId);
        if (filter != null)
        {
            if (NewGroup > 0)
            {
                //Perform a delete and insert to move the filter to a new group
                context.Filters.Remove(filter);
                // Create new filter
                filter = new Filter
                {
                    Ownerid = OwnerId,
                    Groupid = NewGroup,
                    SortOrder = filterUpdate.Order,
                    Description = filterUpdate.Description,
                    Query = filterUpdate.Query
                };

                context.Filters.Add(filter);
                context.SaveChanges();
            }
            else
            {
                //Update existing filter
                filter.SortOrder = filterUpdate.Order;
                filter.Description = filterUpdate.Description;
                filter.Query = filterUpdate.Query;

                context.SaveChanges();
            }
        }
        else
        {
            // Create new filter
            filter = new Filter
            {
                Ownerid = OwnerId,
                Groupid = GroupId,
                SortOrder = filterUpdate.Order,
                Description = filterUpdate.Description,
                Query = filterUpdate.Query
            };
            context.Filters.Add(filter);
            context.SaveChanges();
        }
    }
    catch (Exception ex)
    {
        return Results.Problem($"Exception:{ex.Message}\nDetails: {ex.InnerException.Message}", statusCode: 500);
    }

    return Results.NoContent();
});

//Called from filters.ts to delete a filter
configGrp.MapDelete("/deletefilter/{OwnerId}/{GroupId:int}/{FilterId:int}", (string OwnerId, int GroupId, int FilterId, [FromServices] BIRLContext context) =>
{
    if (OwnerId == "*")
    {
        return Results.Problem("OwnerId is missing", statusCode: 400);
    }
    try
    {
        var filter = context.Filters.FirstOrDefault(f => f.Ownerid == OwnerId && f.Groupid == GroupId && f.Filterid == FilterId);
        if (filter != null)
        {
            context.Filters.Remove(filter);
            context.SaveChanges();
        }
        else
        {
            return Results.NotFound("Filter not found");
        }
    }
    catch (Exception ex)
    {
        return Results.Problem($"Exception:{ex.Message}\nDetails: {ex.InnerException.Message}");
    }
    return Results.NoContent();
});

//Called from filters.ts to save a group
configGrp.MapPut("/savefiltergroup/{OwnerId}/{GroupId:int}", (string OwnerId, int GroupId, [FromBody] FilterGroupUpdate groupUpdate, [FromServices] BIRLContext context) =>
{
    if (OwnerId == "*")
    {
        return Results.Problem("OwnerId is missing", statusCode: 400);
    }

    try
    {
        var group = context.FilterGroups.FirstOrDefault(g => g.Ownerid == OwnerId && g.Groupid == GroupId);
        if (group != null)
        {
            // Update existing group

            if (GroupId == 1)
            {
                group.GroupName = groupUpdate.GroupName;
            }
            else if (groupUpdate.Order > 1 && !groupUpdate.GroupName.IsEmpty())
            {
                group.SortOrder = groupUpdate.Order;
                group.GroupName = groupUpdate.GroupName;
            }
            else
            {
                return Results.Problem("Group Order must be greater than 1 and Group Name cannot be empty", statusCode: 400);
            }

            context.SaveChanges();
        }
        else if (groupUpdate.Order > 1 && !groupUpdate.GroupName.IsEmpty())
        {
            // Create new group
            group = new FilterGroup
            {
                Ownerid = OwnerId,
                SortOrder = groupUpdate.Order,
                GroupName = groupUpdate.GroupName
            };

            context.FilterGroups.Add(group);
            context.SaveChanges();
        }
        else
        {
            return Results.Problem("Group Order must be greater than 1 and Group Name cannot be empty", statusCode: 400);
        }
    }
    catch (Exception ex)
    {
        return Results.Problem($"Exception:{ex.Message}\nDetails: {ex.InnerException.Message}");
    }
    return Results.NoContent();
});

//Called from filters.ts to obtain the groups to populate a select element
configGrp.MapGet("/getgroups/{OwnerId}", (string OwnerId, [FromServices] BIRLContext context) =>
{
    if (OwnerId == "*")
    {
        return Results.Problem("OwnerId is missing", statusCode: 400);
    }
    try
    {
        var groups = context.FilterGroups.AsNoTracking().OrderBy(g => g.SortOrder).ThenBy(g => g.GroupName).Where(g => g.Ownerid == OwnerId).ToArray();
        return Results.Ok(groups);
    }
    catch (Exception ex)
    {
        return Results.Problem($"Exception:{ex.Message}\nDetails: {ex.InnerException.Message}");
    }
});
#endregion

//app.MapStaticAssets();
app.MapRazorPages();
//.WithStaticAssets();
app.MapControllers();

app.Run();
