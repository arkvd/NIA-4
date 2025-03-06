using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NIA_4_CRM.Data.CRMMigrations
{
    /// <inheritdoc />
    public partial class RemoveUniquePostal : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Members_MemberPostalCode",
                table: "Members");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Members_MemberPostalCode",
                table: "Members",
                column: "MemberPostalCode",
                unique: true);
        }
    }
}
