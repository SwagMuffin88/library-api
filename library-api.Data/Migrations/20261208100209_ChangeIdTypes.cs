using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace library_api.Data.Migrations
{
    /// <inheritdoc />
    public partial class ChangeIdTypes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_loans_books_BookId1",
                table: "loans");

            migrationBuilder.DropForeignKey(
                name: "FK_loans_readers_ReaderId1",
                table: "loans");

            migrationBuilder.DropIndex(
                name: "IX_loans_BookId1",
                table: "loans");

            migrationBuilder.DropIndex(
                name: "IX_loans_ReaderId1",
                table: "loans");

            migrationBuilder.DropColumn(
                name: "BookId1",
                table: "loans");

            migrationBuilder.DropColumn(
                name: "ReaderId1",
                table: "loans");

            migrationBuilder.AlterColumn<Guid>(
                name: "ReaderId",
                table: "loans",
                type: "TEXT",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "INTEGER");

            migrationBuilder.AlterColumn<Guid>(
                name: "BookId",
                table: "loans",
                type: "TEXT",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "INTEGER");

            migrationBuilder.CreateIndex(
                name: "IX_loans_BookId",
                table: "loans",
                column: "BookId");

            migrationBuilder.CreateIndex(
                name: "IX_loans_ReaderId",
                table: "loans",
                column: "ReaderId");

            migrationBuilder.AddForeignKey(
                name: "FK_loans_books_BookId",
                table: "loans",
                column: "BookId",
                principalTable: "books",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_loans_readers_ReaderId",
                table: "loans",
                column: "ReaderId",
                principalTable: "readers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_loans_books_BookId",
                table: "loans");

            migrationBuilder.DropForeignKey(
                name: "FK_loans_readers_ReaderId",
                table: "loans");

            migrationBuilder.DropIndex(
                name: "IX_loans_BookId",
                table: "loans");

            migrationBuilder.DropIndex(
                name: "IX_loans_ReaderId",
                table: "loans");

            migrationBuilder.AlterColumn<int>(
                name: "ReaderId",
                table: "loans",
                type: "INTEGER",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "TEXT");

            migrationBuilder.AlterColumn<int>(
                name: "BookId",
                table: "loans",
                type: "INTEGER",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "TEXT");

            migrationBuilder.AddColumn<Guid>(
                name: "BookId1",
                table: "loans",
                type: "TEXT",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "ReaderId1",
                table: "loans",
                type: "TEXT",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_loans_BookId1",
                table: "loans",
                column: "BookId1");

            migrationBuilder.CreateIndex(
                name: "IX_loans_ReaderId1",
                table: "loans",
                column: "ReaderId1");

            migrationBuilder.AddForeignKey(
                name: "FK_loans_books_BookId1",
                table: "loans",
                column: "BookId1",
                principalTable: "books",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_loans_readers_ReaderId1",
                table: "loans",
                column: "ReaderId1",
                principalTable: "readers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
