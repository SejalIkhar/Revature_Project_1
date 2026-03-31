using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Lead_Management_System.Data.Migrations
{
    /// <inheritdoc />
    public partial class UpdateLeadNullable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Leads_SalesRepresentatives_SalesRepresentativeRepId",
                table: "Leads");

            migrationBuilder.AlterColumn<int>(
                name: "SalesRepresentativeRepId",
                table: "Leads",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "AssignedToRepId",
                table: "Leads",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_Leads_SalesRepresentatives_SalesRepresentativeRepId",
                table: "Leads",
                column: "SalesRepresentativeRepId",
                principalTable: "SalesRepresentatives",
                principalColumn: "RepId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Leads_SalesRepresentatives_SalesRepresentativeRepId",
                table: "Leads");

            migrationBuilder.AlterColumn<int>(
                name: "SalesRepresentativeRepId",
                table: "Leads",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "AssignedToRepId",
                table: "Leads",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Leads_SalesRepresentatives_SalesRepresentativeRepId",
                table: "Leads",
                column: "SalesRepresentativeRepId",
                principalTable: "SalesRepresentatives",
                principalColumn: "RepId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
