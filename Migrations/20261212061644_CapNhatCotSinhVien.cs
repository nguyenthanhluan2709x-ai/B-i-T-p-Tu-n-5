using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuanLySinhVienCRUD.Migrations
{
    /// <inheritdoc />
    public partial class CapNhatCotSinhVien : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "HoTen",
                table: "Students",
                newName: "FullName");

            migrationBuilder.RenameColumn(
                name: "Diem",
                table: "Students",
                newName: "Grade");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Grade",
                table: "Students",
                newName: "Diem");

            migrationBuilder.RenameColumn(
                name: "FullName",
                table: "Students",
                newName: "HoTen");
        }
    }
}
