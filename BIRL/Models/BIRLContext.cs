using Microsoft.EntityFrameworkCore.Diagnostics;

namespace BIRL.Models;

public partial class BIRLContext : DbContext
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
        optionsBuilder.ConfigureWarnings(warnings =>
        warnings.Ignore([CoreEventId.RowLimitingOperationWithoutOrderByWarning]));
        optionsBuilder.EnableSensitiveDataLogging();
    }

    public BIRLContext()
    {
    }

    public BIRLContext(DbContextOptions<BIRLContext> options)
        : base(options)
    {
    }
    public virtual DbSet<ActivityLog> ActivityLogs { get; set; }
    public virtual DbSet<Author> Authors { get; set; }
    public virtual DbSet<BirlTitlesandauthor> BirlTitlesandauthors { get; set; }
    public virtual DbSet<Option> Options { get; set; }
    public virtual DbSet<Book> Books { get; set; }
    public virtual DbSet<Booksauthorslink> Booksauthorslinks { get; set; }
    public virtual DbSet<Booksgenrelink> Booksgenrelinks { get; set; }
    public virtual DbSet<Bookslistslink> Bookslistslinks { get; set; }
    public virtual DbSet<FilterGroup> FilterGroups { get; set; }
    public virtual DbSet<Filter> Filters { get; set; }
    public virtual DbSet<Sort> Sorts { get; set; }
    public virtual DbSet<Genre> Genres { get; set; }
    public virtual DbSet<List> Lists { get; set; }
    public virtual DbSet<ListsQty> ListsQtys { get; set; }
    public virtual DbSet<BirlBooksbylistandrank> BirlBooksbylistandranks { get; set; }
    public virtual DbSet<GenreBooks> GenreBooks { get; set; }
    public virtual DbSet<AuthorBooks> AuthorBooks { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("BIRL")
            .UseCollation("USING_NLS_COMP");

        modelBuilder.Entity<ActivityLog>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_LOG");

            entity.ToTable("ACTIVITY_LOG");

            entity.Property(e => e.Id)
                .HasPrecision(10)
                .HasColumnName("ID");
            entity.Property(e => e.Entry)
                .HasMaxLength(2048)
                .IsUnicode(false)
                .HasColumnName("ENTRY");
            entity.Property(e => e.LogDate)
                .ValueGeneratedOnAdd()
                .HasColumnType("DATE")
                .HasColumnName("LOG_DATE");
            entity.Property(e => e.Moddate)
                .ValueGeneratedOnAdd()
                .HasColumnType("DATE")
                .HasColumnName("MODDATE");
            entity.Property(e => e.Status)
                .HasMaxLength(2048)
                .IsUnicode(false)
                .HasColumnName("STATUS");
        });

        modelBuilder.Entity<Author>(entity =>
        {
            entity.HasKey(e => new { e.Authorid, e.Ownerid }).HasName("PK_AUTHORID");

            entity.ToTable("AUTHORS");

            entity.HasIndex(e => new { e.Authorname, e.Ownerid }, "UK_AUTHOR").IsUnique();

            entity.Property(e => e.Authorid)
                .HasPrecision(10)
                .HasColumnName("AUTHORID")
                .ValueGeneratedOnAdd();
            entity.Property(e => e.Ownerid)
                .HasMaxLength(256)
                .HasColumnName("OWNERID")
                .ValueGeneratedNever();
            entity.Property(e => e.Authorname)
                .IsRequired()
                .HasMaxLength(255)
                .HasColumnName("AUTHORNAME");
            entity.Property(e => e.Born)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("BORN");
            entity.Property(e => e.Createdate)
                .ValueGeneratedOnAdd()
                .HasDefaultValueSql("sysdate\n")
                .ValueGeneratedOnAdd()
                .HasColumnType("DATE")
                .HasColumnName("CREATEDATE");
            entity.Property(e => e.Description)
                .HasColumnType("NCLOB")
                .HasColumnName("DESCRIPTION");
            entity.Property(e => e.Died)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("DIED");
            entity.Property(e => e.Moddate)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("sysdate\n")
                .HasColumnType("DATE")
                .HasColumnName("MODDATE");
            entity.Property(e => e.Aka)
                .HasMaxLength(255)
                .HasColumnName("AKA");
            entity.Property(e => e.Role)
                .HasMaxLength(20)
                .HasColumnName("ROLE");
        });

        modelBuilder.Entity<BirlTitlesandauthor>(entity =>
        {
            entity.ToView("BIRL_TITLESANDAUTHORS");
            entity.HasKey(e => new { e.Bookid, e.Ownerid });
            entity.Property(e => e.Acquired)
                .HasColumnType("DATE")
                .HasColumnName("ACQUIRED");
            entity.Property(e => e.Age)
                .HasPrecision(10)
                .HasColumnName("AGE");
            entity.Property(e => e.Authorname)
                .IsUnicode(false)
                .HasColumnName("AUTHORNAME");
            entity.Property(e => e.Bookid)
                .HasPrecision(10)
                .HasColumnName("BOOKID");
            entity.Property(e => e.Comments)
                .HasMaxLength(1000)
                .HasColumnName("COMMENTS");
            entity.Property(e => e.Createdate)
                .HasColumnType("DATE")
                .HasColumnName("CREATEDATE");
            entity.Property(e => e.Description)
                .HasColumnType("NCLOB")
                .HasColumnName("DESCRIPTION");
            entity.Property(e => e.Edition)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("EDITION");
            entity.Property(e => e.Firstpublished)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("FIRSTPUBLISHED");
            entity.Property(e => e.Genre)
                .IsUnicode(false)
                .HasColumnName("GENRE");
            entity.Property(e => e.Hardcover)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("HARDCOVER");
            entity.Property(e => e.Isbn)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("ISBN");
            entity.Property(e => e.Kindle)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("KINDLE");
            entity.Property(e => e.Moddate)
                .HasColumnType("DATE")
                .HasColumnName("MODDATE");
            entity.Property(e => e.Nook)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("NOOK");
            entity.Property(e => e.Numlists)
                .HasPrecision(10)
                .HasColumnName("NUMLISTS");
            entity.Property(e => e.Ownerid)
                .IsRequired()
                .HasMaxLength(256)
                .HasColumnName("OWNERID");
            entity.Property(e => e.Paperback)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("PAPERBACK");
            entity.Property(e => e.PreviewUrl)
                .HasMaxLength(1024)
                .IsUnicode(false)
                .HasColumnName("PREVIEW_URL");
            entity.Property(e => e.Published)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PUBLISHED");
            entity.Property(e => e.Read)
                .HasColumnType("DATE")
                .HasColumnName("READ");
            entity.Property(e => e.ThumbnailUrl)
                .HasMaxLength(1024)
                .IsUnicode(false)
                .HasColumnName("THUMBNAIL_URL");
            entity.Property(e => e.BookCover)
                .HasColumnType("BLOB")
                .HasColumnName("BOOK_COVER");
            entity.Property(e => e.Title)
                .IsRequired()
                .HasMaxLength(255)
                .HasColumnName("TITLE");
        });

        modelBuilder.Entity<Book>(entity =>
        {
            entity.HasKey(e => new { e.Bookid, e.Ownerid }).HasName("PK_BOOKID");

            entity.ToTable("BOOKS");

            entity.HasIndex(e => new { e.Title, e.Ownerid }, "IDX_TITLE");

            entity.Property(e => e.Bookid)
                .HasPrecision(10)
                .ValueGeneratedOnAdd()
                .HasColumnName("BOOKID");
            entity.Property(e => e.Ownerid)
                .HasMaxLength(256)
                .HasColumnName("OWNERID")
                .ValueGeneratedNever();
            entity.Property(e => e.Acquired)
                .HasColumnType("DATE")
                .HasColumnName("ACQUIRED");
            entity.Property(e => e.BookCover)
                .HasColumnType("BLOB")
                .HasColumnName("BOOK_COVER");
            entity.Property(e => e.BookCoverSize)
                .HasPrecision(10)
                .HasComputedColumnSql("\"SYS\".\"DBMS_LOB\".\"GETLENGTH\"(\"BOOK_COVER\")", false)
                .HasColumnName("BOOK_COVER_SIZE");
            entity.Property(e => e.Comments)
                .HasMaxLength(1000)
                .HasColumnName("COMMENTS");
            entity.Property(e => e.Createdate)
                .ValueGeneratedOnAdd()
                .HasDefaultValueSql("sysdate ")
                .HasColumnType("DATE")
                .HasColumnName("CREATEDATE");
            entity.Property(e => e.Description)
                .HasColumnType("NCLOB")
                .HasColumnName("DESCRIPTION");
            entity.Property(e => e.Edition)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("EDITION");
            entity.Property(e => e.Firstpublished)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("FIRSTPUBLISHED");
            entity.Property(e => e.Hardcover)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("HARDCOVER");
            entity.Property(e => e.Isbn)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("ISBN");
            entity.Property(e => e.Kindle)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("KINDLE");
            entity.Property(e => e.Moddate)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("sysdate ")
                .HasColumnType("DATE")
                .HasColumnName("MODDATE");
            entity.Property(e => e.Nook)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("NOOK");
            entity.Property(e => e.Paperback)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("PAPERBACK");
            entity.Property(e => e.PreviewUrl)
                .HasMaxLength(1024)
                .IsUnicode(false)
                .HasColumnName("PREVIEW_URL");
            entity.Property(e => e.Published)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PUBLISHED");
            entity.Property(e => e.Read)
                .HasColumnType("DATE")
                .HasColumnName("READ");
            entity.Property(e => e.ThumbnailUrl)
                .HasMaxLength(1024)
                .IsUnicode(false)
                .HasColumnName("THUMBNAIL_URL");
            entity.Property(e => e.Title)
                .IsRequired()
                .HasMaxLength(255)
                .HasColumnName("TITLE");
        });

        modelBuilder.Entity<Booksauthorslink>(entity =>
        {
            entity.HasKey(e => new { e.Bookid, e.Authorid, e.Ownerid }).HasName("PK_BOOKSAUTHORS");

            entity.ToTable("BOOKSAUTHORSLINK");

            entity.Property(e => e.Bookid)
                .HasPrecision(10)
                .HasColumnName("BOOKID");
            entity.Property(e => e.Authorid)
                .HasPrecision(10)
                .HasColumnName("AUTHORID");
            entity.Property(e => e.Ownerid)
                .HasMaxLength(256)
                .HasColumnName("OWNERID");
            entity.Property(e => e.Createdate)
                .ValueGeneratedOnAdd()
                .HasDefaultValueSql("sysdate\n")
                .HasColumnType("DATE")
                .HasColumnName("CREATEDATE");

            entity.HasOne(d => d.Author).WithMany(p => p.Booksauthorslinks)
                .HasForeignKey(d => new { d.Authorid, d.Ownerid })
                .HasConstraintName("FK_BOOK_AUTHOR");

            entity.HasOne(d => d.Book).WithMany(p => p.Booksauthorslinks)
                .HasForeignKey(d => new { d.Bookid, d.Ownerid })
                .HasConstraintName("FK_AUTHOR_BOOK");
        });

        modelBuilder.Entity<Booksgenrelink>(entity =>
        {
            entity.HasKey(e => new { e.Bookid, e.Genreid, e.Ownerid }).HasName("PK_GENRELINK");

            entity.ToTable("BOOKSGENRELINK");

            entity.Property(e => e.Bookid)
                .HasPrecision(10)
                .HasColumnName("BOOKID");
            entity.Property(e => e.Genreid)
                .HasPrecision(10)
                .HasColumnName("GENREID");
            entity.Property(e => e.Ownerid)
                .HasMaxLength(256)
                .HasColumnName("OWNERID");
            entity.Property(e => e.Createdate)
                .ValueGeneratedOnAdd()
                .HasDefaultValueSql("sysdate\n")
                .HasColumnType("DATE")
                .HasColumnName("CREATEDATE");

            entity.HasOne(d => d.Book).WithMany(p => p.Booksgenrelinks)
                .HasForeignKey(d => new { d.Bookid, d.Ownerid })
                .HasConstraintName("FK_GENRE_BOOK");

            entity.HasOne(d => d.Genre).WithMany(p => p.Booksgenrelinks)
                .HasForeignKey(d => new { d.Genreid, d.Ownerid })
                .HasConstraintName("FK_BOOK_GENRE");
        });

        modelBuilder.Entity<Bookslistslink>(entity =>
        {
            entity.HasKey(e => new { e.Bookid, e.Listid, e.Ownerid }).HasName("PK_LISTSLINK");

            entity.ToTable("BOOKSLISTSLINK");

            entity.Property(e => e.Bookid)
                .HasPrecision(10)
                .HasColumnName("BOOKID");
            entity.Property(e => e.Listid)
                .HasPrecision(10)
                .HasColumnName("LISTID");
            entity.Property(e => e.Ownerid)
                .HasMaxLength(256)
                .HasColumnName("OWNERID");
            entity.Property(e => e.Createdate)
                .ValueGeneratedOnAdd()
                .HasDefaultValueSql("sysdate\n")
                .HasColumnType("DATE")
                .HasColumnName("CREATEDATE");
            entity.Property(e => e.Moddate)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("sysdate\n")
                .HasColumnType("DATE")
                .HasColumnName("MODDATE");
            entity.Property(e => e.Rank)
                .HasPrecision(10)
                .HasColumnName("RANK");

            entity.HasOne(d => d.Book).WithMany(p => p.Bookslistslinks)
                .HasForeignKey(d => new { d.Bookid, d.Ownerid })
                .HasConstraintName("FK_LIST_BOOK");

            entity.HasOne(d => d.List).WithMany(p => p.Bookslistslinks)
                .HasForeignKey(d => new { d.Listid, d.Ownerid })
                .HasConstraintName("FK_BOOK_LIST");
        });

        modelBuilder.Entity<Filter>(entity =>
        {
            entity.HasKey(e => new { e.Filterid, e.Groupid, e.Ownerid });

            entity.ToTable("FILTERS");

            entity.Property(e => e.Filterid)
                .HasPrecision(10)
                .ValueGeneratedOnAdd()
                .HasColumnName("FILTERID");
            entity.Property(e => e.Groupid)
                .HasPrecision(10)
                .ValueGeneratedNever()
                .HasColumnName("GROUPID");
            entity.Property(e => e.Ownerid)
                .HasMaxLength(256)
                .IsUnicode(false)
                .ValueGeneratedNever()
                .HasColumnName("OWNERID");
            entity.Property(e => e.Createdate)
                .ValueGeneratedOnAdd()
                .HasDefaultValueSql("sysdate\n")
                .HasColumnType("DATE")
                .HasColumnName("CREATEDATE");
            entity.Property(e => e.Description)
                .IsRequired()
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("DESCRIPTION");
            entity.Property(e => e.Moddate)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("sysdate\n")
                .HasColumnType("DATE")
                .HasColumnName("MODDATE");
            entity.Property(e => e.Query)
                .IsRequired()
                .HasMaxLength(2048)
                .IsUnicode(false)
                .HasColumnName("QUERY");
            entity.Property(e => e.SortOrder)
                .HasPrecision(10)
                .HasColumnName("SORT_ORDER");

            entity.HasOne(d => d.FilterGroup).WithMany(p => p.Filters)
                .HasForeignKey(d => new { d.Groupid, d.Ownerid })
                .HasConstraintName("FK_FILTERS_GROUPS");
        });

        modelBuilder.Entity<FilterGroup>(entity =>
        {
            entity.HasKey(e => new { e.Groupid, e.Ownerid });

            entity.ToTable("FILTER_GROUPS");

            entity.Property(e => e.Groupid)
                .HasPrecision(10)
                .ValueGeneratedOnAdd()
                .HasColumnName("GROUPID");
            entity.Property(e => e.Ownerid)
                .HasMaxLength(256)
                .IsUnicode(false)
                .ValueGeneratedNever()
                .HasColumnName("OWNERID");
            entity.Property(e => e.Createdate)
                .ValueGeneratedOnAdd()
                .HasDefaultValueSql("sysdate\n")
                .HasColumnType("DATE")
                .HasColumnName("CREATEDATE");
            entity.Property(e => e.GroupName)
                .IsRequired()
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("GROUP_NAME");
            entity.Property(e => e.Moddate)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("sysdate\n")
                .HasColumnType("DATE")
                .HasColumnName("MODDATE");
            entity.Property(e => e.SortOrder)
                .HasPrecision(10)
                .HasColumnName("SORT_ORDER");
        });

        modelBuilder.Entity<Genre>(entity =>
        {
            entity.HasKey(e => new { e.Genreid, e.Ownerid }).HasName("PK_GENRE");

            entity.ToTable("GENRES");

            entity.HasIndex(e => new { e.Genrename, e.Ownerid }, "UK_GENRE").IsUnique();

            entity.Property(e => e.Genreid)
                .HasPrecision(10)
                .ValueGeneratedOnAdd()
                .HasColumnName("GENREID");
            entity.Property(e => e.Ownerid)
                .HasMaxLength(256)
                .ValueGeneratedNever()
                .HasColumnName("OWNERID");
            entity.Property(e => e.Createdate)
                .ValueGeneratedOnAdd()
                .HasDefaultValueSql("sysdate\n")
                .HasColumnType("DATE")
                .HasColumnName("CREATEDATE");
            entity.Property(e => e.Genrename)
                .IsRequired()
                .HasMaxLength(35)
                .IsUnicode(false)
                .HasColumnName("GENRENAME");
            entity.Property(e => e.Moddate)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("sysdate\n")
                .HasColumnType("DATE")
                .HasColumnName("MODDATE");
        });

        modelBuilder.Entity<List>(entity =>
        {
            entity.HasKey(e => new { e.Listid, e.Ownerid }).HasName("PK_LISTID");

            entity.ToTable("LISTS");

            entity.HasIndex(e => new { e.Listname, e.Ownerid }, "IDX_LISTNAME").IsUnique();

            entity.Property(e => e.Listid)
                .HasPrecision(10)
                .ValueGeneratedOnAdd()
                .HasColumnName("LISTID");
            entity.Property(e => e.Ownerid)
                .HasMaxLength(256)
                .ValueGeneratedNever()
                .HasColumnName("OWNERID");
            entity.Property(e => e.Comments)
                .HasMaxLength(2048)
                .IsUnicode(false)
                .HasColumnName("COMMENTS");
            entity.Property(e => e.Createdate)
                .ValueGeneratedOnAdd()
                .HasDefaultValueSql("sysdate\n")
                .ValueGeneratedOnAdd()
                .HasColumnType("DATE")
                .HasColumnName("CREATEDATE");
            entity.Property(e => e.Description)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("DESCRIPTION");
            entity.Property(e => e.Importance)
                .HasPrecision(10)
                .HasColumnName("IMPORTANCE");
            entity.Property(e => e.Listname)
                .IsRequired()
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("LISTNAME");
            entity.Property(e => e.Listurl)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("LISTURL");
            entity.Property(e => e.Moddate)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("sysdate\n")
                .HasColumnType("DATE")
                .HasColumnName("MODDATE");
            entity.Property(e => e.Status)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("STATUS");
            entity.Property(e => e.YearRanks)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("YEAR_RANKS");
        });

        modelBuilder.Entity<ListsQty>(entity =>
        {
            entity.HasKey(e => new { e.Listid, e.Rank, e.Ownerid }).HasName("PK_LISTRANK");

            entity.ToTable("LISTS_QTY");

            entity.Property(e => e.Listid)
                .HasPrecision(10)
                .HasColumnName("LISTID");
            entity.Property(e => e.Rank)
                .HasPrecision(10)
                .HasColumnName("RANK");
            entity.Property(e => e.Ownerid)
                .HasMaxLength(256)
                .HasColumnName("OWNERID");
            entity.Property(e => e.Qty)
                .HasPrecision(10)
                .HasColumnName("QTY");

            entity.HasOne(d => d.List).WithMany(p => p.ListsQtys)
                .HasForeignKey(d => new { d.Listid, d.Ownerid })
                .HasConstraintName("FK_QTY_LIST");
        });

        modelBuilder.Entity<Option>(entity =>
        {
            entity.HasKey(e => new { e.Configcategory, e.ConfigKey, e.Ownerid });

            entity.ToTable("OPTIONS");

            entity.Property(e => e.Configcategory)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("CONFIGCATEGORY");
            entity.Property(e => e.ConfigKey)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("CONFIG_KEY");
            entity.Property(e => e.Ownerid)
                .HasMaxLength(256)
                .HasColumnName("OWNERID");
            entity.Property(e => e.ConfigValue)
                .HasMaxLength(2048)
                .IsUnicode(false)
                .HasColumnName("CONFIG_VALUE");
            entity.Property(e => e.Createdate)
                .ValueGeneratedOnAdd()
                .HasDefaultValueSql("sysdate\n")
                .HasColumnType("DATE")
                .HasColumnName("CREATEDATE");
            entity.Property(e => e.Moddate)
                .ValueGeneratedOnAdd()
                .HasDefaultValueSql("sysdate\n")
                .HasColumnType("DATE")
                .HasColumnName("MODDATE");
        });

        modelBuilder.Entity<Sort>(entity =>
        {
            entity.HasKey(e => new { e.Sortcol, e.Ownerid });

            entity.ToTable("SORT");

            entity.Property(e => e.Sortcol)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("SORTCOL");
            entity.Property(e => e.Ownerid)
                .HasMaxLength(256)
                .HasColumnName("OWNERID");
            entity.Property(e => e.AscOrder)
                .IsRequired()
                .HasMaxLength(2048)
                .IsUnicode(false)
                .HasColumnName("ASC_ORDER");
            entity.Property(e => e.Colorder)
                .HasPrecision(10)
                .HasColumnName("COLORDER");
            entity.Property(e => e.Createdate)
                .ValueGeneratedOnAdd()
                .HasDefaultValueSql("sysdate\n")
                .HasColumnType("DATE")
                .HasColumnName("CREATEDATE");
            entity.Property(e => e.DescOrder)
                .IsRequired()
                .HasMaxLength(2048)
                .IsUnicode(false)
                .HasColumnName("DESC_ORDER");
            entity.Property(e => e.Moddate)
                .ValueGeneratedOnAdd()
                .HasDefaultValueSql("sysdate\n")
                .HasColumnType("DATE")
                .HasColumnName("MODDATE");
        });

        modelBuilder.Entity<BirlBooksbylistandrank>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("BIRL_BOOKSBYLISTANDRANK");

            entity.Property(e => e.Description)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("DESCRIPTION");
            entity.Property(e => e.Listid)
                .HasPrecision(10)
                .HasColumnName("LISTID");
            entity.Property(e => e.Listname)
                .IsRequired()
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("LISTNAME");
            entity.Property(e => e.Numbooks)
                .HasColumnType("NUMBER")
                .HasColumnName("NUMBOOKS");
            entity.Property(e => e.Ownerid)
                .IsRequired()
                .HasMaxLength(256)
                .HasColumnName("OWNERID");
            entity.Property(e => e.Qty)
                .HasPrecision(10)
                .HasColumnName("QTY");
            entity.Property(e => e.Rank)
                .HasColumnType("NUMBER")
                .HasColumnName("RANK");
            entity.Property(e => e.YearRanks)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("YEAR_RANKS");
        });


        modelBuilder.Entity<GenreBooks>().HasNoKey();

        modelBuilder.Entity<AuthorBooks>().HasNoKey();

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
