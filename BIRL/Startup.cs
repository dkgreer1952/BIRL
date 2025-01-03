global using BIRL.Models;
global using Microsoft.EntityFrameworkCore;
using BIRL.Pages.Authors;
using BIRL.Pages.Booklists;
using BIRL.Pages.Books;
using BIRL.Pages.Genres;
using System.Text.Json;

// Site security references to investigate
// https://stackoverflow.com/questions/48113243/asp-net-core-authorize-ad-groups-through-web-config
// https://devscopeninjas.azurewebsites.net/2019/03/15/asp-net-core-2-2-authorization/
// https://forums.asp.net/t/2152453.aspx?Using+AD+groups+to+authorise+access+to+pages+using+IIS+Windows+Authentication+ASP+NET+Core+2+1
// https://ricardodsanchez.com/2013/05/24/how-to-use-active-directory-groups-to-restrict-access-to-controller-actions-in-asp-net-mvc-and-make-your-application-even-more-secure/

namespace BIRL;

public class BIRL_Authentication
{
    public int LoginExpireMins { get; set; }
    public int LockoutTimeSpanMins { get; set; }
    public int MaxFailedAttempts { get; set; }
    public bool RequireDigit { get; set; }
    public bool RequireLowercase { get; set; }
    public bool RequireNonAlphanumeric { get; set; }
    public bool RequireUppercase { get; set; }
    public int RequiredLength { get; set; }
}

public class BIRL_Google
{
    public string ApplicationName { get; set; }
    public string APIKey { get; set; }
}
public class AppSettings
{
    public string Environment { get; set; }
    public string Version { get; set; }
    public int DataOwnerExpiration { get; set; }
    public int BannerExpiration { get; set; }
    public BIRL_Authentication Authentication { get; set; }
    public BIRL_Google Google { get; set; }
    public int SessionCacheTimeoutMins { get; set; }
}

public class BIRLItem
{
    public int Id { get; set; }
    public string OwnerId { get; set; }
}

public class Startup(IConfiguration configuration)
{
    public IConfiguration Configuration { get; } = configuration;

    // This method gets called by the runtime. Use this method to add services to the container.
    public void ConfigureServices(IServiceCollection services)
    {
        var connectionString = Configuration.GetConnectionString("BIRLContext");

        services.AddDbContext<BIRLContext>(options =>
            options.UseOracle(connectionString,
            b => b.UseOracleSQLCompatibility(OracleSQLCompatibility.DatabaseVersion21)
            )
        );

        services.AddDbContext<LogContext>(options =>
            options.UseOracle(connectionString,
            b => b.UseOracleSQLCompatibility(OracleSQLCompatibility.DatabaseVersion21)
            )
        );

        services.AddLogging(options =>
            options.ClearProviders().AddDBLogger(options =>
                options.ConnectionString = connectionString
        ));

        var appSettings = Configuration.GetSection("AppSettings").Get<AppSettings>();

        services.AddSingleton<IBookService>(o =>
            new BookService(appSettings.Google.ApplicationName, appSettings.Google.APIKey));

        services.AddScoped<IOptionsValues, OptionsValues>();

        //services.AddMvc().AddSessionStateTempDataProvider();
        //services.AddSession(options =>
        //    options.IdleTimeout = TimeSpan.FromMinutes(appSettings.SessionCacheTimeoutMins)
        //);

#if DEBUG
        services.AddDatabaseDeveloperPageExceptionFilter();
#else
        // The default HSTS value is 30 days. See https://aka.ms/aspnetcore-hsts.
        services.AddHsts(options =>
        {
            options.Preload = true;
            options.IncludeSubDomains = true;
            options.MaxAge = TimeSpan.FromDays(730);
        }
       );
#endif

        services.AddRazorPages();

    }

    // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        if (env.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
            app.UseMigrationsEndPoint();
        }
        else
        {
            app.UseExceptionHandler("/errors/error");

            app.UseHsts();
        }

        app.UseHttpsRedirection();
        app.UseStaticFiles();
        app.UseStatusCodePagesWithReExecute("/errors/{0}");
        app.UseRouting();

        app.UseAuthentication();
        app.UseAuthorization();
        //app.UseSession();

        app.UseEndpoints(endpoints =>
        {
            //Called from _BaseBooksPageScriptsPartial during Author assignment
            endpoints.MapPost("/api/books/addauthor", ([FromBody] BaseBooksPageModel.JsonAssignedAuthors model, BIRLContext context) =>
            {
                string jsonAssignedAuthors = string.Empty;

                var AssignedAuthors = string.IsNullOrEmpty(model.jsonAssignedAuthors) ? [] : JsonSerializer.Deserialize<List<Authors>>(model.jsonAssignedAuthors);

                if (context.Authors.Find(model.id, model.DataOwner) is Author theAuthor)
                {
                    AssignedAuthors.Add(new() { Id = theAuthor.Authorid, Name = theAuthor.Authorname, OwnerId = theAuthor.Ownerid });

                    AssignedAuthors.Sort((a, b) => a.Name.CompareTo(b.Name));

                    jsonAssignedAuthors = JsonSerializer.Serialize(AssignedAuthors);
                }

                return Results.Ok(jsonAssignedAuthors);
            });

            //Called from _BaseBooksPageScriptsPartial during Author unassignment
            endpoints.MapPost("/api/books/removeauthor", ([FromBody] BaseBooksPageModel.JsonAssignedAuthors model) =>
            {
                string jsonAssignedAuthors = string.Empty;

                var AssignedAuthors = string.IsNullOrEmpty(model.jsonAssignedAuthors) ? [] : JsonSerializer.Deserialize<List<Authors>>(model.jsonAssignedAuthors);

                AssignedAuthors.Remove(AssignedAuthors.Find(a => a.Id.Equals(model.id)));

                jsonAssignedAuthors = JsonSerializer.Serialize(AssignedAuthors);

                return Results.Ok(jsonAssignedAuthors);
            });

            //Called from _BaseBooksPageScriptsPartial during Author refresh
            endpoints.MapPost("/api/books/refreshauthors", ([FromBody] BaseBooksPageModel.JsonAssignedAuthors model, BIRLContext context) =>
            {
                string jsonAssignedAuthors = string.Empty;

                var AssignedAuthors = string.IsNullOrEmpty(model.jsonAssignedAuthors) ? [] : JsonSerializer.Deserialize<List<Authors>>(model.jsonAssignedAuthors);

                for (int i = 0; i < AssignedAuthors.Count; i++)
                {
                    if (context.Authors.Find(AssignedAuthors[i].Id, AssignedAuthors[i].OwnerId) is Author refAuthor)
                    {
                        AssignedAuthors[i].Name = refAuthor.Authorname;
                    }
                    else
                    {
                        AssignedAuthors.RemoveAt(i);
                    }
                }

                jsonAssignedAuthors = JsonSerializer.Serialize(AssignedAuthors);

                return Results.Ok(jsonAssignedAuthors);
            });

            //Called from _BaseBooksPageScriptsPartial to get last name of first author
            endpoints.MapPost("/api/books/authorlastname", ([FromBody] BaseBooksPageModel.JsonAssignedAuthors model) =>
            {
                string lastName = string.Empty;
                var AssignedAuthors = string.IsNullOrEmpty(model.jsonAssignedAuthors) ? [] : JsonSerializer.Deserialize<List<Authors>>(model.jsonAssignedAuthors);

                if (AssignedAuthors is not null && AssignedAuthors.Count > 0)
                {
                    int comma = AssignedAuthors[0].Name.IndexOf(',');
                    lastName = comma != -1 ? AssignedAuthors[0].Name[..comma] : AssignedAuthors[0].Name;
                }

                return Results.Text(lastName);
            });

            //Called from _BaseBooksPageScriptsPartial during List assignment
            endpoints.MapPost("/api/books/addlist", ([FromBody] BaseBooksPageModel.JsonAssignedLists model, BIRLContext context) =>
            {
                string jsonAssignedLists = string.Empty;

                var AssignedLists = string.IsNullOrEmpty(model.jsonAssignedLists) ? [] : JsonSerializer.Deserialize<List<Booklist>>(model.jsonAssignedLists);

                if (context.Lists.Find(model.id, model.DataOwner) is List theList)
                {
                    AssignedLists.Add(new(theList, null, true, true));

                    AssignedLists.Sort((a, b) => a.ListName.CompareTo(b.ListName));

                    jsonAssignedLists = JsonSerializer.Serialize(AssignedLists);
                }

                return Results.Ok(jsonAssignedLists);
            });

            //Called from _BaseBooksPageScriptsPartial during List unassignment
            endpoints.MapPost("/api/books/removelist", ([FromBody] BaseBooksPageModel.JsonAssignedLists model) =>
            {
                string jsonAssignedLists = string.Empty;

                var AssignedLists = string.IsNullOrEmpty(model.jsonAssignedLists) ? [] : JsonSerializer.Deserialize<List<Booklist>>(model.jsonAssignedLists);

                AssignedLists.Remove(AssignedLists.Find(l => l.Listid.Equals(model.id)));

                jsonAssignedLists = JsonSerializer.Serialize(AssignedLists);

                return Results.Ok(jsonAssignedLists);
            });

            //Called from _BaseBooksPageScriptsPartial during List rank change
            endpoints.MapPost("/api/books/rankchanged", ([FromBody] BaseBooksPageModel.JsonAssignedLists model) =>
            {
                string jsonAssignedLists = string.Empty;

                var AssignedLists = string.IsNullOrEmpty(model.jsonAssignedLists) ? [] : JsonSerializer.Deserialize<List<Booklist>>(model.jsonAssignedLists);

                if (AssignedLists.Find(l => l.Listid == model.id) is Booklist theList)
                {
                    theList.Rank = model.rank == 0 ? null : model.rank;
                    theList.FocusMe = false;
                    jsonAssignedLists = JsonSerializer.Serialize(AssignedLists);
                }

                return Results.Ok(jsonAssignedLists);
            });

            //Called from _BaseBooksPageScriptsPartial during Lists refresh
            endpoints.MapPost("/api/books/refreshlists", ([FromBody] BaseBooksPageModel.JsonAssignedLists model, BIRLContext context) =>
            {
                string jsonAssignedLists = string.Empty;

                var AssignedLists = string.IsNullOrEmpty(model.jsonAssignedLists) ? [] : JsonSerializer.Deserialize<List<Booklist>>(model.jsonAssignedLists);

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

                jsonAssignedLists = JsonSerializer.Serialize(AssignedLists);

                return Results.Ok(jsonAssignedLists);
            });

            //Called from _BaseBooksPageScriptsPartial during Genre assignment
            endpoints.MapPost("/api/books/addgenre", ([FromBody] BaseBooksPageModel.JsonAssignedGenres model, BIRLContext context) =>
            {
                string jsonAssignedGenres = string.Empty;

                var AssignedGenres = string.IsNullOrEmpty(model.jsonAssignedGenres) ? [] : JsonSerializer.Deserialize<List<Genre>>(model.jsonAssignedGenres);

                if (context.Genres.Find(model.id, model.DataOwner) is Genre theGenre)
                {
                    AssignedGenres.Add(theGenre);

                    AssignedGenres.Sort((a, b) => a.Genrename.CompareTo(b.Genrename));

                    jsonAssignedGenres = JsonSerializer.Serialize(AssignedGenres);
                }

                return Results.Ok(jsonAssignedGenres);
            });

            //Called from _BaseBooksPageScriptsPartial during Genre unassignment
            endpoints.MapPost("/api/books/removegenre", ([FromBody] BaseBooksPageModel.JsonAssignedGenres model) =>
            {
                string jsonAssignedGenres = string.Empty;

                var AssignedGenres = string.IsNullOrEmpty(model.jsonAssignedGenres) ? [] : JsonSerializer.Deserialize<List<Genre>>(model.jsonAssignedGenres);

                AssignedGenres.Remove(AssignedGenres.Find(g => g.Genreid.Equals(model.id)));

                jsonAssignedGenres = JsonSerializer.Serialize(AssignedGenres);

                return Results.Ok(jsonAssignedGenres);
            });

            //Called from _BaseBooksPageScriptsPartial during Genre refresh
            endpoints.MapPost("/api/books/refreshgenres", ([FromBody] BaseBooksPageModel.JsonAssignedGenres model, BIRLContext context) =>
            {
                string jsonAssignedGenres = string.Empty;

                var AssignedGenres = string.IsNullOrEmpty(model.jsonAssignedGenres) ? [] : JsonSerializer.Deserialize<List<Genre>>(model.jsonAssignedGenres);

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

                jsonAssignedGenres = JsonSerializer.Serialize(AssignedGenres);

                return Results.Ok(jsonAssignedGenres);
            });

            //Called from Authors/Index.cshtml to update the number of books for each author
            endpoints.MapPost("/api/authors/updatebooks", ([FromBody] JsonAuthorBooks model, BIRLContext context) =>
            {
                JsonAuthorBooks jsonAuthorsBooks = null;

                if (model is not null)
                {
                    jsonAuthorsBooks = new()
                    {
                        AuthorId = model.AuthorId,
                        Ownerid = model.Ownerid,
                        NumBooks = context.Booksauthorslinks.Where(a => a.Ownerid == model.Ownerid && a.Authorid == model.AuthorId).Count()
                    };

                }

                return Results.Ok(JsonSerializer.Serialize(jsonAuthorsBooks));
            });

            //Called from Booklists/Index.cshtml to update the number of books for each list
            endpoints.MapPost("/api/lists/updatebooks", ([FromBody] JsonListBooks model, BIRLContext context) =>
            {
                JsonListBooks jsonListsBooks = null;

                if (model is not null)
                {
                    jsonListsBooks = new()
                    {
                        ListId = model.ListId,
                        Ownerid = model.Ownerid,
                        NumBooks = context.Bookslistslinks.Where(l => l.Ownerid == model.Ownerid && l.Listid == model.ListId).Count()
                    };
                }

                return Results.Ok(JsonSerializer.Serialize(jsonListsBooks));
            });

            //Called from Genres/Index.cshtml to update the number of books for each genre
            endpoints.MapPost("/api/genres/updatebooks", ([FromBody] JsonGenreBooks model, BIRLContext context) =>
            {
                JsonGenreBooks jsonGenresBooks = null;

                if (model != null)
                {
                    jsonGenresBooks = new()
                    {
                        GenreId = model.GenreId,
                        Ownerid = model.Ownerid,
                        NumBooks = context.Booksgenrelinks.Where(g => g.Ownerid == model.Ownerid && g.Genreid == model.GenreId).Count()
                    };
                }

                return Results.Ok(JsonSerializer.Serialize(jsonGenresBooks));
            });

            //Called from Books/Index.cshtml to get name of the author
            endpoints.MapPost("/api/books/authorname", ([FromBody] BIRLItem model, BIRLContext context) =>
            {
                var author = context.Authors.Find(model.Id, model.OwnerId);

                return Results.Text(author?.Authorname);
            });

            //Called from Books/Index.cshtml to get name of genre
            endpoints.MapPost("/api/books/genrename", ([FromBody] BIRLItem model, BIRLContext context) =>
            {
                var genre = context.Genres.Find(model.Id, model.OwnerId);

                return Results.Text(genre?.Genrename);
            });

            //Not presently needed
            //endpoints.MapPost("/api/options/banner", (IOptionsValues options) =>
            //{
            //    string banner = options.Banner;
            //    banner ??= "None";

            //    return Results.Text(banner);
            //});

            endpoints.MapRazorPages();
        });
    }
}
