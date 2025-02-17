using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NIA_4_CRM.Data.CRMMigrations
{
    /// <inheritdoc />
    public partial class membership : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Members_Memberships_MembershipID",
                table: "Members");

            migrationBuilder.DropIndex(
                name: "IX_Members_MembershipID",
                table: "Members");

            migrationBuilder.DropColumn(
                name: "MembershipID",
                table: "Members");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "MembershipID",
                table: "Members",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Members_MembershipID",
                table: "Members",
                column: "MembershipID");

            migrationBuilder.AddForeignKey(
                name: "FK_Members_Memberships_MembershipID",
                table: "Members",
                column: "MembershipID",
                principalTable: "Memberships",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
