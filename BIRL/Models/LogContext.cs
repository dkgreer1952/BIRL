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
    public virtual DbSet<Logs> Logs { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("BIRL")
            .UseCollation("USING_NLS_COMP");

        modelBuilder.Entity<Logs>(entity =>
        {
            entity.HasKey(e => e.LogId).HasName("PK_LOGS");

            entity.ToTable("LOGS");

            entity.HasIndex(e => e.Category, "IDX_CATEGORY");

            entity.HasIndex(e => e.EventId, "IDX_EVENT_ID");

            entity.HasIndex(e => e.LogLevel, "IDX_LEVEL");

            entity.Property(e => e.LogId)
                .HasPrecision(10)
                .HasColumnName("LOG_ID");
            entity.Property(e => e.Category)
                .IsRequired()
                .HasMaxLength(2048)
                .IsUnicode(false)
                .HasDefaultValueSql("'BIRL' ")
                .HasColumnName("CATEGORY");
            entity.Property(e => e.EventId)
                .HasPrecision(10)
                .HasColumnName("EVENT_ID");
            entity.Property(e => e.LogDate)
                .HasDefaultValueSql("sysdate ")
                .HasColumnType("DATE")
                .HasColumnName("LOG_DATE");
            entity.Property(e => e.LogLevel)
                .IsRequired()
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("LOG_LEVEL");
            entity.Property(e => e.Message)
                .HasMaxLength(2048)
                .HasColumnType("CLOB")
                .HasColumnName("MESSAGE");
            entity.Property(e => e.Source)
                .HasMaxLength(2048)
                .IsUnicode(false)
                .HasDefaultValueSql("'BIRL' ")
                .HasColumnName("SOURCE");
            entity.Property(e => e.Stacktrace)
                .HasColumnType("CLOB")
                .HasColumnName("STACKTRACE");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
