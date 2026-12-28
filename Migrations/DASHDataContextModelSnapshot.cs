using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

#nullable disable

namespace DASHAPI.Migrations
{
    [DbContext(typeof(DASHDataContext))]
    partial class DASHDataContextModelSnapshot : ModelSnapshot
    {
        protected override void BuildModel(ModelBuilder modelBuilder)
        {
#pragma warning disable 612, 618
            modelBuilder.HasAnnotation("ProductVersion", "11.0.1");

            modelBuilder.Entity("Answer", b =>
            {
                b.Property<int>("AnswerId")
                    .ValueGeneratedOnAdd()
                    .HasColumnType("INTEGER");

                b.Property<int>("QuestionId")
                    .HasColumnType("INTEGER");

                b.Property<string>("Text")
                    .IsRequired()
                    .HasColumnType("TEXT");

                b.Property<int>("UserId")
                    .HasColumnType("INTEGER");

                b.HasKey("AnswerId");

                b.HasIndex("QuestionId");

                b.HasIndex("UserId");

                b.ToTable("Answers");
            });

            modelBuilder.Entity("Couple", b =>
            {
                b.Property<int>("CoupleId")
                    .ValueGeneratedOnAdd()
                    .HasColumnType("INTEGER");

                b.Property<int>("User1Id")
                    .HasColumnType("INTEGER");

                b.Property<int>("User2Id")
                    .HasColumnType("INTEGER");

                b.HasKey("CoupleId");

                b.HasIndex("User1Id");

                b.HasIndex("User2Id");

                b.ToTable("Couples");
            });

            modelBuilder.Entity("CoupleRequest", b =>
            {
                b.Property<int>("RequestId")
                    .ValueGeneratedOnAdd()
                    .HasColumnType("INTEGER");

                b.Property<int>("UserIdFrom")
                    .HasColumnType("INTEGER");

                b.Property<int>("UserIdTo")
                    .HasColumnType("INTEGER");

                b.HasKey("RequestId");

                b.HasIndex("UserIdFrom");

                b.HasIndex("UserIdTo");

                b.HasIndex(new[] { "UserIdFrom", "UserIdTo" })
                    .IsUnique();

                b.ToTable("CoupleRequests");
            });

            modelBuilder.Entity("Game", b =>
            {
                b.Property<int>("GameId")
                    .ValueGeneratedOnAdd()
                    .HasColumnType("INTEGER");

                b.Property<string>("Description")
                    .IsRequired()
                    .HasColumnType("TEXT");

                b.Property<string>("GameIdentifier")
                    .IsRequired()
                    .HasColumnType("TEXT");

                b.Property<string>("Title")
                    .IsRequired()
                    .HasColumnType("TEXT");

                b.HasKey("GameId");

                b.HasIndex("GameIdentifier")
                    .IsUnique();

                b.ToTable("Games");
            });

            modelBuilder.Entity("GameRun", b =>
            {
                b.Property<int>("GameRunId")
                    .ValueGeneratedOnAdd()
                    .HasColumnType("INTEGER");

                b.Property<int>("CoupleId")
                    .HasColumnType("INTEGER");

                b.Property<int>("GameId")
                    .HasColumnType("INTEGER");

                b.Property<string>("GameState")
                    .IsRequired()
                    .HasColumnType("TEXT");

                b.Property<bool>("IsActive")
                    .HasColumnType("INTEGER");

                b.HasKey("GameRunId");

                b.HasIndex("CoupleId");

                b.HasIndex("GameId");

                b.ToTable("GameRuns");
            });

            modelBuilder.Entity("Question", b =>
            {
                b.Property<int>("QuestionId")
                    .ValueGeneratedOnAdd()
                    .HasColumnType("INTEGER");

                b.Property<DateTime>("Date")
                    .HasColumnType("TEXT");

                b.Property<string>("Text")
                    .IsRequired()
                    .HasColumnType("TEXT");

                b.HasKey("QuestionId");

                b.ToTable("Questions");
            });

            modelBuilder.Entity("User", b =>
            {
                b.Property<int>("UserId")
                    .ValueGeneratedOnAdd()
                    .HasColumnType("INTEGER");

                b.Property<string>("Name")
                    .IsRequired()
                    .HasColumnType("TEXT");

                b.HasKey("UserId");

                b.ToTable("Users");
            });

            modelBuilder.Entity("Answer", b =>
            {
                b.HasOne("Question", null)
                    .WithMany()
                    .HasForeignKey("QuestionId")
                    .OnDelete(DeleteBehavior.Cascade)
                    .IsRequired();

                b.HasOne("User", null)
                    .WithMany()
                    .HasForeignKey("UserId")
                    .OnDelete(DeleteBehavior.Cascade)
                    .IsRequired();
            });

            modelBuilder.Entity("Couple", b =>
            {
                b.HasOne("User", null)
                    .WithMany()
                    .HasForeignKey("User1Id")
                    .OnDelete(DeleteBehavior.Cascade)
                    .IsRequired();

                b.HasOne("User", null)
                    .WithMany()
                    .HasForeignKey("User2Id")
                    .OnDelete(DeleteBehavior.Cascade)
                    .IsRequired();
            });

            modelBuilder.Entity("CoupleRequest", b =>
            {
                b.HasOne("User", null)
                    .WithMany()
                    .HasForeignKey("UserIdFrom")
                    .OnDelete(DeleteBehavior.Cascade)
                    .IsRequired();

                b.HasOne("User", null)
                    .WithMany()
                    .HasForeignKey("UserIdTo")
                    .OnDelete(DeleteBehavior.Cascade)
                    .IsRequired();
            });

            modelBuilder.Entity("GameRun", b =>
            {
                b.HasOne("Couple", "Couple")
                    .WithMany()
                    .HasForeignKey("CoupleId")
                    .OnDelete(DeleteBehavior.Cascade)
                    .IsRequired();

                b.HasOne("Game", "Game")
                    .WithMany()
                    .HasForeignKey("GameId")
                    .OnDelete(DeleteBehavior.Cascade)
                    .IsRequired();

                b.Navigation("Couple");

                b.Navigation("Game");
            });
#pragma warning restore 612, 618
        }
    }
}
