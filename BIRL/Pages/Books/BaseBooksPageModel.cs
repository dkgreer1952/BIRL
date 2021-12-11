using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using BIRL_Lib;

namespace BIRL.Pages.Books
{
    public class Author
    {
        public Author() { }
        public Author(Models.Authors inAuthor)
        {
            AuthorID = inAuthor.Authorid;
            Name = inAuthor.Author;
            Ownerid = inAuthor.Ownerid;
        }
        public int AuthorID { get; set; }
        public string Name { get; set; }
        public string Ownerid { get; set; }
    }

    public class AuthorList : List<Author>
    {
    }

    public class Booklist
    {
        public string ListName { get; set; }
        public string Description { get; set; }
        public int? Rank { get; set; }
        public bool Added { get; set; }
    }

    public class BookListList : List<Booklist>
    {

    }

    public class GenreList : List<Genre>
    {

    }


    public class BaseBooksPageModel : BasePageModel
    {
        public BaseBooksPageModel(Models.BIRLContext context,
            IConfiguration configuration,
            IAuthorizationService authorizationService) : base(context, configuration, authorizationService)
        {

        }

        [BindProperty(SupportsGet = true)]
        public string msgInfo { get; set; }

        [BindProperty(SupportsGet = true)]
        public string txtDirty { get; set; }

        [BindProperty(SupportsGet = true)]
        public Models.Books Book { get; set; }

        [BindProperty(SupportsGet = true)]
        public bool chkHardcover { get; set; }

        [BindProperty(SupportsGet = true)]
        public bool chkPaperback { get; set; }

        [BindProperty(SupportsGet = true)]
        public bool chkKindle { get; set; }

        [BindProperty(SupportsGet = true)]
        public bool chkNook { get; set; }

        [BindProperty(SupportsGet = true)]
        public string SelectedAuthorID { get; set; }

        [BindProperty(SupportsGet = true)]
        public string SelectedList { get; set; }

        [BindProperty(SupportsGet = true)]
        public string SelectedGenre { get; set; }


        [BindProperty(SupportsGet = true)]
        public GenreList AssignedGenres { get; set; }

        [BindProperty(SupportsGet = true)]
        public AuthorList AssignedAuthors { get; set; }

        [BindProperty(SupportsGet = true)]
        public BookListList AssignedLists { get; set; }
        public List<string> NewAuthors { get; set; }

        [BindProperty(SupportsGet = true)]
        public string Mode { get; set; }

        [BindProperty(SupportsGet = true)]
        public string Message { get; set; }

        protected string Action = string.Empty;

        public SelectList UnassignedAuthors { get; set; }
        public SelectList UnassignedLists { get; set; }
        public SelectList UnassignedGenres { get; set; }

        protected void LoadDropLists()
        {
            // Refresh authors dropist
            IQueryable<Models.Authors> qryUnassignedAuthors = from a in _context.Authors
                                                              where a.Ownerid.Equals(Book.Ownerid)
                                                              orderby a.Author.ToLower()
                                                              select a;

            if (AssignedAuthors != null)
            {
                foreach (Author author in AssignedAuthors)
                {
                    qryUnassignedAuthors = qryUnassignedAuthors.Where(a => !a.Authorid.Equals(author.AuthorID));
                }
            }

            UnassignedAuthors = new SelectList(qryUnassignedAuthors.ToList(), "Authorid", "Author");

            //Refresh booklists droplist

            var qryUnassignedLists = from l in _context.Lists
                                     where l.Ownerid.Equals(Book.Ownerid)
                                     orderby l.Name
                                     select l.Name;

            if (AssignedLists != null)
            {
                foreach (Booklist list in AssignedLists)
                {
                    qryUnassignedLists = qryUnassignedLists.Where(l => !l.Equals(list.ListName));
                }
            }

            UnassignedLists = new SelectList(qryUnassignedLists.ToList());

            //Refresh Genres droplist

            var qryUnassignedGenres = from g in _context.Genres
                                      where g.Ownerid.Equals(Book.Ownerid)
                                      orderby g.Genre
                                      select g.Genre;

            if (AssignedGenres != null)
            {
                foreach (var genre in AssignedGenres)
                {
                    qryUnassignedGenres = qryUnassignedGenres.Where(g => !g.Equals(genre.Name));
                }
            }

            UnassignedGenres = new SelectList(qryUnassignedGenres.ToList());

        }
        protected void GetAssignedAuthors()
        {

            var qryAssignedAuthorIDs = from a in _context.Booksauthorslink
                                       where a.Bookid.Equals(Book.Bookid) && a.Ownerid.Equals(Book.Ownerid)
                                       select a.Authorid;

            var qryAssignedAuthors = from a in _context.Authors
                                     where a.Ownerid.Equals(Book.Ownerid)
                                     select a;

            var authorids = qryAssignedAuthorIDs.ToList();

            if (authorids.Count > 0)
            {
                AuthorList authors = new();

                foreach (int id in authorids)
                {
                    Models.Authors author = qryAssignedAuthors.Where(a => a.Authorid.Equals(id)).FirstOrDefault();

                    if (author != null)
                    {
                        authors.Add(new Author
                        {
                            AuthorID = author.Authorid,
                            Name = author.Author,
                            Ownerid = author.Ownerid
                        });
                    }
                }

                var qrySortedAuthors = from a in authors
                                       orderby a.Name
                                       select a;

                AssignedAuthors = new AuthorList();

                foreach (var author in qrySortedAuthors)
                {
                    AssignedAuthors.Add(new Author
                    {
                        Name = author.Name,
                        AuthorID = author.AuthorID,
                        Ownerid = author.Ownerid
                    });
                }
            }
        }
        protected void GetAssignedLists()
        {
            var qryAssignedLists = from l in _context.Bookslistslink
                                   where l.Bookid.Equals(Book.Bookid) && l.Ownerid.Equals(Book.Ownerid)
                                   select l;

            var theLists = qryAssignedLists.ToList();

            if (theLists != null && theLists.Count > 0)
            {
                AssignedLists = new BookListList();

                BookListList bookLists = new();

                foreach (var list in theLists)
                {
                    var qryDescription = from l in _context.Lists
                                         where l.Name.Equals(list.Listid) && l.Ownerid.Equals(Book.Ownerid)
                                         select l.Description;

                    bookLists.Add(new Booklist
                    {
                        ListName = list.Listid,
                        Description = qryDescription.First(),
                        Rank = list.Rank
                    });
                }

                var qrySortedLists = from l in bookLists
                                     orderby l.ListName
                                     select l;

                foreach (var list in qrySortedLists)
                {
                    AssignedLists.Add(new Booklist
                    {
                        ListName = list.ListName,
                        Description = list.Description,
                        Rank = list.Rank
                    });
                }
            }
        }
        protected void GetAssignedGenres()
        {
            var qryAssignedGenres = from g in _context.Booksgenrelink
                                    where g.Bookid.Equals(Book.Bookid) && g.Ownerid.Equals(Book.Ownerid)
                                    orderby g.Genreid
                                    select new Genre(g.Genreid, g.Ownerid);

            AssignedGenres = new GenreList();

            var theGenres = qryAssignedGenres.ToList();

            if (theGenres != null && theGenres.Count > 0)
            {
                foreach (var genre in theGenres)
                {
                    AssignedGenres.Add(genre);
                }
            }
        }

        protected void InitForm()
        {
            //Fetch form values for the dynamic fields (i.e. read the screen) from the POST
            //and put them into the model variables for the screen to redraw

            int DeleteAuthorID = 0;
            string DeleteList = string.Empty;
            string DeleteGenre = string.Empty;

            foreach (var key in Request.Form.Keys)
            {
                if (key.StartsWith("list.name"))
                {
                    var listname = Request.Form[key];

                    //Another page or process could have deleted this list out from under us since the last form load
                    //Verify it still exists before adding it to the AssignedLists

                    if (_context.Lists.Any(l => l.Name.Equals(listname) && l.Ownerid.Equals(Book.Ownerid)))
                    {
                        var rank = Request.Form[$"list.rank.{listname}"];

                        int? nrank = null;

                        if (!string.IsNullOrEmpty(rank))
                        {
                            //This parse should always succeed because the input is type number
                            if (int.TryParse(rank, out int irank))
                            {
                                nrank = irank;
                            }
                            else
                            {
                                ReportError($"Rank for {listname} must be numeric");
                            }
                        }

                        var IsAdded = Request.Form[$"list.added.{listname}"];

                        var qryList = from l in _context.Lists
                                      where l.Name.Equals(listname) && l.Ownerid.Equals(Book.Ownerid)
                                      select l.Description;

                        AssignedLists.Add(new Booklist
                        {
                            ListName = listname,
                            Rank = nrank,
                            Description = qryList.FirstOrDefault(),
                            Added = !string.IsNullOrEmpty(IsAdded)
                        });
                    }
                }
                else if (key.StartsWith("author.id"))
                {
                    var authorid = int.Parse(Request.Form[key]);

                    //Another page or process could have deleted this author out from under us since the last form load
                    //Verify it still exists before adding it to the AssignedAuthors

                    if (_context.Authors.Any(a => a.Authorid.Equals(authorid) && a.Ownerid.Equals(Book.Ownerid)))
                    {
                        AssignedAuthors.Add(new Author
                        {
                            Name = _context.Authors.First(a => a.Authorid.Equals(authorid) && a.Ownerid.Equals(Book.Ownerid)).Author, //Author name may have been edited
                            AuthorID = authorid,
                            Ownerid = Book.Ownerid
                        });
                    }
                }
                else if (key.StartsWith("genre.name"))
                {
                    var genre = Request.Form[key];

                    //Another page or process could have deleted this genre out from under us since the last form load
                    //Verify it still exists before adding it to the AssignedGenres

                    if (_context.Genres.Any(g => g.Genre.Equals(genre) && g.Ownerid.Equals(Book.Ownerid)))
                    {
                        AssignedGenres.Add(new Genre(genre, Book.Ownerid));
                    }
                }
                else if (key.Equals("DeleteAuthor"))
                {
                    _ = int.TryParse(Request.Form[key], out DeleteAuthorID);
                }
                else if (key.Equals("DeleteBooklist"))
                {
                    DeleteList = Request.Form[key];
                }
                else if (key.Equals("DeleteGenre"))
                {
                    DeleteGenre = Request.Form[key];
                }
                else if (key.Equals("action"))
                {
                    Action = Request.Form[key];
                }
            }


            if (DeleteAuthorID != 0)
            {
                AssignedAuthors.RemoveAt(AssignedAuthors.FindIndex(a => a.AuthorID.Equals(DeleteAuthorID) && a.Ownerid.Equals(Book.Ownerid)));
            }

            AssignedAuthors.Sort((a, b) => a.Name.CompareTo(b.Name));

            AssignedLists.Remove(AssignedLists.Find(a => a.ListName.Equals(DeleteList)));
            AssignedLists.Sort((a, b) => a.ListName.CompareTo(b.ListName));

            AssignedGenres.Remove(AssignedGenres.Find(g => g.Name.Equals(DeleteGenre)));
            AssignedGenres.Sort((a, b) => a.Name.CompareTo(b.Name));

            //If one of the 3 droplists has a selected item, 
            //add it to the corresponding assigned list
            if (!string.IsNullOrEmpty(SelectedAuthorID) && SelectedAuthorID != "Top")
            {
                int id = int.Parse(SelectedAuthorID);

                var qryAuthor = from a in _context.Authors
                                where a.Authorid.Equals(id) && a.Ownerid.Equals(Book.Ownerid)
                                select a.Author;


                AssignedAuthors.Add(new Author
                {
                    Name = qryAuthor.FirstOrDefault(),
                    AuthorID = id,
                    Ownerid = Book.Ownerid
                });

                AssignedAuthors.Sort((a, b) => a.Name.CompareTo(b.Name));
            }
            else if (!string.IsNullOrEmpty(SelectedList) && SelectedList != "Top")
            {
                var qryList = from l in _context.Lists
                              where l.Name.Equals(SelectedList) && l.Ownerid.Equals(Book.Ownerid)
                              select l.Description;

                AssignedLists.Add(new Booklist
                {
                    ListName = SelectedList,
                    Description = qryList.FirstOrDefault(),
                    Rank = null,
                    Added = true
                });

                AssignedLists.Sort((a, b) => a.ListName.CompareTo(b.ListName));
            }
            else if (!string.IsNullOrEmpty(SelectedGenre) && SelectedGenre != "Top")
            {
                AssignedGenres.Add(new Genre(SelectedGenre, Book.Ownerid));

                AssignedGenres.Sort((a, b) => a.Name.CompareTo(b.Name));
            }

            //Reload the lists after the above selected assignments.
            LoadDropLists();

        }
        protected void PopulateBookFromCloud(out string ISBNError)
        {
            BookInfo theBook = BookService.SearchISBN(ISBN.StripISBN(Book.Isbn), out ISBNError);
            if (theBook != null)
            {
                //ResetForm();

                Book.Title = theBook.Title;

                if (string.IsNullOrEmpty(Book.Description))
                {
                    Book.Description = theBook.Description;
                }
                else
                {
                    Book.Description = $"{Book.Description}\r\n\r\n{theBook.Description}";
                }

                if (DateTime.TryParse(theBook.Published, out DateTime dtPublished))
                {
                    Book.Published = dtPublished.ToString("MM/dd/yyyy");
                }
                else
                {
                    Book.Published = theBook.Published;
                }

                if (!string.IsNullOrEmpty(theBook.PreviewLink))
                {
                    Book.PreviewUrl = theBook.PreviewLink;
                    Book.ThumbnailUrl = theBook.Thumbnail;
                }

                string Authors = string.Empty;

                if (theBook.Authors != null)
                {
                    int a = 0;

                    foreach (string author in theBook.Authors)
                    {
                        if (a == 0)
                        {
                            Authors = author;
                        }
                        else
                        {
                            Authors += ", " + author;
                        }

                        a++;

                        //Try to locate this author in lstUnassignedAuthors, and assign it

                        string authorLast = string.Empty;
                        string authorMI = string.Empty;
                        string authorFirst = string.Empty;

                        //Put the author name in the form "last, first [MI]"
                        string[] splitted = author.Split(' ');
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

                            if(!AssignedAuthors.Any(a => a.Name.Equals(authorSearch, StringComparison.OrdinalIgnoreCase) && a.Ownerid.Equals(Book.Ownerid)))
                            {
                                //See if we have an author by this name in the database

                                var qryExistingAuthor = from x in _context.Authors
                                                        where x.Ownerid.Equals(Book.Ownerid)
                                                        select x;

                                var ExistingAuthor = qryExistingAuthor.Where(x => x.Author.Equals(authorSearch)).FirstOrDefault();

                                if (ExistingAuthor == null)
                                {
                                    //The search failed.  
                                    //If there's a MI, we may not have it in the database.  Try omitting it, and search again.

                                    authorName = $"{authorLast}, {authorFirst}".Trim();

                                    ExistingAuthor = qryExistingAuthor.Where(x => x.Author.Equals(authorName)).FirstOrDefault();

                                    if (ExistingAuthor == null)
                                    {
                                        //Still no match.  As a last attempt, consider that the last name may
                                        //be in two parts.

                                        authorName = $"{authorMI} {authorLast}, {authorFirst}".Trim();
                                        ExistingAuthor = qryExistingAuthor.Where(x => x.Author.Equals(authorName)).FirstOrDefault();
                                    }
                                }

                                if (ExistingAuthor != null) //Found a matching author in the database.
                                {
                                    //Verify that the author just found is not already in AssignedAuthors
                                    //before we add them.

                                    if (!AssignedAuthors.Any(a => a.AuthorID.Equals(ExistingAuthor.Authorid)
                                                                                && a.Ownerid.Equals(ExistingAuthor.Ownerid)))
                                    {
                                        AssignedAuthors.Add(new Author
                                        {
                                            AuthorID = ExistingAuthor.Authorid,
                                            Name = ExistingAuthor.Author,
                                            Ownerid = ExistingAuthor.Ownerid
                                        });
                                    };
                                }
                                else
                                {
                                    if (NewAuthors == null)
                                        NewAuthors = new List<string>();

                                    authorName = $"{authorLast}, {authorFirst} {authorMI}".Trim();

                                    if (!NewAuthors.Contains(authorName))
                                    {
                                        NewAuthors.Add(authorName);
                                    }

                                }
                            }
                        }
                    }
                }

                string Genres = string.Empty;

                if (theBook.Genres != null)
                {
                    int g = 0;

                    foreach (string genre in theBook.Genres)
                    {
                        if (g == 0)
                        {
                            Genres = genre;
                        }
                        else
                        {
                            Genres += ", " + genre;
                        }

                        g++;

                        //If this genre is not already assigned, see if we have it in the database
                        if (!AssignedGenres.Any(g => g.Name.Equals(genre,StringComparison.OrdinalIgnoreCase)))
                        {
                            var qryGenre = from x in _context.Genres
                                           where x.Genre.Equals(genre) && x.Ownerid.Equals(Book.Ownerid)
                                           select new Genre(x.Genre, x.Ownerid);

                            var ExistingGenre = qryGenre.FirstOrDefault();

                            if (ExistingGenre != null) //Found it.  Assign it
                            {
                                AssignedGenres.Add(ExistingGenre);
                            }
                            //If not found, do nothing
                        }
                    }
                }

                //Display a toast message.

                msgInfo = $"Author(s): {Authors}\r\nGenre(s): {Genres}";

                txtDirty = "true";
            }

        }
        protected void AddAuthor()
        {
            //Add this author to the database and assign them to the book
            string NewAuthor = Request.Form["newauthor"];

            _context.Authors.Add(new Models.Authors
            {
                Author = NewAuthor,
                Ownerid = Book.Ownerid
            });

            _context.SaveChanges();

            var qryNewAuthor = from a in _context.Authors
                               where a.Author.Equals(NewAuthor) && a.Ownerid.Equals(Book.Ownerid)
                               select a;

            var theAuthor = qryNewAuthor.FirstOrDefault();

            if (theAuthor != null)
            {
                AssignedAuthors.Add(new Author
                {
                    AuthorID = theAuthor.Authorid,
                    Name = theAuthor.Author,
                    Ownerid = Book.Ownerid
                });

                AssignedAuthors.Sort((a, b) => a.Name.CompareTo(b.Name));
            }
        }
    }
}
