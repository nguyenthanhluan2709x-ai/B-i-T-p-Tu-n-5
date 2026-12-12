using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuanLySinhVienCRUD.Migrations
{
    /// <inheritdoc />
    public partial class DoiGradeThanhDiem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Grade",
                table: "Students",
                newName: "Diem");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Diem",
                table: "Students",
                newName: "Grade");
        }
    }
}
