using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Gaver.Web.Migrations;

public partial class Add_Wish_Created : Migration {
    protected override void Up(MigrationBuilder migrationBuilder) {
        migrationBuilder.AddColumn<DateTimeOffset>(
            name: "Created",
            table: "Wishes",
            type: "timestamp with time zone",
            nullable: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder) {
        migrationBuilder.DropColumn(
            name: "Created",
            table: "Wishes");
    }
}
