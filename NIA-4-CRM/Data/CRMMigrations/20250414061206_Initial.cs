using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NIA_4_CRM.Data.CRMMigrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ContactEmailTypes",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ContactEmailTypeName = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContactEmailTypes", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Members",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    MemberName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    MemberJoinDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    MemberSize = table.Column<int>(type: "INTEGER", nullable: false),
                    MemberLogo = table.Column<string>(type: "TEXT", nullable: true),
                    MemberWebsite = table.Column<string>(type: "TEXT", nullable: true),
                    MemberCity = table.Column<string>(type: "TEXT", nullable: false),
                    Province = table.Column<string>(type: "TEXT", nullable: false),
                    MemberStreet = table.Column<string>(type: "TEXT", nullable: false),
                    MemberPostalCode = table.Column<string>(type: "TEXT", nullable: false),
                    MemberNote = table.Column<string>(type: "TEXT", nullable: true),
                    IsArchived = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Members", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Memberships",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    MembershipType = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Memberships", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "NAICSCodes",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    NAICSCodeName = table.Column<string>(type: "TEXT", nullable: false),
                    NAICSIndustry = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NAICSCodes", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "OpportunityStatuses",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Status = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OpportunityStatuses", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Contacts",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ContactFirstName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    ContactLastName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    ContactPhone = table.Column<string>(type: "TEXT", nullable: false),
                    ContactEmail = table.Column<string>(type: "TEXT", nullable: false),
                    ContactDepartment = table.Column<string>(type: "TEXT", nullable: true),
                    ContactEmailTypeID = table.Column<int>(type: "INTEGER", nullable: false),
                    IsArchived = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Contacts", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Contacts_ContactEmailTypes_ContactEmailTypeID",
                        column: x => x.ContactEmailTypeID,
                        principalTable: "ContactEmailTypes",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MemberMemberships",
                columns: table => new
                {
                    MemberID = table.Column<int>(type: "INTEGER", nullable: false),
                    MembershipID = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MemberMemberships", x => new { x.MemberID, x.MembershipID });
                    table.ForeignKey(
                        name: "FK_MemberMemberships_Members_MemberID",
                        column: x => x.MemberID,
                        principalTable: "Members",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MemberMemberships_Memberships_MembershipID",
                        column: x => x.MembershipID,
                        principalTable: "Memberships",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MemberNAICSCodes",
                columns: table => new
                {
                    MemberID = table.Column<int>(type: "INTEGER", nullable: false),
                    NAICScodeID = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MemberNAICSCodes", x => new { x.MemberID, x.NAICScodeID });
                    table.ForeignKey(
                        name: "FK_MemberNAICSCodes_Members_MemberID",
                        column: x => x.MemberID,
                        principalTable: "Members",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MemberNAICSCodes_NAICSCodes_NAICScodeID",
                        column: x => x.NAICScodeID,
                        principalTable: "NAICSCodes",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Opportunities",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    OpportunityName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    OpportunityEmail = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    OpportunityPhone = table.Column<string>(type: "TEXT", nullable: true),
                    OpportunityNote = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    OpportunityStatusID = table.Column<int>(type: "INTEGER", nullable: false),
                    IsArchived = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Opportunities", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Opportunities_OpportunityStatuses_OpportunityStatusID",
                        column: x => x.OpportunityStatusID,
                        principalTable: "OpportunityStatuses",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CancelledMembers",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    CancellationReason = table.Column<string>(type: "TEXT", nullable: false),
                    CancellationDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    MemberID = table.Column<int>(type: "INTEGER", nullable: false),
                    ContactID = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CancelledMembers", x => x.ID);
                    table.ForeignKey(
                        name: "FK_CancelledMembers_Contacts_ContactID",
                        column: x => x.ContactID,
                        principalTable: "Contacts",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_CancelledMembers_Members_MemberID",
                        column: x => x.MemberID,
                        principalTable: "Members",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MemberContacts",
                columns: table => new
                {
                    MemberID = table.Column<int>(type: "INTEGER", nullable: false),
                    ContactID = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MemberContacts", x => new { x.MemberID, x.ContactID });
                    table.ForeignKey(
                        name: "FK_MemberContacts_Contacts_ContactID",
                        column: x => x.ContactID,
                        principalTable: "Contacts",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MemberContacts_Members_MemberID",
                        column: x => x.MemberID,
                        principalTable: "Members",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CancelledMembers_ContactID",
                table: "CancelledMembers",
                column: "ContactID");

            migrationBuilder.CreateIndex(
                name: "IX_CancelledMembers_MemberID",
                table: "CancelledMembers",
                column: "MemberID");

            migrationBuilder.CreateIndex(
                name: "IX_Contacts_ContactEmail",
                table: "Contacts",
                column: "ContactEmail",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Contacts_ContactEmailTypeID",
                table: "Contacts",
                column: "ContactEmailTypeID");

            migrationBuilder.CreateIndex(
                name: "IX_Contacts_ContactPhone",
                table: "Contacts",
                column: "ContactPhone",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MemberContacts_ContactID",
                table: "MemberContacts",
                column: "ContactID");

            migrationBuilder.CreateIndex(
                name: "IX_MemberMemberships_MembershipID",
                table: "MemberMemberships",
                column: "MembershipID");

            migrationBuilder.CreateIndex(
                name: "IX_MemberNAICSCodes_NAICScodeID",
                table: "MemberNAICSCodes",
                column: "NAICScodeID");

            migrationBuilder.CreateIndex(
                name: "IX_Members_MemberName",
                table: "Members",
                column: "MemberName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Opportunities_OpportunityName",
                table: "Opportunities",
                column: "OpportunityName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Opportunities_OpportunityStatusID",
                table: "Opportunities",
                column: "OpportunityStatusID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CancelledMembers");

            migrationBuilder.DropTable(
                name: "MemberContacts");

            migrationBuilder.DropTable(
                name: "MemberMemberships");

            migrationBuilder.DropTable(
                name: "MemberNAICSCodes");

            migrationBuilder.DropTable(
                name: "Opportunities");

            migrationBuilder.DropTable(
                name: "Contacts");

            migrationBuilder.DropTable(
                name: "Memberships");

            migrationBuilder.DropTable(
                name: "Members");

            migrationBuilder.DropTable(
                name: "NAICSCodes");

            migrationBuilder.DropTable(
                name: "OpportunityStatuses");

            migrationBuilder.DropTable(
                name: "ContactEmailTypes");
        }
    }
}
