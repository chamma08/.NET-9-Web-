using Microsoft.EntityFrameworkCore;

namespace VideoGameApi.Data
{
    public class VideoGameDbContext(DbContextOptions<VideoGameDbContext> options) : DbContext(options)
    {
        public DbSet<VideoGame> VideoGames => Set<VideoGame>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<VideoGame>().HasData(
                new VideoGame
                {
                    Id = 1,
                    Title = "Spider Man 2",
                    Platform = "Windows,PS5",
                    Developer = "PS5",
                    Publisher = "Sony",
                },
                new VideoGame
                {
                    Id = 2,
                    Title = "Hogwarts Legacy",
                    Platform = "PC, PS4, PS5, Xbox One, Xbox Series X/S, Nintendo Switch",
                    Developer = "Avalanche Software",
                    Publisher = "Warner Bros. Games",
                },
                new VideoGame
                {
                    Id = 3,
                    Title = "Cyberpunk 2077",
                    Platform = "PC, PS4, PS5, Xbox One, Xbox Series X/S",
                    Developer = "CD Projekt Red",
                    Publisher = "CD Projekt",
                },
                new VideoGame
                {
                    Id = 4,
                    Title = "Red Dead Redemption 2",
                    Platform = "PC, PS4, Xbox One",
                    Developer = "Rockstar Studios",
                    Publisher = "Rockstar Games",
                },
                new VideoGame
                {
                    Id = 5,
                    Title = "God of War Ragnarök",
                    Platform = "PS4, PS5",
                    Developer = "Santa Monica Studio",
                    Publisher = "Sony Interactive Entertainment",
                }
            );
        }
    }
}

   
