using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FluffyPancake.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261209192752_AddPhotoVariants : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "Height",
            table: "Files",
            type: "integer",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "Kind",
            table: "Files",
            type: "character varying(5)",
            maxLength: 5,
            nullable: false,
            // Rows uploaded before photos existed have no variants: keep them as plain files.
            defaultValue: "file");

        migrationBuilder.AddColumn<DateTime>(
            name: "TakenAt",
            table: "Files",
            type: "timestamp without time zone",
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "Width",
            table: "Files",
            type: "integer",
            nullable: true);

        migrationBuilder.CreateTable(
            name: "PhotoVariants",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                PhotoId = table.Column<Guid>(type: "uuid", nullable: false),
                Kind = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                Path = table.Column<string>(type: "character varying(1024)", maxLength: 1024, nullable: false),
                ContentType = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                Width = table.Column<int>(type: "integer", nullable: false),
                Height = table.Column<int>(type: "integer", nullable: false),
                Size = table.Column<long>(type: "bigint", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PhotoVariants", x => x.Id);
                table.ForeignKey(
                    name: "FK_PhotoVariants_Files_PhotoId",
                    column: x => x.PhotoId,
                    principalTable: "Files",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_PhotoVariants_PhotoId_Kind",
            table: "PhotoVariants",
            columns: new[] { "PhotoId", "Kind" },
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "PhotoVariants");

        migrationBuilder.DropColumn(
            name: "Height",
            table: "Files");

        migrationBuilder.DropColumn(
            name: "Kind",
            table: "Files");

        migrationBuilder.DropColumn(
            name: "TakenAt",
            table: "Files");

        migrationBuilder.DropColumn(
            name: "Width",
            table: "Files");
    }
}
