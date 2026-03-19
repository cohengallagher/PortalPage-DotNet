using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PortalPage.Migrations
{
    public partial class Initial : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PortalLinks",
                columns: table => new
                {
                    PortalLinkId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Url = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PortalLinks", x => x.PortalLinkId);
                });

            migrationBuilder.InsertData(
                table: "PortalLinks",
                columns: new[] { "PortalLinkId", "Description", "Name", "Url" },
                values: new object[,]
                {
                    { 1, "Northeast Community College main site.", "NECC", "https://www.northeast.edu" },
                    { 2, "NECC Canvas learning management system.", "Canvas", "https://necc.instructure.com" },
                    { 3, "Northeast Community College library resources.", "NECC Library", "https://www.northeast.edu/library" },
                    { 4, "Microsoft Learn documentation and tutorials.", "Microsoft Learn", "https://learn.microsoft.com" },
                    { 5, "Official .NET documentation.", ".NET Docs", "https://learn.microsoft.com/dotnet" },
                    { 6, "Murach book support and resources.", "Murach Support", "https://www.murach.com/support" },
                    { 7, "GitHub code hosting and collaboration.", "GitHub", "https://github.com" },
                    { 8, "Microsoft Azure management portal.", "Azure Portal", "https://portal.azure.com" },
                    { 9, "OWASP Top 10 web application security risks.", "OWASP Top 10", "https://owasp.org/www-project-top-ten/" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PortalLinks");
        }
    }
}
