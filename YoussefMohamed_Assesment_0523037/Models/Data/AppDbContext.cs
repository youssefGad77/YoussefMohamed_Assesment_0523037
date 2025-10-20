using Microsoft.EntityFrameworkCore;

namespace YoussefMohamed_Assesment_0523037.Models.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }
        public DbSet<Coach> Coaches { get; set; }
        public DbSet<Team> Teams { get; set; }
        public DbSet<Player> Players { get; set; }
        public DbSet<Competition> Competitions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Coach>(x =>
            {
                x.HasOne(x => x.Team).WithOne(x => x.Coach).HasForeignKey<Team>(x => x.CoachID);   
            });

            modelBuilder.Entity<Team>(x =>
            {
                x.HasMany(x => x.Players).WithOne(x => x.Team).HasForeignKey(x => x.TeamID);

                x.HasMany(x => x.Competitions).WithMany(x => x.Teams);
            });

            modelBuilder.Entity<Coach>().HasData
                (
                    new Coach
                    {
                        Id = 1,
                        Name = "Pep Guardiola",
                        Specialization = "FootBall",
                        ExperienceYears = 16
                    },
                    new Coach
                    {
                        Id = 2,
                        Name = "Lebron JAmes",
                        Specialization = "BasketBall",
                        ExperienceYears = 5
                    }
                );
            modelBuilder.Entity<Team>().HasData
                (
                     new Team
                     {
                         Id = 1,
                         Name = "Real Madrid",
                         City = "Madrid",
                         CoachID = 1
                     },
                     new Team
                     {
                         Id =2,
                         Name = "Red Bulls",
                         City = "Munich" , 
                         CoachID = 2
                     }
                );
            modelBuilder.Entity<Player>().HasData
                (
                        new Player
                        {
                            Id=1,
                            FullName = "Youssef Gad",
                            Position = "ST",
                            Age = 18,
                            TeamID = 1,
                        },
                        new Player
                        {
                            Id = 2,
                            FullName = "Mohamed Eslam",
                            Position = "MF",
                            Age = 18,
                            TeamID = 2
                        }

                );
            modelBuilder.Entity<Competition>().HasData
                (
                        new Competition
                        {
                            Id = 1,
                            Title = "Champions League",
                            Location = "Europe",
                        },
                        new Competition
                        {
                            Id = 2,
                            Title = "Basket African Champions League",
                            Location = "Africa",
                        }
                );

        }
    }
}
