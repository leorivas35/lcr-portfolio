﻿using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LCR_Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddStoredFileContentAndProfileOwner : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "OwnerId",
                table: "Profiles",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "Content",
                table: "FileImages",
                type: "varbinary(max)",
                nullable: false,
                defaultValue: new byte[0]);

            migrationBuilder.AddColumn<string>(
                name: "ContentType",
                table: "FileImages",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: false,
                defaultValue: "application/octet-stream");

            migrationBuilder.AddColumn<byte[]>(
                name: "Content",
                table: "FileDocuments",
                type: "varbinary(max)",
                nullable: false,
                defaultValue: new byte[0]);

            migrationBuilder.AddColumn<string>(
                name: "ContentType",
                table: "FileDocuments",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: false,
                defaultValue: "application/octet-stream");

            migrationBuilder.CreateIndex(
                name: "IX_Profiles_OwnerId",
                table: "Profiles",
                column: "OwnerId",
                unique: true,
                filter: "[OwnerId] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Profiles_OwnerId",
                table: "Profiles");

            migrationBuilder.DropColumn(
                name: "OwnerId",
                table: "Profiles");

            migrationBuilder.DropColumn(
                name: "Content",
                table: "FileImages");

            migrationBuilder.DropColumn(
                name: "ContentType",
                table: "FileImages");

            migrationBuilder.DropColumn(
                name: "Content",
                table: "FileDocuments");

            migrationBuilder.DropColumn(
                name: "ContentType",
                table: "FileDocuments");
        }
    }
}
