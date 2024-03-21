global using BIRL.Models;
global using Microsoft.EntityFrameworkCore;
using BIRL_Lib;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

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

public class Startup(IConfiguration configuration)
{
    public IConfiguration Configuration { get; } = configuration;

    // This method gets called by the runtime. Use this method to add services to the container.
    public void ConfigureServices(IServiceCollection services)
    {
        services.AddDbContext<BIRLContext>(options =>
            options.UseOracle(Configuration.GetConnectionString("BIRLContext"))
        );

        var appSettings = Configuration.GetSection("AppSettings").Get<AppSettings>();

        services.AddSingleton<IBookService>(o =>
            new BookService(appSettings.Google.ApplicationName, appSettings.Google.APIKey));

        //Giive the OptionsValues service its own database context to avoid concurrency issues

        DbContextOptionsBuilder<BIRLContext> options = new();

        options.UseOracle(Configuration.GetConnectionString("BIRLContext"));

        BIRLContext ctx = new(options.Options);

        services.AddSingleton<IOptionsValues>(o =>
        new OptionsValues(ctx));

        services.AddMvc().AddSessionStateTempDataProvider();
        services.AddSession(options =>
            options.IdleTimeout = TimeSpan.FromMinutes(appSettings.SessionCacheTimeoutMins)
        );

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
            app.UseExceptionHandler("/errors/ServerException");

            app.UseHsts();
        }

        app.UseHttpsRedirection();
        app.UseStaticFiles();
        app.UseSession();
        app.UseStatusCodePagesWithReExecute("/errors/{0}");
        app.UseRouting();

        app.UseAuthentication();
        app.UseAuthorization();

        app.UseEndpoints(endpoints =>
        {
            endpoints.MapRazorPages();
        });
    }
}
