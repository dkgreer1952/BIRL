namespace BIRL.Areas.Identity.Pages
{
    public static class SeedUserData
    {
        public static async Task Initialize(BIRLContext context, string user)
        {
            #region Configuration
            context.FilterGroups.Add(new FilterGroup
            {
                Groupid = 1,
                SortOrder = 1,
                GroupName = "Default",
                Ownerid = user
            });

            context.Options.AddRange(
            new Option
            {
                Configcategory = "FILTER",
                ConfigKey = "BOOKS",
                Ownerid = user
            },
            new Option
            {
                Configcategory = "OPTION",
                ConfigKey = "BookCover",
                ConfigValue = "X",
                Ownerid = user
            },
            new Option
            {
                Configcategory = "OPTION",
                ConfigKey = "DESCPOPUP",
                ConfigValue = "X",
                Ownerid = user
            },
            new Option
            {
                Configcategory = "OPTION",
                ConfigKey = "QUERYPOPUP",
                ConfigValue = "X",
                Ownerid = user
            }
            );
            #endregion

            #region Sorting
            //If no user records are present, populate.
            if (!context.Sorts.Any(c => c.Ownerid.Equals(user)))
            {

                context.Sorts.AddRange(
                    new Sort
                    {
                        Sortcol = "DEFAULT",
                        AscOrder = "AUTHORNAME, TITLE, FIRSTPUBLISHED",
                        DescOrder = "N/A",
                        Colorder = 1,
                        Ownerid = user
                    },
                    new Sort
                    {
                        Sortcol = "BOOKID",
                        AscOrder = "BOOKID",
                        DescOrder = "BOOKID desc",
                        Colorder = 2,
                        Ownerid = user,
                    },
                    new Sort
                    {
                        Sortcol = "TITLE",
                        AscOrder = "TITLE, AUTHORNAME",
                        DescOrder = "TITLE desc, AUTHORNAME",
                        Colorder = 3,
                        Ownerid = user,
                    },
                    new Sort
                    {
                        Sortcol = "AUTHOR",
                        AscOrder = "AUTHORNAME nulls first, TITLE, FIRSTPUBLISHED",
                        DescOrder = "AUTHORNAME desc nulls last, TITLE, FIRSTPUBLISHED",
                        Colorder = 4,
                        Ownerid = user,
                    },
                    new Sort
                    {
                        Sortcol = "GENRE",
                        AscOrder = "GENRE nulls first, TITLE",
                        DescOrder = "GENRE desc nulls last, TITLE",
                        Colorder = 5,
                        Ownerid = user,
                    },
                    new Sort
                    {
                        Sortcol = "PUBLISHED",
                        AscOrder = "FIRSTPUBLISHED desc nulls last, AUTHORNAME, TITLE",
                        DescOrder = "FIRSTPUBLISHED nulls first, AUTHORNAME, TITLE",
                        Colorder = 6,
                        Ownerid = user,
                    },
                    new Sort
                    {
                        Sortcol = "LISTS",
                        AscOrder = "NUMLISTS nulls first, AUTHORNAME, TITLE",
                        DescOrder = "NUMLISTS desc nulls last, AUTHORNAME, TITLE",
                        Colorder = 7,
                        Ownerid = user,
                    },
                    new Sort
                    {
                        Sortcol = "HARDCOVER",
                        AscOrder = "HARDCOVER desc nulls last, PAPERBACK desc nulls last, KINDLE desc nulls last, NOOK DESC nulls last, AUTHORNAME, ACQUIRED",
                        DescOrder = "HARDCOVER nulls first, PAPERBACK nulls first, KINDLE nulls first, NOOK nulls first, AUTHORNAME, ACQUIRED",
                        Colorder = 8,
                        Ownerid = user,
                    },
                    new Sort
                    {
                        Sortcol = "PAPERBACK",
                        AscOrder = "PAPERBACK desc nulls last, AUTHORNAME, TITLE",
                        DescOrder = "PAPERBACK nulls first, AUTHORNAME, TITLE",
                        Colorder = 9,
                        Ownerid = user,
                    },
                    new Sort
                    {
                        Sortcol = "KINDLE",
                        AscOrder = "KINDLE desc nulls last, ACQUIRED, AUTHORNAME, TITLE",
                        DescOrder = "KINDLE nulls first, ACQUIRED, AUTHORNAME, TITLE",
                        Colorder = 10,
                        Ownerid = user,
                    },
                    new Sort
                    {
                        Sortcol = "NOOK",
                        AscOrder = "NOOK desc nulls last, ACQUIRED, AUTHORNAME, TITLE",
                        DescOrder = "NOOK nulls first, ACQUIRED, AUTHORNAME, TITLE",
                        Colorder = 11,
                        Ownerid = user,
                    },
                    new Sort
                    {
                        Sortcol = "ACQUIRED",
                        AscOrder = "ACQUIRED, AUTHORNAME, TITLE",
                        DescOrder = "ACQUIRED desc nulls last, AUTHORNAME, TITLE",
                        Colorder = 12,
                        Ownerid = user,
                    },
                    new Sort
                    {
                        Sortcol = "READ",
                        AscOrder = "READ, TITLE",
                        DescOrder = "READ desc nulls last, AUTHORNAME, TITLE",
                        Colorder = 13,
                        Ownerid = user,
                    }
                  );
            }
            #endregion

            #region Lists
            if (!context.Lists.Any(l => l.Ownerid.Equals(user)))
            {
                int id = 1;
                context.Lists.AddRange(
                    new List
                    {
                        Listid = id++,
                        Listname = "ABRL",
                        Description = "Amazon's 100 Books to Read in a Lifetime",
                        Listurl = @"https://www.listchallenges.com/print-list/7423",
                        Ownerid = user
                    },
                    new List
                    {
                        Listid = id++,
                        Listname = "B4UDIE",
                        Description = "1001 Books to Read Before You Die",
                        Listurl = @"http://www.goodreads.com/shelf/show/1001-books-to-read-before-you-die",
                        Ownerid = user
                    },
                    new List
                    {
                        Listid = id++,
                        Listname = "BAN",
                        Description = "BN Published",
                        Listurl = null,
                        Ownerid = user
                    },
                    new List
                    {
                        Listid = id++,
                        Listname = "BBC",
                        Description = "British Broadcasting Company The Big Read",
                        Listurl = @"http://www.bbc.com/culture/tags/books",
                        Ownerid = user
                    },
                    new List
                    {
                        Listid = id++,
                        Listname = "BGB",
                        Description = "Book of Great Books",
                        Listurl = @"http://www.goodreads.com/book/show/1010658.The_Book_of_Great_Books",
                        Ownerid = user
                    },
                    new List
                    {
                        Listid = id++,
                        Listname = "BMM",
                        Description = "BookMarks Magazine",
                        Listurl = @"http://www.bookmarksmagazine.com",
                        Ownerid = user
                    },
                    new List
                    {
                        Listid = id++,
                        Listname = "BN",
                        Description = "Barnes & Noble Essential Reading",
                        Listurl = @"http://www.goodreads.com/list/show/9055.Barnes_and_Noble_Library_of_Essential_Reading_Series",
                        Ownerid = user
                    },
                    new List
                    {
                        Listid = id++,
                        Listname = "BOTC",
                        Description = "The Books of the Century: 1900-1999",
                        Listurl = @"https://www.ocf.berkeley.edu/~immer/booksall",
                        Ownerid = user
                    },
                    new List
                    {
                        Listid = id++,
                        Listname = "BTCTW",
                        Description = "Books that Changed the World",
                        Listurl = @"https://www.listchallenges.com/50-books-that-changed-the-world",
                        Ownerid = user
                    },
                    new List
                    {
                        Listid = id++,
                        Listname = "ELP",
                        Description = "Everyman's Library Published (EML copy)",
                        Listurl = @"http://www.randomhouse.com/knopf/classics/",
                        Ownerid = user
                    },
                    new List
                    {
                        Listid = id++,
                        Listname = "EML",
                        Description = "Everyman's Library",
                        Listurl = @"http://www.randomhouse.com/knopf/classics/",
                        Ownerid = user
                    },
                    new List
                    {
                        Listid = id++,
                        Listname = "HC",
                        Description = "Harvard Classics",
                        Listurl = @"https://en.wikipedia.org/wiki/Harvard_Classics",
                        Ownerid = user
                    },
                    new List
                    {
                        Listid = id++,
                        Listname = "HPB",
                        Description = "Half Price Books",
                        Listurl = @"https://www.hpb.com/home",
                        Ownerid = user
                    },
                    new List
                    {
                        Listid = id++,
                        Listname = "LJMI",
                        Description = "Library Journal's Most Influential Fiction of the 20th Century",
                        Listurl = @"https://www.sldirectory.com/libsf/booksf/hundredbest.html",
                        Ownerid = user
                    },
                    new List
                    {
                        Listid = id++,
                        Listname = "LOA",
                        Description = "Library of America",
                        Listurl = @"https://loa.org/books",
                        Ownerid = user
                    },
                    new List
                    {
                        Listid = id++,
                        Listname = "LOF",
                        Description = "Lifetime of Fiction",
                        Listurl = null,
                        Ownerid = user
                    },
                    new List
                    {
                        Listid = id++,
                        Listname = "MBP",
                        Description = "Man Booker Prize",
                        Listurl = @"http://themanbookerprize.com/",
                        Ownerid = user
                    },
                    new List
                    {
                        Listid = id++,
                        Listname = "MLB",
                        Description = "Modern Library Board's List",
                        Listurl = @"http://www.modernlibrary.com/top-100/100-best-novels/",
                        Ownerid = user
                    },
                    new List
                    {
                        Listid = id++,
                        Listname = "MLBNiE",
                        Description = "Modern Library: The 200 Best Novels in English Since 1950",
                        Listurl = null,
                        Ownerid = user
                    },
                    new List
                    {
                        Listid = id++,
                        Listname = "MLNB",
                        Description = "Modern Library NonFiction Board's List",
                        Listurl = @"https://www.librarything.com/bookaward/The+Modern+Library%27s+100+Best+Nonfiction%3A+The+Board%27s+List",
                        Ownerid = user
                    },
                    new List
                    {
                        Listid = id++,
                        Listname = "MLNR",
                        Description = "Modern Library NonFiction Reader's List",
                        Listurl = @"https://www.librarything.com/bookaward/The+Modern+Library%27s+100+Best+Nonfiction%3A+The+Reader%27s+List",
                        Ownerid = user
                    },
                    new List
                    {
                        Listid = id++,
                        Listname = "MLP",
                        Description = "Modern Library Published",
                        Listurl = null,
                        Ownerid = user
                    },
                    new List
                    {
                        Listid = id++,
                        Listname = "MLR",
                        Description = "Modern Library Readers' List",
                        Listurl = @"http://www.goodreads.com/list/show/9366.Modern_Library_100_Best_Novels_The_Readers_List",
                        Ownerid = user
                    },
                    new List
                    {
                        Listid = id++,
                        Listname = "NBA",
                        Description = "National Book Award",
                        Listurl = @"http://www.nationalbook.org/",
                        Ownerid = user
                    },
                    new List
                    {
                        Listid = id++,
                        Listname = "NM",
                        Description = "Newbery Medal",
                        Listurl = @"http://www.ala.org/alsc/awardsgrants/bookmedia/newberymedal/newberywinners/medalwinners",
                        Ownerid = user
                    },
                    new List
                    {
                        Listid = id++,
                        Listname = "NP",
                        Description = "Nobel Prize",
                        Listurl = @"https://www.goodreads.com/shelf/show/nobel-prize",
                        Ownerid = user
                    },
                    new List
                    {
                        Listid = id++,
                        Listname = "NPR",
                        Description = "NPR Favorites",
                        Listurl = null,
                        Ownerid = user
                    },
                    new List
                    {
                        Listid = id++,
                        Listname = "NRBN",
                        Description = "National Review's The 100 Best Non-Fiction Books of the Century",
                        Listurl = @"https://www.nationalreview.com/1999/05/non-fiction-100/",
                        Ownerid = user
                    },
                    new List
                    {
                        Listid = id++,
                        Listname = "NYT",
                        Description = "New York Times Notable Books",
                        Listurl = @"https://www.nytimes.com/interactive/2019/books/notable-books.html",
                        Ownerid = user
                    },
                    new List
                    {
                        Listid = id++,
                        Listname = "OBCL",
                        Description = "Oprah's Book Club List",
                        Listurl = @"https://static.oprah.com/images/o2/201608/201608-obc-complete-list-01a.pdf",
                        Ownerid = user
                    },
                    new List
                    {
                        Listid = id++,
                        Listname = "OLCB",
                        Description = "100 Life-Changing Books",
                        Listurl = @"https://thegreatestbooks.org/lists/142",
                        Ownerid = user
                    },
                    new List
                    {
                        Listid = id++,
                        Listname = "ONETH",
                        Description = "1000 Novels Everyone Must Read",
                        Listurl = @"https://www.theguardian.com/books/2009/jan/23/bestbooks-fiction",
                        Ownerid = user
                    },
                    new List
                    {
                        Listid = id++,
                        Listname = "PP",
                        Description = "Pulitzer Prize",
                        Listurl = @"http://www.pulitzer.org/prize-winners-categories",
                        Ownerid = user
                    },
                    new List
                    {
                        Listid = id++,
                        Listname = "RPH",
                        Description = "Radcliff Publishing House List",
                        Listurl = @"http://www.modernlibrary.com/top-100/radcliffes-rival-100-best-novels-list/",
                        Ownerid = user
                    },
                    new List
                    {
                        Listid = id++,
                        Listname = "TG",
                        Description = "The Guardian (Best novels in English)",
                        Listurl = @"http://www.goodreads.com/list/tag/guardian",
                        Ownerid = user
                    },
                    new List
                    {
                        Listid = id++,
                        Listname = "TGAR",
                        Description = "The Great American Read",
                        Listurl = @"http://www.pbs.org/the-great-american-read/home/",
                        Ownerid = user
                    },
                    new List
                    {
                        Listid = id++,
                        Listname = "WOB",
                        Description = "Waterstone's 100 Books",
                        Listurl = @"https://www.bookadvice.co/waterstones-books-of-the-century.html",
                        Ownerid = user
                    }
                    );
            }
            #endregion

            #region Genres
            if (!context.Genres.Any(g => g.Ownerid.Equals(user)))
            {
                int id = 1;

                context.Genres.AddRange(
                new Genre
                {
                    Genreid = id++,
                    Genrename = "Anthology",
                    Ownerid = user
                },
                new Genre
                {
                    Genreid = id++,
                    Genrename = "Anthropology",
                    Ownerid = user
                },
                new Genre
                {
                    Genreid = id++,
                    Genrename = "Art History",
                    Ownerid = user
                },
                new Genre
                {
                    Genreid = id++,
                    Genrename = "Autobiography",
                    Ownerid = user
                },
                new Genre
                {
                    Genreid = id++,
                    Genrename = "Biography",
                    Ownerid = user
                },
                new Genre
                {
                    Genreid = id++,
                    Genrename = "Biology",
                    Ownerid = user
                },
                new Genre
                {
                    Genreid = id++,
                    Genrename = "Business",
                    Ownerid = user
                },
                new Genre
                {
                    Genreid = id++,
                    Genrename = "Children's Fiction",
                    Ownerid = user
                },
                new Genre
                {
                    Genreid = id++,
                    Genrename = "Classic",
                    Ownerid = user
                },
                new Genre
                {
                    Genreid = id++,
                    Genrename = "Comedy",
                    Ownerid = user
                },
                new Genre
                {
                    Genreid = id++,
                    Genrename = "Cooking",
                    Ownerid = user
                },
                new Genre
                {
                    Genreid = id++,
                    Genrename = "Crime",
                    Ownerid = user
                },
                new Genre
                {
                    Genreid = id++,
                    Genrename = "Culture",
                    Ownerid = user
                },
                new Genre
                {
                    Genreid = id++,
                    Genrename = "Drama",
                    Ownerid = user
                },
                new Genre
                {
                    Genreid = id++,
                    Genrename = "Economics",
                    Ownerid = user
                },
                new Genre
                {
                    Genreid = id++,
                    Genrename = "Education",
                    Ownerid = user
                },
                new Genre
                {
                    Genreid = id++,
                    Genrename = "Environment",
                    Ownerid = user
                },
                new Genre
                {
                    Genreid = id++,
                    Genrename = "Essays",
                    Ownerid = user
                },
                new Genre
                {
                    Genreid = id++,
                    Genrename = "Fable",
                    Ownerid = user
                },
                new Genre
                {
                    Genreid = id++,
                    Genrename = "Fairy Tale",
                    Ownerid = user
                },
                new Genre
                {
                    Genreid = id++,
                    Genrename = "Fantasy",
                    Ownerid = user
                },
                new Genre
                {
                    Genreid = id++,
                    Genrename = "Fiction",
                    Ownerid = user
                },
                new Genre
                {
                    Genreid = id++,
                    Genrename = "Finance",
                    Ownerid = user
                },
                new Genre
                {
                    Genreid = id++,
                    Genrename = "Folklore",
                    Ownerid = user
                },
                new Genre
                {
                    Genreid = id++,
                    Genrename = "Geography",
                    Ownerid = user
                },
                new Genre
                {
                    Genreid = id++,
                    Genrename = "Health",
                    Ownerid = user
                },
                new Genre
                {
                    Genreid = id++,
                    Genrename = "History",
                    Ownerid = user
                },
                new Genre
                {
                    Genreid = id++,
                    Genrename = "Horror",
                    Ownerid = user
                },
                new Genre
                {
                    Genreid = id++,
                    Genrename = "Humor",
                    Ownerid = user
                },
                new Genre
                {
                    Genreid = id++,
                    Genrename = "Legal",
                    Ownerid = user
                },
                new Genre
                {
                    Genreid = id++,
                    Genrename = "Letters",
                    Ownerid = user
                },
                new Genre
                {
                    Genreid = id++,
                    Genrename = "Literature",
                    Ownerid = user
                },
                new Genre
                {
                    Genreid = id++,
                    Genrename = "Mathematics",
                    Ownerid = user
                },
                new Genre
                {
                    Genreid = id++,
                    Genrename = "Memoir",
                    Ownerid = user
                },
                new Genre
                {
                    Genreid = id++,
                    Genrename = "Mystery",
                    Ownerid = user
                },
                new Genre
                {
                    Genreid = id++,
                    Genrename = "Mythology",
                    Ownerid = user
                },
                new Genre
                {
                    Genreid = id++,
                    Genrename = "Nonfiction",
                    Ownerid = user
                },
                new Genre
                {
                    Genreid = id++,
                    Genrename = "Novella",
                    Ownerid = user
                },
                new Genre
                {
                    Genreid = id++,
                    Genrename = "Philosophy",
                    Ownerid = user
                },
                new Genre
                {
                    Genreid = id++,
                    Genrename = "Physics",
                    Ownerid = user
                },
                new Genre
                {
                    Genreid = id++,
                    Genrename = "Poetry",
                    Ownerid = user
                },
                new Genre
                {
                    Genreid = id++,
                    Genrename = "Political Science",
                    Ownerid = user
                },
                new Genre
                {
                    Genreid = id++,
                    Genrename = "Politics",
                    Ownerid = user
                },
                new Genre
                {
                    Genreid = id++,
                    Genrename = "Psychology",
                    Ownerid = user
                },
                new Genre
                {
                    Genreid = id++,
                    Genrename = "Recreation",
                    Ownerid = user
                },
                new Genre
                {
                    Genreid = id++,
                    Genrename = "Reference",
                    Ownerid = user
                },
                new Genre
                {
                    Genreid = id++,
                    Genrename = "Religion",
                    Ownerid = user
                },
                new Genre
                {
                    Genreid = id++,
                    Genrename = "Romance",
                    Ownerid = user
                },
                new Genre
                {
                    Genreid = id++,
                    Genrename = "Satire",
                    Ownerid = user
                },
                new Genre
                {
                    Genreid = id++,
                    Genrename = "Science",
                    Ownerid = user
                },
                new Genre
                {
                    Genreid = id++,
                    Genrename = "Science Fiction",
                    Ownerid = user
                },
                new Genre
                {
                    Genreid = id++,
                    Genrename = "Self Help",
                    Ownerid = user
                },
                new Genre
                {
                    Genreid = id++,
                    Genrename = "Short Story",
                    Ownerid = user
                },
                new Genre
                {
                    Genreid = id++,
                    Genrename = "Social Science",
                    Ownerid = user
                },
                new Genre
                {
                    Genreid = id++,
                    Genrename = "Sociology",
                    Ownerid = user
                },
                new Genre
                {
                    Genreid = id++,
                    Genrename = "Spiritual",
                    Ownerid = user
                },
                new Genre
                {
                    Genreid = id++,
                    Genrename = "Sports",
                    Ownerid = user
                },
                new Genre
                {
                    Genreid = id++,
                    Genrename = "Technology",
                    Ownerid = user
                },
                new Genre
                {
                    Genreid = id++,
                    Genrename = "Theology",
                    Ownerid = user
                },
                new Genre
                {
                    Genreid = id++,
                    Genrename = "Thriller",
                    Ownerid = user
                },
                new Genre
                {
                    Genreid = id++,
                    Genrename = "Tragedy",
                    Ownerid = user
                },
                new Genre
                {
                    Genreid = id++,
                    Genrename = "Travel",
                    Ownerid = user
                },
                new Genre
                {
                    Genreid = id++,
                    Genrename = "Western",
                    Ownerid = user
                },
                new Genre
                {
                    Genreid = id++,
                    Genrename = "Young Adult",
                    Ownerid = user
                }
                );
            }
            #endregion

            await context.SaveChangesAsync();
        }
    }
}
