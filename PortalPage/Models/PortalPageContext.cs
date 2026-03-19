using Microsoft.EntityFrameworkCore;

namespace PortalPage.Models;

public class PortalPageContext : DbContext
{
    public PortalPageContext(DbContextOptions<PortalPageContext> options)
        : base(options)
    { }

    public DbSet<PortalLink> PortalLinks { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<PortalLink>().HasData(
            new PortalLink
            {
                PortalLinkId = 1,
                Name = "NECC",
                Description = "Northeast Community College main site.",
                Url = "https://www.northeast.edu"
            },
            new PortalLink
            {
                PortalLinkId = 2,
                Name = "Canvas",
                Description = "NECC Canvas learning management system.",
                Url = "https://necc.instructure.com"
            },
            new PortalLink
            {
                PortalLinkId = 3,
                Name = "NECC Library",
                Description = "Northeast Community College library resources.",
                Url = "https://www.northeast.edu/library"
            },
            new PortalLink
            {
                PortalLinkId = 4,
                Name = "Microsoft Learn",
                Description = "Microsoft Learn documentation and tutorials.",
                Url = "https://learn.microsoft.com"
            },
            new PortalLink
            {
                PortalLinkId = 5,
                Name = ".NET Docs",
                Description = "Official .NET documentation.",
                Url = "https://learn.microsoft.com/dotnet"
            },
            new PortalLink
            {
                PortalLinkId = 6,
                Name = "Murach Support",
                Description = "Murach book support and resources.",
                Url = "https://www.murach.com/support"
            },
            new PortalLink
            {
                PortalLinkId = 7,
                Name = "GitHub",
                Description = "GitHub code hosting and collaboration.",
                Url = "https://github.com"
            },
            new PortalLink
            {
                PortalLinkId = 8,
                Name = "Azure Portal",
                Description = "Microsoft Azure management portal.",
                Url = "https://portal.azure.com"
            },
            new PortalLink
            {
                PortalLinkId = 9,
                Name = "OWASP Top 10",
                Description = "OWASP Top 10 web application security risks.",
                Url = "https://owasp.org/www-project-top-ten/"
            }
        );
    }
}
