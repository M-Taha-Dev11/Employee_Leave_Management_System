using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LeaveManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class RemoveUnusedColumnsFromUsers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.RenameColumn(
            //    name: "MaxDaysPerYear",
            //    table: "LeaveTypes",
            //    newName: "MonthlyQuota");

            //migrationBuilder.AddColumn<DateTime>(
            //    name: "LastResetDate",
            //    table: "Users",
            //    type: "datetime2",
            //    nullable: true);

            migrationBuilder.UpdateData(
                table: "LeaveTypes",
                keyColumn: "Id",
                keyValue: 1,
                column: "MonthlyQuota",
                value: 2);

            migrationBuilder.UpdateData(
                table: "LeaveTypes",
                keyColumn: "Id",
                keyValue: 2,
                column: "MonthlyQuota",
                value: 1);

            migrationBuilder.UpdateData(
                table: "LeaveTypes",
                keyColumn: "Id",
                keyValue: 3,
                column: "MonthlyQuota",
                value: 1);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropColumn(
            //    name: "LastResetDate",
            //    table: "Users");

            migrationBuilder.RenameColumn(
                name: "MonthlyQuota",
                table: "LeaveTypes",
                newName: "MaxDaysPerYear");

            migrationBuilder.UpdateData(
                table: "LeaveTypes",
                keyColumn: "Id",
                keyValue: 1,
                column: "MaxDaysPerYear",
                value: 10);

            migrationBuilder.UpdateData(
                table: "LeaveTypes",
                keyColumn: "Id",
                keyValue: 2,
                column: "MaxDaysPerYear",
                value: 12);

            migrationBuilder.UpdateData(
                table: "LeaveTypes",
                keyColumn: "Id",
                keyValue: 3,
                column: "MaxDaysPerYear",
                value: 15);
        }
    }
}
