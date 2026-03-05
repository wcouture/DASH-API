using Microsoft.EntityFrameworkCore;

public class DASHDataContext : DbContext
{
    public DbSet<User> Users { get; set; }
    public DbSet<Couple> Couples { get; set; }

    public DASHDataContext(DbContextOptions<DASHDataContext> options) : base(options)
    {}

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=dash.db");
    }
}