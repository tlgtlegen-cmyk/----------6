using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace StudentApp.Migrations
{
    /// <inheritdoc />
    public partial class AddProfileImagePath : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Students",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    FirstName = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    LastName = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Specialty = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    ProfileImagePath = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Students", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Students",
                columns: new[] { "Id", "Email", "FirstName", "LastName", "ProfileImagePath", "Specialty" },
                values: new object[,]
                {
                    { 1, "aruzhan@example.kz", "Аружан", "Нұрланқызы", null, "Бағдарламалық инженерия" },
                    { 2, "daniyar@example.kz", "Данияр", "Серікұлы", null, "Ақпараттық жүйелер" },
                    { 3, "aizhan@example.kz", "Айжан", "Қасымова", null, "Деректер ғылымы" },
                    { 4, "nursultan@example.kz", "Нұрсұлтан", "Әлімов", null, "Киберқауіпсіздік" },
                    { 5, "asem@example.kz", "Әсем", "Төлеубаева", null, "Бағдарламалық инженерия" },
                    { 6, "alibek@example.kz", "Әлібек", "Жұмабай", null, "Жасанды интеллект" },
                    { 7, "meruert@example.kz", "Меруерт", "Болатқызы", null, "Ақпараттық жүйелер" },
                    { 8, "sanzhar@example.kz", "Санжар", "Ибраев", null, "Киберқауіпсіздік" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Students_Email",
                table: "Students",
                column: "Email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Students");
        }
    }
}
