using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServersService.Migrations
{
    /// <inheritdoc />
    public partial class ChangeRoleMemberRelation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Roles_Members_MemberUserId_MemberServerId",
                table: "Roles");

            migrationBuilder.DropIndex(
                name: "IX_Roles_MemberUserId_MemberServerId",
                table: "Roles");

            migrationBuilder.DropColumn(
                name: "MemberServerId",
                table: "Roles");

            migrationBuilder.DropColumn(
                name: "MemberUserId",
                table: "Roles");

            migrationBuilder.CreateTable(
                name: "MemberRole",
                columns: table => new
                {
                    RolesId = table.Column<string>(type: "text", nullable: false),
                    MemberUserId = table.Column<string>(type: "text", nullable: false),
                    MemberServerId = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MemberRole", x => new { x.RolesId, x.MemberUserId, x.MemberServerId });
                    table.ForeignKey(
                        name: "FK_MemberRole_Members_MemberUserId_MemberServerId",
                        columns: x => new { x.MemberUserId, x.MemberServerId },
                        principalTable: "Members",
                        principalColumns: new[] { "UserId", "ServerId" },
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MemberRole_Roles_RolesId",
                        column: x => x.RolesId,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MemberRole_MemberUserId_MemberServerId",
                table: "MemberRole",
                columns: new[] { "MemberUserId", "MemberServerId" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MemberRole");

            migrationBuilder.AddColumn<string>(
                name: "MemberServerId",
                table: "Roles",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MemberUserId",
                table: "Roles",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Roles_MemberUserId_MemberServerId",
                table: "Roles",
                columns: new[] { "MemberUserId", "MemberServerId" });

            migrationBuilder.AddForeignKey(
                name: "FK_Roles_Members_MemberUserId_MemberServerId",
                table: "Roles",
                columns: new[] { "MemberUserId", "MemberServerId" },
                principalTable: "Members",
                principalColumns: new[] { "UserId", "ServerId" });
        }
    }
}
