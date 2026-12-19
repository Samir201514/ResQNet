using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ResQNet.DAL.Migrations
{
    /// <inheritdoc />
    public partial class AddResourceItemRowVersion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                table: "ResourceItems",
                type: "rowversion",
                rowVersion: true,
                nullable: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RowVersion",
                table: "ResourceItems");
        }
    }
}
