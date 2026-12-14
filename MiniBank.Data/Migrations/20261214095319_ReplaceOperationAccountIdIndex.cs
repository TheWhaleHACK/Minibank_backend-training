using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MiniBank.Data.Migrations
{
    /// <inheritdoc />
    public partial class ReplaceOperationAccountIdIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_operations_account_id",
                table: "operations");

            migrationBuilder.CreateIndex(
                name: "ix_operations_account_created_at",
                table: "operations",
                columns: new[] { "account_id", "created_at" },
                descending: new[] { false, true });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_operations_account_created_at",
                table: "operations");

            migrationBuilder.CreateIndex(
                name: "ix_operations_account_id",
                table: "operations",
                column: "account_id");
        }
    }
}
