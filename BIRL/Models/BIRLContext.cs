using Microsoft.EntityFrameworkCore;

namespace BIRL.Models
{
    public partial class BIRLContext : DbContext
    {
        public BIRLContext()
        {
        }

        public BIRLContext(DbContextOptions<BIRLContext> options)
            : base(options)
        {
        }

        public virtual DbSet<Authors> Authors { get; set; }
        public virtual DbSet<BirlAuthorsNumbooks> BirlAuthorsNumbooks { get; set; }
        public virtual DbSet<BirlAuthorsWithoutBooks> BirlAuthorsWithoutBooks { get; set; }
        public virtual DbSet<BirlBooks> BirlBooks { get; set; }
        public virtual DbSet<BirlBooksListsReport> BirlBooksListsReport { get; set; }
        public virtual DbSet<BirlDuplicateIsbnReport> BirlDuplicateIsbnReport { get; set; }
        public virtual DbSet<BirlDuplicateTitles> BirlDuplicateTitles { get; set; }
        public virtual DbSet<BirlLists> BirlLists { get; set; }
        public virtual DbSet<BirlTitlesandauthors> BirlTitlesandauthors { get; set; }
        public virtual DbSet<Birlconfig> Birlconfig { get; set; }
        public virtual DbSet<Books> Books { get; set; }
        public virtual DbSet<Booksauthorslink> Booksauthorslink { get; set; }
        public virtual DbSet<Booksgenrelink> Booksgenrelink { get; set; }
        public virtual DbSet<Bookslistslink> Bookslistslink { get; set; }
        public virtual DbSet<Filters> Filters { get; set; }
        public virtual DbSet<Genres> Genres { get; set; }
        public virtual DbSet<Lists> Lists { get; set; }

//        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
//        {
//            if (!optionsBuilder.IsConfigured)
//            {
//#warning To protect potentially sensitive information in your connection string, you should move it out of source code. See http://go.microsoft.com/fwlink/?LinkId=723263 for guidance on storing connection strings.
//                optionsBuilder.UseOracle("User Id=birl;Password=books220;Data Source=pdbdev2;");
//            }
//        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasAnnotation("Relational:DefaultSchema", "BIRL");

            modelBuilder.Entity<Authors>(entity =>
            {
                entity.HasKey(e => new { e.Authorid, e.Ownerid })
                    .HasName("PK_AUTHORID");

                entity.ToTable("AUTHORS");

                entity.Property(e => e.Authorid)
                    .HasColumnName("AUTHORID")
                    .ValueGeneratedOnAdd();

                entity.Property(e => e.Ownerid)
                    .HasColumnName("OWNERID")
                    .HasMaxLength(256);

                entity.Property(e => e.Author)
                    .IsRequired()
                    .HasColumnName("AUTHOR")
                    .HasMaxLength(255)
                    .ValueGeneratedOnAdd();

                entity.Property(e => e.Born)
                    .HasColumnName("BORN")
                    .HasMaxLength(25)
                    .IsUnicode(false);

                entity.Property(e => e.Description)
                    .HasColumnName("DESCRIPTION")
                    .HasColumnType("NCLOB");

                entity.Property(e => e.Died)
                    .HasColumnName("DIED")
                    .HasMaxLength(25)
                    .IsUnicode(false);

                entity.Property(e => e.Moddate)
                    .HasColumnName("MODDATE")
                    .HasColumnType("DATE")
                    .ValueGeneratedOnAdd();
            });

            modelBuilder.Entity<BirlAuthorsNumbooks>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("BIRL_AUTHORS_NUMBOOKS");

                entity.Property(e => e.Author)
                    .IsRequired()
                    .HasColumnName("AUTHOR")
                    .HasMaxLength(255);

                entity.Property(e => e.Authorid).HasColumnName("AUTHORID");

                entity.Property(e => e.Have)
                    .HasColumnName("HAVE")
                    .HasColumnType("NUMBER");

                entity.Property(e => e.Numbooks)
                    .HasColumnName("NUMBOOKS")
                    .HasColumnType("NUMBER");

                entity.Property(e => e.Ownerid)
                    .IsRequired()
                    .HasColumnName("OWNERID")
                    .HasMaxLength(256);

                entity.Property(e => e.Read)
                    .HasColumnName("READ")
                    .HasColumnType("NUMBER");
            });

            modelBuilder.Entity<BirlAuthorsWithoutBooks>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("BIRL_AUTHORS_WITHOUT_BOOKS");

                entity.Property(e => e.Author)
                    .IsRequired()
                    .HasColumnName("AUTHOR")
                    .HasMaxLength(255);

                entity.Property(e => e.Authorid).HasColumnName("AUTHORID");

                entity.Property(e => e.Moddate)
                    .HasColumnName("MODDATE")
                    .HasColumnType("DATE");

                entity.Property(e => e.Ownerid)
                    .IsRequired()
                    .HasColumnName("OWNERID")
                    .HasMaxLength(256);
            });

            modelBuilder.Entity<BirlBooks>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("BIRL_BOOKS");

                entity.Property(e => e.Acquired)
                    .HasColumnName("ACQUIRED")
                    .HasColumnType("DATE");

                entity.Property(e => e.Author)
                    .HasColumnName("AUTHOR")
                    .IsUnicode(false);

                entity.Property(e => e.Bookid).HasColumnName("BOOKID");

                entity.Property(e => e.Comments)
                    .HasColumnName("COMMENTS")
                    .HasMaxLength(1000);

                entity.Property(e => e.Description).HasColumnName("DESCRIPTION");

                entity.Property(e => e.Edition)
                    .HasColumnName("EDITION")
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.Firstpublished)
                    .HasColumnName("FIRSTPUBLISHED")
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.Genre)
                    .HasColumnName("GENRE")
                    .IsUnicode(false);

                entity.Property(e => e.Hardcover)
                    .HasColumnName("HARDCOVER")
                    .HasMaxLength(10)
                    .IsUnicode(false);

                entity.Property(e => e.Have)
                    .HasColumnName("HAVE")
                    .HasMaxLength(1)
                    .IsUnicode(false);

                entity.Property(e => e.Isbn)
                    .HasColumnName("ISBN")
                    .HasMaxLength(30)
                    .IsUnicode(false);

                entity.Property(e => e.Kindle)
                    .HasColumnName("KINDLE")
                    .HasMaxLength(10)
                    .IsUnicode(false);

                entity.Property(e => e.Moddate)
                    .HasColumnName("MODDATE")
                    .HasColumnType("DATE");

                entity.Property(e => e.Nook)
                    .HasColumnName("NOOK")
                    .HasMaxLength(10)
                    .IsUnicode(false);

                entity.Property(e => e.Ownerid)
                    .IsRequired()
                    .HasColumnName("OWNERID")
                    .HasMaxLength(256);

                entity.Property(e => e.Paperback)
                    .HasColumnName("PAPERBACK")
                    .HasMaxLength(10)
                    .IsUnicode(false);

                entity.Property(e => e.PreviewUrl)
                    .HasColumnName("PREVIEW_URL")
                    .HasMaxLength(1024)
                    .IsUnicode(false);

                entity.Property(e => e.Published)
                    .HasColumnName("PUBLISHED")
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.Read)
                    .HasColumnName("READ")
                    .HasColumnType("DATE");

                entity.Property(e => e.ThumbnailUrl)
                    .HasColumnName("THUMBNAIL_URL")
                    .HasMaxLength(1024)
                    .IsUnicode(false);

                entity.Property(e => e.Title)
                    .IsRequired()
                    .HasColumnName("TITLE")
                    .HasMaxLength(255);
            });

            modelBuilder.Entity<BirlBooksListsReport>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("BIRL_BOOKS_LISTS_REPORT");

                entity.Property(e => e.Author)
                    .HasColumnName("AUTHOR")
                    .IsUnicode(false);

                entity.Property(e => e.Bookid).HasColumnName("BOOKID");

                entity.Property(e => e.Firstpublished)
                    .HasColumnName("FIRSTPUBLISHED")
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.Have)
                    .HasColumnName("HAVE")
                    .HasMaxLength(1)
                    .IsUnicode(false);

                entity.Property(e => e.Numlists)
                    .HasColumnName("NUMLISTS")
                    .HasColumnType("NUMBER");

                entity.Property(e => e.Ownerid)
                    .IsRequired()
                    .HasColumnName("OWNERID")
                    .HasMaxLength(256);

                entity.Property(e => e.Read)
                    .HasColumnName("READ")
                    .HasMaxLength(1)
                    .IsUnicode(false);

                entity.Property(e => e.Title)
                    .IsRequired()
                    .HasColumnName("TITLE")
                    .HasMaxLength(255);
            });

            modelBuilder.Entity<BirlDuplicateIsbnReport>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("BIRL_DUPLICATE_ISBN_REPORT");

                entity.Property(e => e.Author)
                    .HasColumnName("AUTHOR")
                    .IsUnicode(false);

                entity.Property(e => e.Bookid).HasColumnName("BOOKID");

                entity.Property(e => e.Isbn)
                    .HasColumnName("ISBN")
                    .HasMaxLength(30)
                    .IsUnicode(false);

                entity.Property(e => e.Ownerid)
                    .IsRequired()
                    .HasColumnName("OWNERID")
                    .HasMaxLength(256);

                entity.Property(e => e.Title)
                    .IsRequired()
                    .HasColumnName("TITLE")
                    .HasMaxLength(255);
            });

            modelBuilder.Entity<BirlDuplicateTitles>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("BIRL_DUPLICATE_TITLES");

                entity.Property(e => e.Acquired)
                    .HasColumnName("ACQUIRED")
                    .HasColumnType("DATE");

                entity.Property(e => e.Author)
                    .HasColumnName("AUTHOR")
                    .IsUnicode(false);

                entity.Property(e => e.Bookid).HasColumnName("BOOKID");

                entity.Property(e => e.Edition)
                    .HasColumnName("EDITION")
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.Firstpublished)
                    .HasColumnName("FIRSTPUBLISHED")
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.Isbn)
                    .HasColumnName("ISBN")
                    .HasMaxLength(30)
                    .IsUnicode(false);

                entity.Property(e => e.Ownerid)
                    .IsRequired()
                    .HasColumnName("OWNERID")
                    .HasMaxLength(256);

                entity.Property(e => e.Title)
                    .IsRequired()
                    .HasColumnName("TITLE")
                    .HasMaxLength(255);
            });

            modelBuilder.Entity<BirlLists>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("BIRL_LISTS");

                entity.Property(e => e.Description)
                    .HasColumnName("DESCRIPTION")
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.Listurl)
                    .HasColumnName("LISTURL")
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasColumnName("NAME")
                    .HasMaxLength(10)
                    .IsUnicode(false);

                entity.Property(e => e.Numbooks)
                    .HasColumnName("NUMBOOKS")
                    .HasColumnType("NUMBER");

                entity.Property(e => e.Ownerid)
                    .IsRequired()
                    .HasColumnName("OWNERID")
                    .HasMaxLength(256);
            });

            modelBuilder.Entity<BirlTitlesandauthors>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("BIRL_TITLESANDAUTHORS");

                entity.Property(e => e.Acquired)
                    .HasColumnName("ACQUIRED")
                    .HasColumnType("DATE");

                entity.Property(e => e.Age)
                    .HasColumnName("AGE")
                    .HasColumnType("NUMBER");

                entity.Property(e => e.Author)
                    .HasColumnName("AUTHOR")
                    .IsUnicode(false);

                entity.Property(e => e.Bookid).HasColumnName("BOOKID");

                entity.Property(e => e.Comments)
                    .HasColumnName("COMMENTS")
                    .HasMaxLength(1000);

                entity.Property(e => e.Description).HasColumnName("DESCRIPTION");

                entity.Property(e => e.Edition)
                    .HasColumnName("EDITION")
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.Firstpublished)
                    .HasColumnName("FIRSTPUBLISHED")
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.Genre)
                    .HasColumnName("GENRE")
                    .IsUnicode(false);

                entity.Property(e => e.Hardcover)
                    .HasColumnName("HARDCOVER")
                    .HasMaxLength(10)
                    .IsUnicode(false);

                entity.Property(e => e.Have)
                    .HasColumnName("HAVE")
                    .HasMaxLength(1)
                    .IsUnicode(false);

                entity.Property(e => e.Isbn)
                    .HasColumnName("ISBN")
                    .HasMaxLength(30)
                    .IsUnicode(false);

                entity.Property(e => e.Kindle)
                    .HasColumnName("KINDLE")
                    .HasMaxLength(10)
                    .IsUnicode(false);

                entity.Property(e => e.Moddate)
                    .HasColumnName("MODDATE")
                    .HasColumnType("DATE");

                entity.Property(e => e.Nook)
                    .HasColumnName("NOOK")
                    .HasMaxLength(10)
                    .IsUnicode(false);

                entity.Property(e => e.Numlists)
                    .HasColumnName("NUMLISTS")
                    .HasColumnType("NUMBER");

                entity.Property(e => e.Ownerid)
                    .IsRequired()
                    .HasColumnName("OWNERID")
                    .HasMaxLength(256);

                entity.Property(e => e.Paperback)
                    .HasColumnName("PAPERBACK")
                    .HasMaxLength(10)
                    .IsUnicode(false);

                entity.Property(e => e.PreviewUrl)
                    .HasColumnName("PREVIEW_URL")
                    .HasMaxLength(1024)
                    .IsUnicode(false);

                entity.Property(e => e.Published)
                    .HasColumnName("PUBLISHED")
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.Read)
                    .HasColumnName("READ")
                    .HasColumnType("DATE");

                entity.Property(e => e.ThumbnailUrl)
                    .HasColumnName("THUMBNAIL_URL")
                    .HasMaxLength(1024)
                    .IsUnicode(false);

                entity.Property(e => e.Title)
                    .IsRequired()
                    .HasColumnName("TITLE")
                    .HasMaxLength(255);
            });

            modelBuilder.Entity<Birlconfig>(entity =>
            {
                entity.HasKey(e => new { e.Configcategory, e.ConfigKey, e.Ownerid, e.Sortdir })
                    .HasName("PK_CONFIG");

                entity.ToTable("BIRLCONFIG");

                entity.Property(e => e.Configcategory)
                    .HasColumnName("CONFIGCATEGORY")
                    .HasMaxLength(25)
                    .IsUnicode(false);

                entity.Property(e => e.ConfigKey)
                    .HasColumnName("CONFIG_KEY")
                    .HasMaxLength(25)
                    .IsUnicode(false);

                entity.Property(e => e.Ownerid)
                    .HasColumnName("OWNERID")
                    .HasMaxLength(256)
                    .IsUnicode(false);

                entity.Property(e => e.Sortdir)
                    .HasColumnName("SORTDIR")
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasDefaultValueSql("'NA' ");

                entity.Property(e => e.ConfigValue)
                    .HasColumnName("CONFIG_VALUE")
                    .HasMaxLength(2048)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<Books>(entity =>
            {
                entity.HasKey(e => new { e.Bookid, e.Ownerid })
                    .HasName("PK_BOOKID");

                entity.ToTable("BOOKS");

                entity.HasIndex(e => new { e.Title, e.Ownerid })
                    .HasDatabaseName("IDX_TITLE");

                entity.Property(e => e.Bookid)
                    .HasColumnName("BOOKID")
                    .ValueGeneratedOnAdd();

                entity.Property(e => e.Ownerid)
                    .HasColumnName("OWNERID")
                    .HasMaxLength(256);

                entity.Property(e => e.Acquired)
                    .HasColumnName("ACQUIRED")
                    .HasColumnType("DATE");

                entity.Property(e => e.Comments)
                    .HasColumnName("COMMENTS")
                    .HasMaxLength(1000);

                entity.Property(e => e.Description)
                    .HasColumnName("DESCRIPTION")
                    .HasColumnType("NCLOB");

                entity.Property(e => e.Edition)
                    .HasColumnName("EDITION")
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.Firstpublished)
                    .HasColumnName("FIRSTPUBLISHED")
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.Hardcover)
                    .HasColumnName("HARDCOVER")
                    .HasMaxLength(10)
                    .IsUnicode(false);

                entity.Property(e => e.Isbn)
                    .HasColumnName("ISBN")
                    .HasMaxLength(30)
                    .IsUnicode(false);

                entity.Property(e => e.Kindle)
                    .HasColumnName("KINDLE")
                    .HasMaxLength(10)
                    .IsUnicode(false);

                entity.Property(e => e.Moddate)
                    .HasColumnName("MODDATE")
                    .HasColumnType("DATE")
                    .ValueGeneratedOnAdd();

                entity.Property(e => e.Nook)
                    .HasColumnName("NOOK")
                    .HasMaxLength(10)
                    .IsUnicode(false);

                entity.Property(e => e.Paperback)
                    .HasColumnName("PAPERBACK")
                    .HasMaxLength(10)
                    .IsUnicode(false);

                entity.Property(e => e.PreviewUrl)
                    .HasColumnName("PREVIEW_URL")
                    .HasMaxLength(1024)
                    .IsUnicode(false);

                entity.Property(e => e.Published)
                    .HasColumnName("PUBLISHED")
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.Read)
                    .HasColumnName("READ")
                    .HasColumnType("DATE");

                entity.Property(e => e.ThumbnailUrl)
                    .HasColumnName("THUMBNAIL_URL")
                    .HasMaxLength(1024)
                    .IsUnicode(false);

                entity.Property(e => e.Title)
                    .IsRequired()
                    .HasColumnName("TITLE")
                    .HasMaxLength(255)
                    .ValueGeneratedOnAdd();
            });

            modelBuilder.Entity<Booksauthorslink>(entity =>
            {
                entity.HasKey(e => new { e.Bookid, e.Authorid, e.Ownerid })
                    .HasName("PK_BOOKSAUTHORS");

                entity.ToTable("BOOKSAUTHORSLINK");

                entity.Property(e => e.Bookid).HasColumnName("BOOKID");

                entity.Property(e => e.Authorid).HasColumnName("AUTHORID");

                entity.Property(e => e.Ownerid)
                    .HasColumnName("OWNERID")
                    .HasMaxLength(256);

                entity.Property(e => e.Moddate)
                    .HasColumnName("MODDATE")
                    .HasColumnType("DATE")
                    .ValueGeneratedOnAdd();

                entity.HasOne(d => d.Authors)
                    .WithMany(p => p.Booksauthorslink)
                    .HasForeignKey(d => new { d.Authorid, d.Ownerid })
                    .HasConstraintName("FK_BOOK_AUTHOR");

                entity.HasOne(d => d.Books)
                    .WithMany(p => p.Booksauthorslink)
                    .HasForeignKey(d => new { d.Bookid, d.Ownerid })
                    .HasConstraintName("FK_AUTHOR_BOOK");
            });

            modelBuilder.Entity<Booksgenrelink>(entity =>
            {
                entity.HasKey(e => new { e.Bookid, e.Genreid, e.Ownerid })
                    .HasName("PK_GENRELINK");

                entity.ToTable("BOOKSGENRELINK");

                entity.Property(e => e.Bookid).HasColumnName("BOOKID");

                entity.Property(e => e.Genreid)
                    .HasColumnName("GENREID")
                    .HasMaxLength(25)
                    .IsUnicode(false);

                entity.Property(e => e.Ownerid)
                    .HasColumnName("OWNERID")
                    .HasMaxLength(256);

                entity.Property(e => e.Moddate)
                    .HasColumnName("MODDATE")
                    .HasColumnType("DATE")
                    .ValueGeneratedOnAdd();

                entity.HasOne(d => d.Books)
                    .WithMany(p => p.Booksgenrelink)
                    .HasForeignKey(d => new { d.Bookid, d.Ownerid })
                    .HasConstraintName("FK_GENRE_BOOK");

                entity.HasOne(d => d.Genres)
                    .WithMany(p => p.Booksgenrelink)
                    .HasForeignKey(d => new { d.Genreid, d.Ownerid })
                    .HasConstraintName("FK_BOOK_GENRE");
            });

            modelBuilder.Entity<Bookslistslink>(entity =>
            {
                entity.HasKey(e => new { e.Bookid, e.Listid, e.Ownerid })
                    .HasName("PK_LISTSLINK");

                entity.ToTable("BOOKSLISTSLINK");

                entity.Property(e => e.Bookid).HasColumnName("BOOKID");

                entity.Property(e => e.Listid)
                    .HasColumnName("LISTID")
                    .HasMaxLength(10)
                    .IsUnicode(false);

                entity.Property(e => e.Ownerid)
                    .HasColumnName("OWNERID")
                    .HasMaxLength(256);

                entity.Property(e => e.Moddate)
                    .HasColumnName("MODDATE")
                    .HasColumnType("DATE")
                    .ValueGeneratedOnAdd();

                entity.Property(e => e.Rank)
                    .HasColumnName("RANK")
                    .ValueGeneratedOnAdd();

                entity.HasOne(d => d.Books)
                    .WithMany(p => p.Bookslistslink)
                    .HasForeignKey(d => new { d.Bookid, d.Ownerid })
                    .HasConstraintName("FK_LIST_BOOK");

                entity.HasOne(d => d.Lists)
                    .WithMany(p => p.Bookslistslink)
                    .HasForeignKey(d => new { d.Listid, d.Ownerid })
                    .HasConstraintName("FK_BOOK_LIST");
            });

            modelBuilder.Entity<Filters>(entity =>
            {
                entity.HasKey(e => new { e.Description, e.Ownerid });

                entity.ToTable("FILTERS");

                entity.Property(e => e.Description)
                    .HasColumnName("DESCRIPTION")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.Ownerid)
                    .HasColumnName("OWNERID")
                    .HasMaxLength(256)
                    .IsUnicode(false);

                entity.Property(e => e.Filter)
                    .HasColumnName("FILTER")
                    .HasMaxLength(2048)
                    .IsUnicode(false);

                entity.Property(e => e.Filterid).HasColumnName("FILTERID");
            });

            modelBuilder.Entity<Genres>(entity =>
            {
                entity.HasKey(e => new { e.Genre, e.Ownerid })
                    .HasName("PK_GENRE");

                entity.ToTable("GENRES");

                entity.HasIndex(e => e.Genre)
                    .HasDatabaseName("IDX_GENRENAME")
                    .IsUnique();

                entity.Property(e => e.Genre)
                    .HasColumnName("GENRE")
                    .HasMaxLength(25)
                    .IsUnicode(false)
                    .ValueGeneratedOnAdd();

                entity.Property(e => e.Ownerid)
                    .HasColumnName("OWNERID")
                    .HasMaxLength(256);

                entity.Property(e => e.Moddate)
                    .HasColumnName("MODDATE")
                    .HasColumnType("DATE")
                    .ValueGeneratedOnAdd();
            });

            modelBuilder.Entity<Lists>(entity =>
            {
                entity.HasKey(e => new { e.Name, e.Ownerid })
                    .HasName("PK_LISTID");

                entity.ToTable("LISTS");

                entity.Property(e => e.Name)
                    .HasColumnName("NAME")
                    .HasMaxLength(10)
                    .IsUnicode(false);

                entity.Property(e => e.Ownerid)
                    .HasColumnName("OWNERID")
                    .HasMaxLength(256);

                entity.Property(e => e.Description)
                    .HasColumnName("DESCRIPTION")
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.Listurl)
                    .HasColumnName("LISTURL")
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.Moddate)
                    .HasColumnName("MODDATE")
                    .HasColumnType("DATE");
            });

            modelBuilder.HasSequence("ISEQ$$_115744");

            modelBuilder.HasSequence("ISEQ$$_115747");

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
