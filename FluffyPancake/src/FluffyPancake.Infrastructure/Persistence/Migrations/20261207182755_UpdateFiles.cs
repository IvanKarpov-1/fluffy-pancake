using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FluffyPancake.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261207182755_UpdateFiles : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<long>(
            name: "Size",
            table: "Files",
            type: "bigint",
            nullable: false,
            oldClrType: typeof(decimal),
            oldType: "numeric");

        migrationBuilder.AddColumn<string>(
            name: "ContentType",
            table: "Files",
            type: "character varying(100)",
            maxLength: 100,
            nullable: false,
            defaultValue: "");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "ContentType",
            table: "Files");

        migrationBuilder.AlterColumn<decimal>(
            name: "Size",
            table: "Files",
            type: "numeric",
            nullable: false,
            oldClrType: typeof(long),
            oldType: "bigint");
    }
}
