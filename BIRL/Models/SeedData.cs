global using System.Linq;

namespace BIRL.Models;

public static class SeedData
{
    const string TemplateOwner = "TEMPLATE";
    const string SortCat = "SORT";
    const string Asc = "ASC";
    const string Desc = "DESC";
    public static async Task Initialize(IServiceProvider serviceProvider)
    {
        using var context = new BIRLContext(serviceProvider.GetRequiredService<DbContextOptions<BIRLContext>>());

        #region BIRLConfig
        //If no template records are present, populate.
        if (!context.Birlconfigs.Any(c => c.Ownerid.Equals("TEMPLATE")))
        {

            context.Birlconfigs.AddRange(
                new Birlconfig
                {
                    Configcategory = "OPTION",
                    ConfigKey = "TOOLTIPS",
                    ConfigValue = "X",
                    Ownerid = TemplateOwner,
                    Sortdir = "NA"
                },
                new Birlconfig
                {
                    Configcategory = SortCat,
                    ConfigKey = "DEFAULT",
                    ConfigValue = "AUTHORNAME, TITLE, FIRSTPUBLISHED",
                    Ownerid = TemplateOwner,
                    Sortdir = Asc
                },
                new Birlconfig
                {
                    Configcategory = SortCat,
                    ConfigKey = "DEFAULT",
                    ConfigValue = string.Empty,
                    Ownerid = TemplateOwner,
                    Sortdir = Desc
                },
                new Birlconfig
                {
                    Configcategory = SortCat,
                    ConfigKey = "BOOKID",
                    ConfigValue = "BOOKID",
                    Ownerid = TemplateOwner,
                    Sortdir = Asc
                },
                new Birlconfig
                {
                    Configcategory = SortCat,
                    ConfigKey = "BOOKID",
                    ConfigValue = "BOOKID desc",
                    Ownerid = TemplateOwner,
                    Sortdir = Desc
                },
                new Birlconfig
                {
                    Configcategory = SortCat,
                    ConfigKey = "TITLE",
                    ConfigValue = "TITLE, AUTHORNAME",
                    Ownerid = TemplateOwner,
                    Sortdir = Asc
                },
                new Birlconfig
                {
                    Configcategory = SortCat,
                    ConfigKey = "TITLE",
                    ConfigValue = "TITLE desc, AUTHORNAME",
                    Ownerid = TemplateOwner,
                    Sortdir = Desc
                },
                new Birlconfig
                {
                    Configcategory = SortCat,
                    ConfigKey = "AUTHOR",
                    ConfigValue = "AUTHORNAME nulls first, TITLE, FIRSTPUBLISHED",
                    Ownerid = TemplateOwner,
                    Sortdir = Asc
                },
                new Birlconfig
                {
                    Configcategory = SortCat,
                    ConfigKey = "AUTHOR",
                    ConfigValue = "AUTHORNAME desc nulls last, TITLE, FIRSTPUBLISHED",
                    Ownerid = TemplateOwner,
                    Sortdir = Desc
                },
                new Birlconfig
                {
                    Configcategory = SortCat,
                    ConfigKey = "GENRE",
                    ConfigValue = "GENRE nulls first, TITLE",
                    Ownerid = TemplateOwner,
                    Sortdir = Asc
                },
                new Birlconfig
                {
                    Configcategory = SortCat,
                    ConfigKey = "GENRE",
                    ConfigValue = "GENRE desc nulls last, TITLE",
                    Ownerid = TemplateOwner,
                    Sortdir = Desc
                },
                new Birlconfig
                {
                    Configcategory = SortCat,
                    ConfigKey = "PUBLISHED",
                    ConfigValue = "FIRSTPUBLISHED desc nulls last, AUTHORNAME, TITLE",
                    Ownerid = TemplateOwner,
                    Sortdir = Asc
                },
                new Birlconfig
                {
                    Configcategory = SortCat,
                    ConfigKey = "PUBLISHED",
                    ConfigValue = "FIRSTPUBLISHED nulls first, AUTHORNAME, TITLE",
                    Ownerid = TemplateOwner,
                    Sortdir = Desc
                },
                new Birlconfig
                {
                    Configcategory = SortCat,
                    ConfigKey = "LISTS",
                    ConfigValue = "NUMLISTS nulls first, AUTHORNAME, TITLE",
                    Ownerid = TemplateOwner,
                    Sortdir = Asc
                },
                new Birlconfig
                {
                    Configcategory = SortCat,
                    ConfigKey = "LISTS",
                    ConfigValue = "NUMLISTS desc nulls last, AUTHORNAME, TITLE",
                    Ownerid = TemplateOwner,
                    Sortdir = Desc
                },
                new Birlconfig
                {
                    Configcategory = SortCat,
                    ConfigKey = "HARDCOVER",
                    ConfigValue = "HARDCOVER desc nulls last, PAPERBACK desc nulls last, KINDLE desc nulls last, NOOK DESC nulls last, AUTHORNAME, ACQUIRED",
                    Ownerid = TemplateOwner,
                    Sortdir = Asc
                },
                new Birlconfig
                {
                    Configcategory = SortCat,
                    ConfigKey = "HARDCOVER",
                    ConfigValue = "HARDCOVER nulls first, PAPERBACK nulls first, KINDLE nulls first, NOOK nulls first, AUTHORNAME, ACQUIRED",
                    Ownerid = TemplateOwner,
                    Sortdir = Desc
                },
                new Birlconfig
                {
                    Configcategory = SortCat,
                    ConfigKey = "PAPERBACK",
                    ConfigValue = "PAPERBACK desc nulls last, AUTHORNAME, TITLE",
                    Ownerid = TemplateOwner,
                    Sortdir = Asc
                },
                new Birlconfig
                {
                    Configcategory = SortCat,
                    ConfigKey = "PAPERBACK",
                    ConfigValue = "PAPERBACK nulls first, AUTHORNAME, TITLE",
                    Ownerid = TemplateOwner,
                    Sortdir = Desc
                },
                new Birlconfig
                {
                    Configcategory = SortCat,
                    ConfigKey = "KINDLE",
                    ConfigValue = "KINDLE desc nulls last, ACQUIRED, AUTHORNAME, TITLE",
                    Ownerid = TemplateOwner,
                    Sortdir = Asc
                },
                new Birlconfig
                {
                    Configcategory = SortCat,
                    ConfigKey = "KINDLE",
                    ConfigValue = "KINDLE nulls first, ACQUIRED, AUTHORNAME, TITLE",
                    Ownerid = TemplateOwner,
                    Sortdir = Desc
                },
                new Birlconfig
                {
                    Configcategory = SortCat,
                    ConfigKey = "NOOK",
                    ConfigValue = "NOOK desc nulls last, ACQUIRED, AUTHORNAME, TITLE",
                    Ownerid = TemplateOwner,
                    Sortdir = Asc
                },
                new Birlconfig
                {
                    Configcategory = SortCat,
                    ConfigKey = "NOOK",
                    ConfigValue = "NOOK nulls first, ACQUIRED, AUTHORNAME, TITLE",
                    Ownerid = TemplateOwner,
                    Sortdir = Desc
                },
                new Birlconfig
                {
                    Configcategory = SortCat,
                    ConfigKey = "ACQUIRED",
                    ConfigValue = "ACQUIRED, AUTHORNAME, TITLE",
                    Ownerid = TemplateOwner,
                    Sortdir = Asc
                },
                new Birlconfig
                {
                    Configcategory = SortCat,
                    ConfigKey = "ACQUIRED",
                    ConfigValue = "ACQUIRED desc nulls last, AUTHORNAME, TITLE",
                    Ownerid = TemplateOwner,
                    Sortdir = Desc
                },
                new Birlconfig
                {
                    Configcategory = SortCat,
                    ConfigKey = "READ",
                    ConfigValue = "READ, TITLE",
                    Ownerid = TemplateOwner,
                    Sortdir = Asc
                },
                new Birlconfig
                {
                    Configcategory = SortCat,
                    ConfigKey = "READ",
                    ConfigValue = "READ desc nulls last, AUTHORNAME, TITLE",
                    Ownerid = TemplateOwner,
                    Sortdir = Desc
                }
              );
        }
        #endregion

        #region Lists
        //If no template records are present, populate.
        if (!context.Lists.Any(l => l.Ownerid.Equals("TEMPLATE")))
        {
            context.Lists.AddRange(
                new List
                {
                    Listname = "ABRL",
                    Description = "Amazon's 100 Books to Read in a Lifetime",
                    Listurl = @"https://www.listchallenges.com/print-list/7423",
                    Ownerid = TemplateOwner
                },
                new List
                {
                    Listname = "B4UDIE",
                    Description = "1001 Books to Read Before You Die",
                    Listurl = @"http://www.goodreads.com/shelf/show/1001-books-to-read-before-you-die",
                    Ownerid = TemplateOwner
                },
                new List
                {
                    Listname = "BAN",
                    Description = "BN Published",
                    Listurl = null,
                    Ownerid = TemplateOwner
                },
                new List
                {
                    Listname = "BBC",
                    Description = "British Broadcasting Company The Big Read",
                    Listurl = @"http://www.bbc.com/culture/tags/books",
                    Ownerid = TemplateOwner
                },
                new List
                {
                    Listname = "BGB",
                    Description = "Book of Great Books",
                    Listurl = @"http://www.goodreads.com/book/show/1010658.The_Book_of_Great_Books",
                    Ownerid = TemplateOwner
                },
                new List
                {
                    Listname = "BMM",
                    Description = "BookMarks Magazine",
                    Listurl = @"http://www.bookmarksmagazine.com",
                    Ownerid = TemplateOwner
                },
                new List
                {
                    Listname = "BN",
                    Description = "Barnes & Noble Essential Reading",
                    Listurl = @"http://www.goodreads.com/list/show/9055.Barnes_and_Noble_Library_of_Essential_Reading_Series",
                    Ownerid = TemplateOwner
                },
                new List
                {
                    Listname = "BOTC",
                    Description = "The Books of the Century: 1900-1999",
                    Listurl = @"https://www.ocf.berkeley.edu/~immer/booksall",
                    Ownerid = TemplateOwner
                },
                new List
                {
                    Listname = "BTCTW",
                    Description = "Books that Changed the World",
                    Listurl = @"https://www.listchallenges.com/50-books-that-changed-the-world",
                    Ownerid = TemplateOwner
                },
                new List
                {
                    Listname = "ELP",
                    Description = "Everyman's Library Published (EML copy)",
                    Listurl = @"http://www.randomhouse.com/knopf/classics/",
                    Ownerid = TemplateOwner
                },
                new List
                {
                    Listname = "EML",
                    Description = "Everyman's Library",
                    Listurl = @"http://www.randomhouse.com/knopf/classics/",
                    Ownerid = TemplateOwner
                },
                new List
                {
                    Listname = "HC",
                    Description = "Harvard Classics",
                    Listurl = @"https://en.wikipedia.org/wiki/Harvard_Classics",
                    Ownerid = TemplateOwner
                },
                new List
                {
                    Listname = "HPB",
                    Description = "Half Price Books",
                    Listurl = @"https://www.hpb.com/home",
                    Ownerid = TemplateOwner
                },
                new List
                {
                    Listname = "LJMI",
                    Description = "Library Journal's Most Influential Fiction of the 20th Century",
                    Listurl = @"https://www.sldirectory.com/libsf/booksf/hundredbest.html",
                    Ownerid = TemplateOwner
                },
                new List
                {
                    Listname = "LOA",
                    Description = "Library of America",
                    Listurl = @"https://loa.org/books",
                    Ownerid = TemplateOwner
                },
                new List
                {
                    Listname = "LOF",
                    Description = "Lifetime of Fiction",
                    Listurl = null,
                    Ownerid = TemplateOwner
                },
                new List
                {
                    Listname = "MBP",
                    Description = "Man Booker Prize",
                    Listurl = @"http://themanbookerprize.com/",
                    Ownerid = TemplateOwner
                },
                new List
                {
                    Listname = "MLB",
                    Description = "Modern Library Board's List",
                    Listurl = @"http://www.modernlibrary.com/top-100/100-best-novels/",
                    Ownerid = TemplateOwner
                },
                new List
                {
                    Listname = "MLBNiE",
                    Description = "Modern Library: The 200 Best Novels in English Since 1950",
                    Listurl = null,
                    Ownerid = TemplateOwner
                },
                new List
                {
                    Listname = "MLNB",
                    Description = "Modern Library NonFiction Board's List",
                    Listurl = @"https://www.librarything.com/bookaward/The+Modern+Library%27s+100+Best+Nonfiction%3A+The+Board%27s+List",
                    Ownerid = TemplateOwner
                },
                new List
                {
                    Listname = "MLNR",
                    Description = "Modern Library NonFiction Reader's List",
                    Listurl = @"https://www.librarything.com/bookaward/The+Modern+Library%27s+100+Best+Nonfiction%3A+The+Reader%27s+List",
                    Ownerid = TemplateOwner
                },
                new List
                {
                    Listname = "MLP",
                    Description = "Modern Library Published",
                    Listurl = null,
                    Ownerid = TemplateOwner
                },
                new List
                {
                    Listname = "MLR",
                    Description = "Modern Library Readers' List",
                    Listurl = @"http://www.goodreads.com/list/show/9366.Modern_Library_100_Best_Novels_The_Readers_List",
                    Ownerid = TemplateOwner
                },
                new List
                {
                    Listname = "NBA",
                    Description = "National Book Award",
                    Listurl = @"http://www.nationalbook.org/",
                    Ownerid = TemplateOwner
                },
                new List
                {
                    Listname = "NM",
                    Description = "Newbery Medal",
                    Listurl = @"http://www.ala.org/alsc/awardsgrants/bookmedia/newberymedal/newberywinners/medalwinners",
                    Ownerid = TemplateOwner
                },
                new List
                {
                    Listname = "NP",
                    Description = "Nobel Prize",
                    Listurl = @"https://www.goodreads.com/shelf/show/nobel-prize",
                    Ownerid = TemplateOwner
                },
                new List
                {
                    Listname = "NPR",
                    Description = "NPR Favorites",
                    Listurl = null,
                    Ownerid = TemplateOwner
                },
                new List
                {
                    Listname = "NRBN",
                    Description = "National Review's The 100 Best Non-Fiction Books of the Century",
                    Listurl = @"https://www.nationalreview.com/1999/05/non-fiction-100/",
                    Ownerid = TemplateOwner
                },
                new List
                {
                    Listname = "NYT",
                    Description = "New York Times Notable Books",
                    Listurl = @"https://www.nytimes.com/interactive/2019/books/notable-books.html",
                    Ownerid = TemplateOwner
                },
                new List
                {
                    Listname = "OBCL",
                    Description = "Oprah's Book Club List",
                    Listurl = @"https://static.oprah.com/images/o2/201608/201608-obc-complete-list-01a.pdf",
                    Ownerid = TemplateOwner
                },
                new List
                {
                    Listname = "OLCB",
                    Description = "100 Life-Changing Books",
                    Listurl = @"https://thegreatestbooks.org/lists/142",
                    Ownerid = TemplateOwner
                },
                new List
                {
                    Listname = "ONETH",
                    Description = "1000 Novels Everyone Must Read",
                    Listurl = @"https://www.theguardian.com/books/2009/jan/23/bestbooks-fiction",
                    Ownerid = TemplateOwner
                },
                new List
                {
                    Listname = "PP",
                    Description = "Pulitzer Prize",
                    Listurl = @"http://www.pulitzer.org/prize-winners-categories",
                    Ownerid = TemplateOwner
                },
                new List
                {
                    Listname = "RPH",
                    Description = "Radcliff Publishing House List",
                    Listurl = @"http://www.modernlibrary.com/top-100/radcliffes-rival-100-best-novels-list/",
                    Ownerid = TemplateOwner
                },
                new List
                {
                    Listname = "TG",
                    Description = "The Guardian (Best novels in English)",
                    Listurl = @"http://www.goodreads.com/list/tag/guardian",
                    Ownerid = TemplateOwner
                },
                new List
                {
                    Listname = "TGAR",
                    Description = "The Great American Read",
                    Listurl = @"http://www.pbs.org/the-great-american-read/home/",
                    Ownerid = TemplateOwner
                },
                new List
                {
                    Listname = "WOB",
                    Description = "Waterstone's 100 Books",
                    Listurl = @"https://www.bookadvice.co/waterstones-books-of-the-century.html",
                    Ownerid = TemplateOwner
                }
                );
        }
        #endregion

        #region Genres
        //If no template records are present, populate.
        if (!context.Genres.Any(g => g.Ownerid.Equals("TEMPLATE")))
        {

            context.Genres.AddRange(
            new Genre
            {
                Genrename = "Anthology",
                Ownerid = TemplateOwner
            },
            new Genre
            {
                Genrename = "Anthropology",
                Ownerid = TemplateOwner
            },
            new Genre
            {
                Genrename = "Art History",
                Ownerid = TemplateOwner
            },
            new Genre
            {
                Genrename = "Autobiography",
                Ownerid = TemplateOwner
            },
            new Genre
            {
                Genrename = "Biography",
                Ownerid = TemplateOwner
            },
            new Genre
            {
                Genrename = "Biology",
                Ownerid = TemplateOwner
            },
            new Genre
            {
                Genrename = "Business",
                Ownerid = TemplateOwner
            },
            new Genre
            {
                Genrename = "Children's Fiction",
                Ownerid = TemplateOwner
            },
            new Genre
            {
                Genrename = "Classic",
                Ownerid = TemplateOwner
            },
            new Genre
            {
                Genrename = "Comedy",
                Ownerid = TemplateOwner
            },
            new Genre
            {
                Genrename = "Cooking",
                Ownerid = TemplateOwner
            },
            new Genre
            {
                Genrename = "Crime",
                Ownerid = TemplateOwner
            },
            new Genre
            {
                Genrename = "Culture",
                Ownerid = TemplateOwner
            },
            new Genre
            {
                Genrename = "Drama",
                Ownerid = TemplateOwner
            },
            new Genre
            {
                Genrename = "Economics",
                Ownerid = TemplateOwner
            },
            new Genre
            {
                Genrename = "Education",
                Ownerid = TemplateOwner
            },
            new Genre
            {
                Genrename = "Environment",
                Ownerid = TemplateOwner
            },
            new Genre
            {
                Genrename = "Essays",
                Ownerid = TemplateOwner
            },
            new Genre
            {
                Genrename = "Fable",
                Ownerid = TemplateOwner
            },
            new Genre
            {
                Genrename = "Fairy Tale",
                Ownerid = TemplateOwner
            },
            new Genre
            {
                Genrename = "Fantasy",
                Ownerid = TemplateOwner
            },
            new Genre
            {
                Genrename = "Fiction",
                Ownerid = TemplateOwner
            },
            new Genre
            {
                Genrename = "Finance",
                Ownerid = TemplateOwner
            },
            new Genre
            {
                Genrename = "Folklore",
                Ownerid = TemplateOwner
            },
            new Genre
            {
                Genrename = "Geography",
                Ownerid = TemplateOwner
            },
            new Genre
            {
                Genrename = "Health",
                Ownerid = TemplateOwner
            },
            new Genre
            {
                Genrename = "History",
                Ownerid = TemplateOwner
            },
            new Genre
            {
                Genrename = "Horror",
                Ownerid = TemplateOwner
            },
            new Genre
            {
                Genrename = "Humor",
                Ownerid = TemplateOwner
            },
            new Genre
            {
                Genrename = "Legal",
                Ownerid = TemplateOwner
            },
            new Genre
            {
                Genrename = "Letters",
                Ownerid = TemplateOwner
            },
            new Genre
            {
                Genrename = "Literature",
                Ownerid = TemplateOwner
            },
            new Genre
            {
                Genrename = "Mathematics",
                Ownerid = TemplateOwner
            },
            new Genre
            {
                Genrename = "Memoir",
                Ownerid = TemplateOwner
            },
            new Genre
            {
                Genrename = "Mystery",
                Ownerid = TemplateOwner
            },
            new Genre
            {
                Genrename = "Mythology",
                Ownerid = TemplateOwner
            },
            new Genre
            {
                Genrename = "Nonfiction",
                Ownerid = TemplateOwner
            },
            new Genre
            {
                Genrename = "Novella",
                Ownerid = TemplateOwner
            },
            new Genre
            {
                Genrename = "Philosophy",
                Ownerid = TemplateOwner
            },
            new Genre
            {
                Genrename = "Physics",
                Ownerid = TemplateOwner
            },
            new Genre
            {
                Genrename = "Poetry",
                Ownerid = TemplateOwner
            },
            new Genre
            {
                Genrename = "Political Science",
                Ownerid = TemplateOwner
            },
            new Genre
            {
                Genrename = "Politics",
                Ownerid = TemplateOwner
            },
            new Genre
            {
                Genrename = "Psychology",
                Ownerid = TemplateOwner
            },
            new Genre
            {
                Genrename = "Recreation",
                Ownerid = TemplateOwner
            },
            new Genre
            {
                Genrename = "Reference",
                Ownerid = TemplateOwner
            },
            new Genre
            {
                Genrename = "Religion",
                Ownerid = TemplateOwner
            },
            new Genre
            {
                Genrename = "Romance",
                Ownerid = TemplateOwner
            },
            new Genre
            {
                Genrename = "Satire",
                Ownerid = TemplateOwner
            },
            new Genre
            {
                Genrename = "Science",
                Ownerid = TemplateOwner
            },
            new Genre
            {
                Genrename = "Science Fiction",
                Ownerid = TemplateOwner
            },
            new Genre
            {
                Genrename = "Self Help",
                Ownerid = TemplateOwner
            },
            new Genre
            {
                Genrename = "Short Story",
                Ownerid = TemplateOwner
            },
            new Genre
            {
                Genrename = "Social Science",
                Ownerid = TemplateOwner
            },
            new Genre
            {
                Genrename = "Sociology",
                Ownerid = TemplateOwner
            },
            new Genre
            {
                Genrename = "Spiritual",
                Ownerid = TemplateOwner
            },
            new Genre
            {
                Genrename = "Sports",
                Ownerid = TemplateOwner
            },
            new Genre
            {
                Genrename = "Technology",
                Ownerid = TemplateOwner
            },
            new Genre
            {
                Genrename = "Theology",
                Ownerid = TemplateOwner
            },
            new Genre
            {
                Genrename = "Thriller",
                Ownerid = TemplateOwner
            },
            new Genre
            {
                Genrename = "Tragedy",
                Ownerid = TemplateOwner
            },
            new Genre
            {
                Genrename = "Travel",
                Ownerid = TemplateOwner
            },
            new Genre
            {
                Genrename = "Western",
                Ownerid = TemplateOwner
            },
            new Genre
            {
                Genrename = "Young Adult",
                Ownerid = TemplateOwner
            }
            );
        }
        #endregion

        await context.SaveChangesAsync();
    }
}
