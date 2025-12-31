using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace taskTracker.Migrations
{
    /// <inheritdoc />
    public partial class UpdateTaskStatusEnum : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TaskStatus",
                table: "TaskTracker");

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "TaskTracker",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Status",
                table: "TaskTracker");

            migrationBuilder.AddColumn<string>(
                name: "TaskStatus",
                table: "TaskTracker",
                type: "TEXT",
                nullable: false,
                defaultValue: "");
        }
    }
}
