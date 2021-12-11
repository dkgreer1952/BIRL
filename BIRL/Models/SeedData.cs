using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BIRL.Models
{
    public static class SeedData
    {
        const string TemplateOwner = "TEMPLATE";
        const string SortCat = "SORT";
        const string Asc = "ASC";
        const string Desc = "DESC";
        public static async Task Initialize(IServiceProvider serviceProvider)
        {
            using var context = new BIRLContext(serviceProvider.GetRequiredService<DbContextOptions<BIRLContext>>());

            //If template records are already present, abort.
            if (context.Birlconfig.Any(c => c.Ownerid.Equals("TEMPLATE")))
            {
                return;
            }

            #region BIRLConfig
            context.Birlconfig.AddRange(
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
                    ConfigValue = "AUTHOR, TITLE, FIRSTPUBLISHED",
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
                    ConfigValue = "TITLE, AUTHOR",
                    Ownerid = TemplateOwner,
                    Sortdir = Asc
                },
                new Birlconfig
                {
                    Configcategory = SortCat,
                    ConfigKey = "TITLE",
                    ConfigValue = "TITLE desc, AUTHOR",
                    Ownerid = TemplateOwner,
                    Sortdir = Desc
                },
                new Birlconfig
                {
                    Configcategory = SortCat,
                    ConfigKey = "AUTHOR",
                    ConfigValue = "AUTHOR nulls first, TITLE, FIRSTPUBLISHED",
                    Ownerid = TemplateOwner,
                    Sortdir = Asc
                },
                new Birlconfig
                {
                    Configcategory = SortCat,
                    ConfigKey = "AUTHOR",
                    ConfigValue = "AUTHOR desc nulls last, TITLE, FIRSTPUBLISHED",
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
                    ConfigValue = "FIRSTPUBLISHED desc nulls last, AUTHOR, TITLE",
                    Ownerid = TemplateOwner,
                    Sortdir = Asc
                },
                new Birlconfig
                {
                    Configcategory = SortCat,
                    ConfigKey = "PUBLISHED",
                    ConfigValue = "FIRSTPUBLISHED nulls first, AUTHOR, TITLE",
                    Ownerid = TemplateOwner,
                    Sortdir = Desc
                },
                new Birlconfig
                {
                    Configcategory = SortCat,
                    ConfigKey = "HARDCOVER",
                    ConfigValue = "HARDCOVER desc nulls last, PAPERBACK desc nulls last, KINDLE desc nulls last, NOOK DESC nulls last, AUTHOR, ACQUIRED",
                    Ownerid = TemplateOwner,
                    Sortdir = Asc
                },
                new Birlconfig
                {
                    Configcategory = SortCat,
                    ConfigKey = "HARDCOVER",
                    ConfigValue = "HARDCOVER nulls first, PAPERBACK nulls first, KINDLE nulls first, NOOK nulls first, AUTHOR, ACQUIRED",
                    Ownerid = TemplateOwner,
                    Sortdir = Desc
                },
                new Birlconfig
                {
                    Configcategory = SortCat,
                    ConfigKey = "PAPERBACK",
                    ConfigValue = "PAPERBACK desc nulls last, AUTHOR, TITLE",
                    Ownerid = TemplateOwner,
                    Sortdir = Asc
                },
                new Birlconfig
                {
                    Configcategory = SortCat,
                    ConfigKey = "PAPERBACK",
                    ConfigValue = "PAPERBACK nulls first, AUTHOR, TITLE",
                    Ownerid = TemplateOwner,
                    Sortdir = Desc
                },
                new Birlconfig
                {
                    Configcategory = SortCat,
                    ConfigKey = "KINDLE",
                    ConfigValue = "KINDLE desc nulls last, ACQUIRED, AUTHOR, TITLE",
                    Ownerid = TemplateOwner,
                    Sortdir = Asc
                },
                new Birlconfig
                {
                    Configcategory = SortCat,
                    ConfigKey = "KINDLE",
                    ConfigValue = "KINDLE nulls first, ACQUIRED, AUTHOR, TITLE",
                    Ownerid = TemplateOwner,
                    Sortdir = Desc
                },
                new Birlconfig
                {
                    Configcategory = SortCat,
                    ConfigKey = "NOOK",
                    ConfigValue = "NOOK desc nulls last, ACQUIRED, AUTHOR, TITLE",
                    Ownerid = TemplateOwner,
                    Sortdir = Asc
                },
                new Birlconfig
                {
                    Configcategory = SortCat,
                    ConfigKey = "NOOK",
                    ConfigValue = "NOOK nulls first, ACQUIRED, AUTHOR, TITLE",
                    Ownerid = TemplateOwner,
                    Sortdir = Desc
                },
                new Birlconfig
                {
                    Configcategory = SortCat,
                    ConfigKey = "ACQUIRED",
                    ConfigValue = "ACQUIRED, AUTHOR, TITLE",
                    Ownerid = TemplateOwner,
                    Sortdir = Asc
                },
                new Birlconfig
                {
                    Configcategory = SortCat,
                    ConfigKey = "ACQUIRED",
                    ConfigValue = "ACQUIRED desc nulls last, AUTHOR, TITLE",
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
                    ConfigValue = "READ desc nulls last, AUTHOR, TITLE",
                    Ownerid = TemplateOwner,
                    Sortdir = Desc
                }
              );
            #endregion

            #region Lists
            context.Lists.AddRange(
                new Lists
                {
                    Name = "ABRL",
                    Description = "Amazon's 100 Books to Read in a Lifetime",
                    Listurl = @"https://www.listchallenges.com/print-list/7423",
                    Ownerid = TemplateOwner
                },
                new Lists
                {
                    Name = "B4UDIE",
                    Description = "1001 Books to Read Before You Die",
                    Listurl = @"http://www.goodreads.com/shelf/show/1001-books-to-read-before-you-die",
                    Ownerid = TemplateOwner
                },
                new Lists
                {
                    Name = "BAN",
                    Description = "BN Published",
                    Listurl = null,
                    Ownerid = TemplateOwner
                },
                new Lists
                {
                    Name = "BBC",
                    Description = "British Broadcasting Company The Big Read",
                    Listurl = @"http://www.bbc.com/culture/tags/books",
                    Ownerid = TemplateOwner
                },
                new Lists
                {
                    Name = "BGB",
                    Description = "Book of Great Books",
                    Listurl = @"http://www.goodreads.com/book/show/1010658.The_Book_of_Great_Books",
                    Ownerid = TemplateOwner
                },
                new Lists
                {
                    Name = "BMM",
                    Description = "BookMarks Magazine",
                    Listurl = @"http://www.bookmarksmagazine.com",
                    Ownerid = TemplateOwner
                },
                new Lists
                {
                    Name = "BN",
                    Description = "Barnes & Noble Essential Reading",
                    Listurl = @"http://www.goodreads.com/list/show/9055.Barnes_and_Noble_Library_of_Essential_Reading_Series",
                    Ownerid = TemplateOwner
                },
                new Lists
                {
                    Name = "BOTC",
                    Description = "The Books of the Century: 1900-1999",
                    Listurl = @"https://www.ocf.berkeley.edu/~immer/booksall",
                    Ownerid = TemplateOwner
                },
                new Lists
                {
                    Name = "BTCTW",
                    Description = "Books that Changed the World",
                    Listurl = @"https://www.listchallenges.com/50-books-that-changed-the-world",
                    Ownerid = TemplateOwner
                },
                new Lists
                {
                    Name = "ELP",
                    Description = "Everyman's Library Published (EML copy)",
                    Listurl = @"http://www.randomhouse.com/knopf/classics/",
                    Ownerid = TemplateOwner
                },
                new Lists
                {
                    Name = "EML",
                    Description = "Everyman's Library",
                    Listurl = @"http://www.randomhouse.com/knopf/classics/",
                    Ownerid = TemplateOwner
                },
                new Lists
                {
                    Name = "HC",
                    Description = "Harvard Classics",
                    Listurl = @"https://en.wikipedia.org/wiki/Harvard_Classics",
                    Ownerid = TemplateOwner
                },
                new Lists
                {
                    Name = "HPB",
                    Description = "Half Price Books",
                    Listurl = @"https://www.hpb.com/home",
                    Ownerid = TemplateOwner
                },
                new Lists
                {
                    Name = "LJMI",
                    Description = "Library Journal's Most Influential Fiction of the 20th Century",
                    Listurl = @"https://www.sldirectory.com/libsf/booksf/hundredbest.html",
                    Ownerid = TemplateOwner
                },
                new Lists
                {
                    Name = "LOA",
                    Description = "Library of America",
                    Listurl = @"https://loa.org/books",
                    Ownerid = TemplateOwner
                },
                new Lists
                {
                    Name = "LOF",
                    Description = "Lifetime of Fiction",
                    Listurl = null,
                    Ownerid = TemplateOwner
                },
                new Lists
                {
                    Name = "MBP",
                    Description = "Man Booker Prize",
                    Listurl = @"http://themanbookerprize.com/",
                    Ownerid = TemplateOwner
                },
                new Lists
                {
                    Name = "MLB",
                    Description = "Modern Library Board's List",
                    Listurl = @"http://www.modernlibrary.com/top-100/100-best-novels/",
                    Ownerid = TemplateOwner
                },
                new Lists
                {
                    Name = "MLBNiE",
                    Description = "Modern Library: The 200 Best Novels in English Since 1950",
                    Listurl = null,
                    Ownerid = TemplateOwner
                },
                new Lists
                {
                    Name = "MLNB",
                    Description = "Modern Library NonFiction Board's List",
                    Listurl = @"https://www.librarything.com/bookaward/The+Modern+Library%27s+100+Best+Nonfiction%3A+The+Board%27s+List",
                    Ownerid = TemplateOwner
                },
                new Lists
                {
                    Name = "MLNR",
                    Description = "Modern Library NonFiction Reader's List",
                    Listurl = @"https://www.librarything.com/bookaward/The+Modern+Library%27s+100+Best+Nonfiction%3A+The+Reader%27s+List",
                    Ownerid = TemplateOwner
                },
                new Lists
                {
                    Name = "MLP",
                    Description = "Modern Library Published",
                    Listurl = null,
                    Ownerid = TemplateOwner
                },
                new Lists
                {
                    Name = "MLR",
                    Description = "Modern Library Readers' List",
                    Listurl = @"http://www.goodreads.com/list/show/9366.Modern_Library_100_Best_Novels_The_Readers_List",
                    Ownerid = TemplateOwner
                },
                new Lists
                {
                    Name = "NBA",
                    Description = "National Book Award",
                    Listurl = @"http://www.nationalbook.org/",
                    Ownerid = TemplateOwner
                },
                new Lists
                {
                    Name = "NM",
                    Description = "Newbery Medal",
                    Listurl = @"http://www.ala.org/alsc/awardsgrants/bookmedia/newberymedal/newberywinners/medalwinners",
                    Ownerid = TemplateOwner
                },
                new Lists
                {
                    Name = "NP",
                    Description = "Nobel Prize",
                    Listurl = @"https://www.goodreads.com/shelf/show/nobel-prize",
                    Ownerid = TemplateOwner
                },
                new Lists
                {
                    Name = "NPR",
                    Description = "NPR Favorites",
                    Listurl = null,
                    Ownerid = TemplateOwner
                },
                new Lists
                {
                    Name = "NRBN",
                    Description = "National Review's The 100 Best Non-Fiction Books of the Century",
                    Listurl = @"https://www.nationalreview.com/1999/05/non-fiction-100/",
                    Ownerid = TemplateOwner
                },
                new Lists
                {
                    Name = "NYT",
                    Description = "New York Times Notable Books",
                    Listurl = @"https://www.nytimes.com/interactive/2019/books/notable-books.html",
                    Ownerid = TemplateOwner
                },
                new Lists
                {
                    Name = "OBCL",
                    Description = "Oprah's Book Club List",
                    Listurl = @"https://static.oprah.com/images/o2/201608/201608-obc-complete-list-01a.pdf",
                    Ownerid = TemplateOwner
                },
                new Lists
                {
                    Name = "OLCB",
                    Description = "100 Life-Changing Books",
                    Listurl = @"https://thegreatestbooks.org/lists/142",
                    Ownerid = TemplateOwner
                },
                new Lists
                {
                    Name = "ONETH",
                    Description = "1000 Novels Everyone Must Read",
                    Listurl = @"https://www.theguardian.com/books/2009/jan/23/bestbooks-fiction",
                    Ownerid = TemplateOwner
                },
                new Lists
                {
                    Name = "PP",
                    Description = "Pulitzer Prize",
                    Listurl = @"http://www.pulitzer.org/prize-winners-categories",
                    Ownerid = TemplateOwner
                },
                new Lists
                {
                    Name = "RPH",
                    Description = "Radcliff Publishing House List",
                    Listurl = @"http://www.modernlibrary.com/top-100/radcliffes-rival-100-best-novels-list/",
                    Ownerid = TemplateOwner
                },
                new Lists
                {
                    Name = "TG",
                    Description = "The Guardian (Best novels in English)",
                    Listurl = @"http://www.goodreads.com/list/tag/guardian",
                    Ownerid = TemplateOwner
                },
                new Lists
                {
                    Name = "TGAR",
                    Description = "The Great American Read",
                    Listurl = @"http://www.pbs.org/the-great-american-read/home/",
                    Ownerid = TemplateOwner
                },
                new Lists
                {
                    Name = "WOB",
                    Description = "Waterstone's 100 Books",
                    Listurl = @"https://www.bookadvice.co/waterstones-books-of-the-century.html",
                    Ownerid = TemplateOwner
                }
                );
            #endregion

            #region Genres
            context.Genres.AddRange(
                new Genres
                {
                    Genre = "Anthology",
                    Ownerid = TemplateOwner
                },
                new Genres
                {
                    Genre = "Anthropology",
                    Ownerid = TemplateOwner
                },
                new Genres
                {
                    Genre = "Art History",
                    Ownerid = TemplateOwner
                },
                new Genres
                {
                    Genre = "Autobiography",
                    Ownerid = TemplateOwner
                },
                new Genres
                {
                    Genre = "Biography",
                    Ownerid = TemplateOwner
                },
                new Genres
                {
                    Genre = "Biology",
                    Ownerid = TemplateOwner
                },
                new Genres
                {
                    Genre = "Business",
                    Ownerid = TemplateOwner
                },
                new Genres
                {
                    Genre = "Children's Fiction",
                    Ownerid = TemplateOwner
                },
                new Genres
                {
                    Genre = "Classic",
                    Ownerid = TemplateOwner
                },
                new Genres
                {
                    Genre = "Comedy",
                    Ownerid = TemplateOwner
                },
                new Genres
                {
                    Genre = "Cooking",
                    Ownerid = TemplateOwner
                },
                new Genres
                {
                    Genre = "Crime",
                    Ownerid = TemplateOwner
                },
                new Genres
                {
                    Genre = "Culture",
                    Ownerid = TemplateOwner
                },
                new Genres
                {
                    Genre = "Drama",
                    Ownerid = TemplateOwner
                },
                new Genres
                {
                    Genre = "Economics",
                    Ownerid = TemplateOwner
                },
                new Genres
                {
                    Genre = "Education",
                    Ownerid = TemplateOwner
                },
                new Genres
                {
                    Genre = "Environment",
                    Ownerid = TemplateOwner
                },
                new Genres
                {
                    Genre = "Essays",
                    Ownerid = TemplateOwner
                },
                new Genres
                {
                    Genre = "Fable",
                    Ownerid = TemplateOwner
                },
                new Genres
                {
                    Genre = "Fairy Tale",
                    Ownerid = TemplateOwner
                },
                new Genres
                {
                    Genre = "Fantasy",
                    Ownerid = TemplateOwner
                },
                new Genres
                {
                    Genre = "Fiction",
                    Ownerid = TemplateOwner
                },
                new Genres
                {
                    Genre = "Finance",
                    Ownerid = TemplateOwner
                },
                new Genres
                {
                    Genre = "Folklore",
                    Ownerid = TemplateOwner
                },
                new Genres
                {
                    Genre = "Geography",
                    Ownerid = TemplateOwner
                },
                new Genres
                {
                    Genre = "Health",
                    Ownerid = TemplateOwner
                },
                new Genres
                {
                    Genre = "History",
                    Ownerid = TemplateOwner
                },
                new Genres
                {
                    Genre = "Horror",
                    Ownerid = TemplateOwner
                },
                new Genres
                {
                    Genre = "Humor",
                    Ownerid = TemplateOwner
                },
                new Genres
                {
                    Genre = "Legal",
                    Ownerid = TemplateOwner
                },
                new Genres
                {
                    Genre = "Letters",
                    Ownerid = TemplateOwner
                },
                new Genres
                {
                    Genre = "Literature",
                    Ownerid = TemplateOwner
                },
                new Genres
                {
                    Genre = "Mathematics",
                    Ownerid = TemplateOwner
                },
                new Genres
                {
                    Genre = "Memoir",
                    Ownerid = TemplateOwner
                },
                new Genres
                {
                    Genre = "Mystery",
                    Ownerid = TemplateOwner
                },
                new Genres
                {
                    Genre = "Mythology",
                    Ownerid = TemplateOwner
                },
                new Genres
                {
                    Genre = "Nonfiction",
                    Ownerid = TemplateOwner
                },
                new Genres
                {
                    Genre = "Novella",
                    Ownerid = TemplateOwner
                },
                new Genres
                {
                    Genre = "Philosophy",
                    Ownerid = TemplateOwner
                },
                new Genres
                {
                    Genre = "Physics",
                    Ownerid = TemplateOwner
                },
                new Genres
                {
                    Genre = "Poetry",
                    Ownerid = TemplateOwner
                },
                new Genres
                {
                    Genre = "Political Science",
                    Ownerid = TemplateOwner
                },
                new Genres
                {
                    Genre = "Politics",
                    Ownerid = TemplateOwner
                },
                new Genres
                {
                    Genre = "Psychology",
                    Ownerid = TemplateOwner
                },
                new Genres
                {
                    Genre = "Recreation",
                    Ownerid = TemplateOwner
                },
                new Genres
                {
                    Genre = "Reference",
                    Ownerid = TemplateOwner
                },
                new Genres
                {
                    Genre = "Religion",
                    Ownerid = TemplateOwner
                },
                new Genres
                {
                    Genre = "Romance",
                    Ownerid = TemplateOwner
                },
                new Genres
                {
                    Genre = "Satire",
                    Ownerid = TemplateOwner
                },
                new Genres
                {
                    Genre = "Science",
                    Ownerid = TemplateOwner
                },
                new Genres
                {
                    Genre = "Science Fiction",
                    Ownerid = TemplateOwner
                },
                new Genres
                {
                    Genre = "Self Help",
                    Ownerid = TemplateOwner
                },
                new Genres
                {
                    Genre = "Short Story",
                    Ownerid = TemplateOwner
                },
                new Genres
                {
                    Genre = "Social Science",
                    Ownerid = TemplateOwner
                },
                new Genres
                {
                    Genre = "Sociology",
                    Ownerid = TemplateOwner
                },
                new Genres
                {
                    Genre = "Spiritual",
                    Ownerid = TemplateOwner
                },
                new Genres
                {
                    Genre = "Sports",
                    Ownerid = TemplateOwner
                },
                new Genres
                {
                    Genre = "Technology",
                    Ownerid = TemplateOwner
                },
                new Genres
                {
                    Genre = "Theology",
                    Ownerid = TemplateOwner
                },
                new Genres
                {
                    Genre = "Thriller",
                    Ownerid = TemplateOwner
                },
                new Genres
                {
                    Genre = "Tragedy",
                    Ownerid = TemplateOwner
                },
                new Genres
                {
                    Genre = "Travel",
                    Ownerid = TemplateOwner
                },
                new Genres
                {
                    Genre = "Western",
                    Ownerid = TemplateOwner
                },
                new Genres
                {
                    Genre = "Young Adult",
                    Ownerid = TemplateOwner
                }
                );
            #endregion

            await context.SaveChangesAsync();
        }
    }
}
