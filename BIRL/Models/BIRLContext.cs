namespace BIRL.Models;

public partial class BIRLContext : DbContext
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
#if DEBUG
        optionsBuilder.EnableSensitiveDataLogging();
#endif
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
    public virtual DbSet<BirlBook> BirlBooks { get; set; }
    public virtual DbSet<BirlBooksByAuthor> BirlBooksByAuthors { get; set; }
    public virtual DbSet<BirlTitlesandauthor> BirlTitlesandauthors { get; set; }
    public virtual DbSet<Birlconfig> Birlconfigs { get; set; }
    public virtual DbSet<Book> Books { get; set; }
    public virtual DbSet<Booksauthorslink> Booksauthorslinks { get; set; }
    public virtual DbSet<Booksgenrelink> Booksgenrelinks { get; set; }
    public virtual DbSet<Bookslistslink> Bookslistslinks { get; set; }
    public virtual DbSet<FilterGroup> FilterGroups { get; set; }
    public virtual DbSet<Filter> Filters { get; set; }
    public virtual DbSet<Sort> Sorts { get; set; }
    public virtual DbSet<Genre> Genres { get; set; }
    public virtual DbSet<List> Lists { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("BIRL")
            .UseCollation("USING_NLS_COMP");

        modelBuilder.Entity<ActivityLog>(entity =>
        {
            entity.ToTable("ACTIVITY_LOG");

            entity.Property(e => e.Id)
                .HasPrecision(10)
                .HasColumnName("ID");

            entity.Property(e => e.Entry)
                .HasMaxLength(2048)
                .IsUnicode(false)
                .ValueGeneratedOnAdd()
                .HasColumnName("ENTRY");

            entity.Property(e => e.LogDate)
                .HasColumnType("DATE")
                .ValueGeneratedOnAdd()
                .HasColumnName("LOG_DATE");

            entity.Property(e => e.Moddate)
                .HasColumnType("DATE")
                .ValueGeneratedOnAdd()
                .HasColumnName("MODDATE");

            entity.Property(e => e.Status)
                .HasMaxLength(2048)
                .IsUnicode(false)
                .ValueGeneratedOnAdd()
                .HasColumnName("STATUS");
        });

        modelBuilder.Entity<Author>(entity =>
        {
            entity.HasKey(e => new { e.Authorid, e.Ownerid })
                .HasName("PK_AUTHORID");

            entity.ToTable("AUTHORS");

            entity.Property(e => e.Authorid)
                .HasPrecision(10)
                .ValueGeneratedOnAdd()
                .HasColumnName("AUTHORID");

            entity.Property(e => e.Ownerid)
                .HasMaxLength(256)
                .ValueGeneratedOnAdd()
                .HasColumnName("OWNERID");

            entity.Property(e => e.Authorname)
                .IsRequired()
                .HasMaxLength(255)
                .ValueGeneratedOnAdd()
                .HasColumnName("AUTHORNAME");

            entity.Property(e => e.Born)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("BORN");

            entity.Property(e => e.Createdate)
                .HasColumnType("DATE")
                .ValueGeneratedOnAdd()
                .HasColumnName("CREATEDATE");

            entity.Property(e => e.Description)
                .HasColumnType("NCLOB")
                .HasColumnName("DESCRIPTION");

            entity.Property(e => e.Died)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("DIED");

            entity.Property(e => e.Moddate)
                .HasColumnType("DATE")
                .ValueGeneratedOnAdd()
                .HasColumnName("MODDATE");
        });

        modelBuilder.Entity<BirlBook>(entity =>
        {
            entity.HasNoKey();

            entity.ToView("BIRL_BOOKS");

            entity.Property(e => e.Acquired)
                .HasColumnType("DATE")
                .HasColumnName("ACQUIRED");

            entity.Property(e => e.Authorname)
                .IsUnicode(false)
                .HasColumnName("AUTHORNAME");

            entity.Property(e => e.Bookid)
                .HasPrecision(10)
                .HasColumnName("BOOKID");

            entity.Property(e => e.Createdate)
                .HasColumnType("DATE")
                .HasColumnName("CREATEDATE");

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
                .HasColumnName("HARDCOVER")
                .IsFixedLength();

            entity.Property(e => e.Isbn)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("ISBN");

            entity.Property(e => e.Kindle)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("KINDLE")
                .IsFixedLength();

            entity.Property(e => e.Moddate)
                .HasColumnType("DATE")
                .HasColumnName("MODDATE");

            entity.Property(e => e.Nook)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("NOOK")
                .IsFixedLength();

            entity.Property(e => e.Numlists)
                .HasColumnType("NUMBER")
                .HasColumnName("NUMLISTS");

            entity.Property(e => e.Ownerid)
                .IsRequired()
                .HasMaxLength(256)
                .HasColumnName("OWNERID");

            entity.Property(e => e.Paperback)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("PAPERBACK")
                .IsFixedLength();

            entity.Property(e => e.Published)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PUBLISHED");

            entity.Property(e => e.Read)
                .HasColumnType("DATE")
                .HasColumnName("READ");

            entity.Property(e => e.Title)
                .IsRequired()
                .HasMaxLength(255)
                .HasColumnName("TITLE");
        });

        modelBuilder.Entity<BirlBooksByAuthor>(entity =>
        {
            entity.HasNoKey();

            entity.ToView("BIRL_BOOKS_BY_AUTHOR");

            entity.Property(e => e.Authorid)
                .HasPrecision(10)
                .HasColumnName("AUTHORID");

            entity.Property(e => e.Authorname)
                .HasMaxLength(255)
                .HasColumnName("AUTHORNAME");

            entity.Property(e => e.Numacquired)
                .HasColumnType("NUMBER")
                .HasColumnName("NUMACQUIRED");

            entity.Property(e => e.Numbooks)
                .HasColumnType("NUMBER")
                .HasColumnName("NUMBOOKS");

            entity.Property(e => e.Numread)
                .HasColumnType("NUMBER")
                .HasColumnName("NUMREAD");

            entity.Property(e => e.Ownerid)
                .HasMaxLength(256)
                .HasColumnName("OWNERID");
        });

        modelBuilder.Entity<BirlTitlesandauthor>(entity =>
        {
            entity.HasNoKey();

            entity.ToView("BIRL_TITLESANDAUTHORS");

            entity.Property(e => e.Acquired)
                .HasColumnType("DATE")
                .HasColumnName("ACQUIRED");

            entity.Property(e => e.Age)
                .HasColumnType("NUMBER")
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

            entity.Property(e => e.Description).HasColumnName("DESCRIPTION");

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
                .HasColumnName("HARDCOVER")
                .IsFixedLength();

            entity.Property(e => e.Isbn)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("ISBN");

            entity.Property(e => e.Kindle)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("KINDLE")
                .IsFixedLength();

            entity.Property(e => e.Moddate)
                .HasColumnType("DATE")
                .HasColumnName("MODDATE");

            entity.Property(e => e.Nook)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("NOOK")
                .IsFixedLength();

            entity.Property(e => e.Numlists)
                .HasColumnType("NUMBER")
                .HasColumnName("NUMLISTS");

            entity.Property(e => e.Ownerid)
                .IsRequired()
                .HasMaxLength(256)
                .HasColumnName("OWNERID");

            entity.Property(e => e.Paperback)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("PAPERBACK")
                .IsFixedLength();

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

        modelBuilder.Entity<Birlconfig>(entity =>
        {
            entity.HasKey(e => new { e.Configcategory, e.ConfigKey, e.Ownerid, e.Sortdir })
                .HasName("PK_CONFIG");

            entity.ToTable("BIRLCONFIG");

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
                .IsUnicode(false)
                .ValueGeneratedOnAdd()
                .HasColumnName("OWNERID");

            entity.Property(e => e.Sortdir)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasColumnName("SORTDIR")
                .HasDefaultValueSql("'NA' ");

            entity.Property(e => e.ConfigValue)
                .HasMaxLength(2048)
                .IsUnicode(false)
                .HasColumnName("CONFIG_VALUE");

            entity.Property(e => e.Createdate)
                .HasColumnType("DATE")
                .ValueGeneratedOnAdd()
                .HasColumnName("CREATEDATE");

            entity.Property(e => e.Moddate)
                .HasColumnType("DATE")
                .ValueGeneratedOnAdd()
                .HasColumnName("MODDATE");
        });

        modelBuilder.Entity<Book>(entity =>
        {
            entity.HasKey(e => new { e.Bookid, e.Ownerid })
                .HasName("PK_BOOKID");

            entity.ToTable("BOOKS");

            entity.HasIndex(e => new { e.Title, e.Ownerid }, "IDX_TITLE");

            entity.Property(e => e.Bookid)
                .HasPrecision(10)
                .ValueGeneratedOnAdd()
                .HasColumnName("BOOKID");

            entity.Property(e => e.Ownerid)
                .HasMaxLength(256)
                .ValueGeneratedOnAdd()
                .HasColumnName("OWNERID");

            entity.Property(e => e.Acquired)
                .HasColumnType("DATE")
                .HasColumnName("ACQUIRED");

            entity.Property(e => e.Comments)
                .HasMaxLength(1000)
                .HasColumnName("COMMENTS");

            entity.Property(e => e.Createdate)
                .HasColumnType("DATE")
                .ValueGeneratedOnAdd()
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
                .HasColumnName("HARDCOVER")
                .IsFixedLength();

            entity.Property(e => e.Isbn)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("ISBN");

            entity.Property(e => e.Kindle)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("KINDLE")
                .IsFixedLength();

            entity.Property(e => e.Moddate)
                .HasColumnType("DATE")
                .ValueGeneratedOnAdd()
                .HasColumnName("MODDATE");

            entity.Property(e => e.Nook)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("NOOK")
                .IsFixedLength();

            entity.Property(e => e.Paperback)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("PAPERBACK")
                .IsFixedLength();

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
                .ValueGeneratedOnAdd()
                .HasColumnName("TITLE");
        });

        modelBuilder.Entity<Booksauthorslink>(entity =>
        {
            entity.HasKey(e => new { e.Bookid, e.Authorid, e.Ownerid })
                .HasName("PK_BOOKSAUTHORS");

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
                .HasColumnType("DATE")
                .ValueGeneratedOnAdd()
                .HasColumnName("CREATEDATE");

            entity.HasOne(d => d.Author)
                .WithMany(p => p.Booksauthorslinks)
                .HasForeignKey(d => new { d.Authorid, d.Ownerid })
                .HasConstraintName("FK_BOOK_AUTHOR");

            entity.HasOne(d => d.Book)
                .WithMany(p => p.Booksauthorslinks)
                .HasForeignKey(d => new { d.Bookid, d.Ownerid })
                .HasConstraintName("FK_AUTHOR_BOOK");
        });

        modelBuilder.Entity<Booksgenrelink>(entity =>
        {
            entity.HasKey(e => new { e.Bookid, e.Genreid, e.Ownerid })
                .HasName("PK_GENRELINK");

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
                .HasColumnType("DATE")
                .ValueGeneratedOnAdd()
                .HasColumnName("CREATEDATE");

            entity.HasOne(d => d.Book)
                .WithMany(p => p.Booksgenrelinks)
                .HasForeignKey(d => new { d.Bookid, d.Ownerid })
                .HasConstraintName("FK_GENRE_BOOK");

            entity.HasOne(d => d.Genre)
                .WithMany(p => p.Booksgenrelinks)
                .HasForeignKey(d => new { d.Genreid, d.Ownerid })
                .HasConstraintName("FK_BOOK_GENRE");
        });

        modelBuilder.Entity<Bookslistslink>(entity =>
        {
            entity.HasKey(e => new { e.Bookid, e.Listid, e.Ownerid })
                .HasName("PK_LISTSLINK");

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
                .HasColumnType("DATE")
                .ValueGeneratedOnAdd()
                .HasColumnName("CREATEDATE");

            entity.Property(e => e.Moddate)
                .HasColumnType("DATE")
                .ValueGeneratedOnAdd()
                .HasColumnName("MODDATE");

            entity.Property(e => e.Rank)
                .HasPrecision(10)
                .ValueGeneratedOnAdd()
                .HasColumnName("RANK");

            entity.HasOne(d => d.Book)
                .WithMany(p => p.Bookslistslinks)
                .HasForeignKey(d => new { d.Bookid, d.Ownerid })
                .HasConstraintName("FK_LIST_BOOK");

            entity.HasOne(d => d.List)
                .WithMany(p => p.Bookslistslinks)
                .HasForeignKey(d => new { d.Listid, d.Ownerid })
                .HasConstraintName("FK_BOOK_LIST");
        });

        modelBuilder.Entity<Filter>(entity =>
        {
            entity.HasKey(e => new { e.Filterid, e.Groupid, e.Ownerid });

            entity.ToTable("FILTERS");

            entity.Property(e => e.Filterid)
                .HasPrecision(10)
                .HasColumnName("FILTERID");
            entity.Property(e => e.Groupid)
                .HasPrecision(10)
                .HasColumnName("GROUPID");
            entity.Property(e => e.Ownerid)
                .HasMaxLength(256)
                .IsUnicode(false)
                .HasColumnName("OWNERID");
            entity.Property(e => e.Createdate)
                .HasColumnType("DATE")
                .HasColumnName("CREATEDATE");
            entity.Property(e => e.Description)
                .IsRequired()
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("DESCRIPTION");
            entity.Property(e => e.Moddate)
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
                .HasColumnName("GROUPID");
            entity.Property(e => e.Ownerid)
                .HasMaxLength(256)
                .IsUnicode(false)
                .HasColumnName("OWNERID");
            entity.Property(e => e.Createdate)
                .ValueGeneratedOnAdd()
                .HasColumnType("DATE")
                .HasColumnName("CREATEDATE");
            entity.Property(e => e.GroupName)
                .IsRequired()
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("GROUP_NAME");
            entity.Property(e => e.Moddate)
                .ValueGeneratedOnAdd()
                .HasColumnType("DATE")
                .HasColumnName("MODDATE");
            entity.Property(e => e.SortOrder)
                .HasPrecision(10)
                .HasColumnName("SORT_ORDER");
        });

        modelBuilder.Entity<Genre>(entity =>
        {
            entity.HasKey(e => new { e.Genreid, e.Ownerid })
                .HasName("PK_GENRE");

            entity.ToTable("GENRES");

            entity.Property(e => e.Genreid)
                .HasPrecision(10)
                .ValueGeneratedOnAdd()
                .HasColumnName("GENREID");

            entity.Property(e => e.Ownerid)
                .HasMaxLength(256)
                .ValueGeneratedOnAdd()
                .HasColumnName("OWNERID");

            entity.Property(e => e.Createdate)
                .HasColumnType("DATE")
                .ValueGeneratedOnAdd()
                .HasColumnName("CREATEDATE");

            entity.Property(e => e.Genrename)
                .IsRequired()
                .HasMaxLength(35)
                .IsUnicode(false)
                .ValueGeneratedOnAdd()
                .HasColumnName("GENRENAME");

            entity.Property(e => e.Moddate)
                .HasColumnType("DATE")
                .ValueGeneratedOnAdd()
                .HasColumnName("MODDATE");
        });

        modelBuilder.Entity<List>(entity =>
        {
            entity.HasKey(e => new { e.Listid, e.Ownerid })
                .HasName("PK_LISTID");

            entity.ToTable("LISTS");

            entity.HasIndex(e => new { e.Listname, e.Ownerid }, "IDX_LISTNAME")
                .IsUnique();

            entity.Property(e => e.Listid)
                .HasPrecision(10)
                .ValueGeneratedOnAdd()
                .HasColumnName("LISTID");

            entity.Property(e => e.Ownerid)
                .HasMaxLength(256)
                .ValueGeneratedOnAdd()
                .HasColumnName("OWNERID");

            entity.Property(e => e.Createdate)
                .HasColumnType("DATE")
                .ValueGeneratedOnAdd()
                .HasColumnName("CREATEDATE");

            entity.Property(e => e.Description)
                .HasMaxLength(255)
                .IsUnicode(false)
                .ValueGeneratedOnAdd()
                .HasColumnName("DESCRIPTION");

            entity.Property(e => e.Listname)
                .IsRequired()
                .HasMaxLength(10)
                .IsUnicode(false)
                .ValueGeneratedOnAdd()
                .HasColumnName("LISTNAME");

            entity.Property(e => e.Listurl)
                .HasMaxLength(255)
                .IsUnicode(false)
                .ValueGeneratedOnAdd()
                .HasColumnName("LISTURL");

            entity.Property(e => e.Moddate)
                .HasColumnType("DATE")
                .ValueGeneratedOnAdd()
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
                .HasColumnType("DATE")
                .HasColumnName("CREATEDATE");
            entity.Property(e => e.DescOrder)
                .IsRequired()
                .HasMaxLength(2048)
                .IsUnicode(false)
                .HasColumnName("DESC_ORDER");
            entity.Property(e => e.Moddate)
                .HasColumnType("DATE")
                .HasColumnName("MODDATE");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
