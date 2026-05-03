using Assignment_2.Data;
using Assignment_2.Entities;

namespace Assignment_2
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            using var db = new EventHubDbContext();


            var organizer = new Organizer
            {
                Name = "Mohamed Ahmed",
                CompanyName = "TechConf Ltd.",
                IsVerified = true,
                Profile = new OrganizerProfile
                {
                    Biography = "Mohamed has been running tech conferences since 2015.",
                    WebsiteUrl = "https://techconf.example.com",
                    LogoUrl = "https://techconf.example.com/logo.png"
                }
            };
            db.Organizers.Add(organizer);
            await db.SaveChangesAsync();

        }
    }
}
