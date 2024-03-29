namespace BIRL.Models;

public partial class LogContext : DbContext
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
#if DEBUG
        //optionsBuilder.EnableSensitiveDataLogging();
#endif
    }


    public LogContext()
    {
    }

    public LogContext(DbContextOptions<LogContext> options)
        : base(options)
    {
    }
    public virtual DbSet<ErrLog> ErrLogs { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("BIRL")
            .UseCollation("USING_NLS_COMP");

        modelBuilder.Entity<ErrLog>(entity =>
        {
            entity.ToTable("ERR_LOG");

            entity.Property(e => e.Id)
                .HasPrecision(10)
                .HasColumnName("ID");

            entity.Property(e => e.ErrDate)
                .HasColumnType("DATE")
                .ValueGeneratedOnAdd()
                .HasColumnName("ERR_DATE");

            entity.Property(e => e.ErrDetails)
                .HasMaxLength(2048)
                .IsUnicode(false)
                .ValueGeneratedOnAdd()
                .HasColumnName("ERR_DETAILS");

            entity.Property(e => e.Message)
                .IsRequired()
                .HasMaxLength(2048)
                .IsUnicode(false)
                .ValueGeneratedOnAdd()
                .HasColumnName("MESSAGE");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
