using Microsoft.EntityFrameworkCore.Migrations;

namespace ExamWeb_DangNguyenDuyKhanh.Migrations
{
    public partial class ThemDuLieuMau : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_DiaNhacs",
                table: "DiaNhacs");

            migrationBuilder.RenameTable(
                name: "DiaNhacs",
                newName: "DiaNhac");

            migrationBuilder.AddPrimaryKey(
                name: "PK_DiaNhac",
                table: "DiaNhac",
                column: "Id");

            migrationBuilder.InsertData(
                table: "DiaNhac",
                columns: new[] { "Id", "GiaBan", "NgheSi", "SoLuong", "TrongNuoc", "TuaCD" },
                values: new object[] { 1, 100000.0, "Nghe Si 1", 10, true, "Nổi buồn đêm gác trọ" });

            migrationBuilder.InsertData(
                table: "DiaNhac",
                columns: new[] { "Id", "GiaBan", "NgheSi", "SoLuong", "TrongNuoc", "TuaCD" },
                values: new object[] { 2, 1500000.0, "Nghe Si 2", 5, false, "Tua CD 2" });

            migrationBuilder.InsertData(
                table: "DiaNhac",
                columns: new[] { "Id", "GiaBan", "NgheSi", "SoLuong", "TrongNuoc", "TuaCD" },
                values: new object[] { 3, 1200000.0, "Nghe Si 3", 8, true, "Tua CD 3" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_DiaNhac",
                table: "DiaNhac");

            migrationBuilder.DeleteData(
                table: "DiaNhac",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "DiaNhac",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "DiaNhac",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.RenameTable(
                name: "DiaNhac",
                newName: "DiaNhacs");

            migrationBuilder.AddPrimaryKey(
                name: "PK_DiaNhacs",
                table: "DiaNhacs",
                column: "Id");
        }
    }
}
