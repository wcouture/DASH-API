using Microsoft.EntityFrameworkCore;

public class DASHDataContext : DbContext
{
    public DbSet<User> Users { get; set; }
    public DbSet<Couple> Couples { get; set; }
    public DbSet<Question> Questions { get; set; }
    public DbSet<Answer> Answers { get; set; }
    public DbSet<CoupleRequest> CoupleRequests { get; set; }
    public DbSet<Game> Games { get; set; }
    public DbSet<GameRun> GameRuns { get; set; }

    public DASHDataContext(DbContextOptions<DASHDataContext> options) : base(options)
    {}

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<User>(entity =>
        {
            entity.ToTable("Users");
            entity.HasKey(user => user.UserId);
            entity.Property(user => user.Name).IsRequired();
        });

        builder.Entity<Couple>(entity =>
        {
            entity.ToTable("Couples");
            entity.HasKey(couple => couple.CoupleId);

            entity.HasOne<User>()
                .WithMany()
                .HasForeignKey(couple => couple.User1Id)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne<User>()
                .WithMany()
                .HasForeignKey(couple => couple.User2Id)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Question>(entity =>
        {
            entity.ToTable("Questions");
            entity.HasKey(question => question.QuestionId);
            entity.Property(question => question.Date).IsRequired();
            entity.Property(question => question.Text).IsRequired();
        });

        builder.Entity<Answer>(entity =>
        {
            entity.ToTable("Answers");
            entity.HasKey(answer => answer.AnswerId);
            entity.Property(answer => answer.Text).IsRequired();

            entity.HasOne<Question>()
                .WithMany()
                .HasForeignKey(answer => answer.QuestionId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne<User>()
                .WithMany()
                .HasForeignKey(answer => answer.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<CoupleRequest>(entity =>
        {
            entity.ToTable("CoupleRequests");
            entity.HasKey(request => request.RequestId);

            entity.HasOne<User>()
                .WithMany()
                .HasForeignKey(request => request.UserIdFrom)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne<User>()
                .WithMany()
                .HasForeignKey(request => request.UserIdTo)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(request => new
                {
                    request.UserIdFrom,
                    request.UserIdTo
                })
                .IsUnique();
        });

        builder.Entity<Game>(entity =>
        {
            entity.ToTable("Games");
            entity.HasKey(game => game.GameId);
            entity.Property(game => game.Title).IsRequired();
            entity.Property(game => game.Description).IsRequired();
            entity.Property(game => game.GameIdentifier).IsRequired();
            entity.HasIndex(game => game.GameIdentifier).IsUnique();
        });

        builder.Entity<GameRun>(entity =>
        {
            entity.ToTable("GameRuns");
            entity.HasKey(gameRun => gameRun.GameRunId);
            entity.Property(gameRun => gameRun.IsActive).IsRequired();
            entity.Property(gameRun => gameRun.GameState).IsRequired();

            entity.HasOne<Game>(gameRun => gameRun.Game)
                .WithMany()
                .HasForeignKey(gameRun => gameRun.GameId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne<Couple>(gameRun => gameRun.Couple)
                .WithMany()
                .HasForeignKey(gameRun => gameRun.CoupleId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}