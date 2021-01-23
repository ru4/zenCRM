using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace zenCRM.Migrations
{
    public partial class InitialCreate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Clients",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    UId = table.Column<string>(nullable: true),
                    Name = table.Column<string>(nullable: true),
                    Tel = table.Column<string>(nullable: true),
                    Fax = table.Column<string>(nullable: true),
                    Address = table.Column<string>(nullable: true),
                    Notes = table.Column<string>(nullable: true),
                    Mobile = table.Column<string>(nullable: true),
                    NameNormalizeArabic = table.Column<string>(nullable: true),
                    FpTemplate = table.Column<string>(nullable: true),
                    IsSynced = table.Column<bool>(nullable: false),
                    IsSuspended = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: true),
                    LastUpdatedDate = table.Column<DateTime>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Clients", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "IdImages",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    UId = table.Column<string>(nullable: true),
                    IdType = table.Column<int>(nullable: false),
                    IdNo = table.Column<string>(nullable: true),
                    IdDateIssue = table.Column<DateTime>(nullable: true),
                    IdDateExp = table.Column<DateTime>(nullable: true),
                    ImageName = table.Column<string>(nullable: true),
                    ClientUId = table.Column<string>(nullable: true),
                    CreatedDate = table.Column<DateTime>(nullable: true),
                    LastUpdatedDate = table.Column<DateTime>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IdImages", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Clients");

            migrationBuilder.DropTable(
                name: "IdImages");
        }
    }
}
