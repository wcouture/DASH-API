using Microsoft.EntityFrameworkCore;

public class DASHDataContext : DbContext
{
    public DbSet<User> Users { get; set; }
    public DbSet<Couple> Couples { get; set; }
    public DbSet<Question> Questions { get; set; }
    public DbSet<Answer> Answers { get; set; }
    public DbSet<CoupleRequest> CoupleRequests { get; set; }

    public DASHDataContext(DbContextOptions<DASHDataContext> options) : base(options)
    {}
}