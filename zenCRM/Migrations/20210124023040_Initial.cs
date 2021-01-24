using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace zenCRM.Migrations
{
    public partial class Initial : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Clients",
                columns: table => new
                {
                    UId = table.Column<string>(nullable: false),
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
                    table.PrimaryKey("PK_Clients", x => x.UId);
                });

            migrationBuilder.CreateTable(
                name: "IdImages",
                columns: table => new
                {
                    UId = table.Column<string>(nullable: false),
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
                    table.PrimaryKey("PK_IdImages", x => x.UId);
                    table.ForeignKey(
                        name: "FK_IdImages_Clients_ClientUId",
                        column: x => x.ClientUId,
                        principalTable: "Clients",
                        principalColumn: "UId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_IdImages_ClientUId",
                table: "IdImages",
                column: "ClientUId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "IdImages");

            migrationBuilder.DropTable(
                name: "Clients");
        }
    }
}
