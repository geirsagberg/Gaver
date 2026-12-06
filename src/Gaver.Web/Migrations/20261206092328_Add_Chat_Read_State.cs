using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Gaver.Web.Migrations;

/// <inheritdoc />
public partial class Add_Chat_Read_State : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<string>(
            name: "Text",
            table: "ChatMessages",
            type: "character varying(500)",
            maxLength: 500,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "character varying(255)",
            oldMaxLength: 255);

        migrationBuilder.CreateTable(
            name: "ChatReads",
            columns: table => new
            {
                UserId = table.Column<int>(type: "integer", nullable: false),
                WishListId = table.Column<int>(type: "integer", nullable: false),
                LastReadMessageId = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ChatReads", x => new { x.UserId, x.WishListId });
                table.ForeignKey(
                    name: "FK_ChatReads_Users_UserId",
                    column: x => x.UserId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_ChatReads_WishLists_WishListId",
                    column: x => x.WishListId,
                    principalTable: "WishLists",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_ChatReads_WishListId",
            table: "ChatReads",
            column: "WishListId");

        // Messages sent before read tracking existed count as read for everyone.
        migrationBuilder.Sql("""
            INSERT INTO "ChatReads" ("UserId", "WishListId", "LastReadMessageId")
            SELECT u."Id", m."WishListId", MAX(m."Id")
            FROM "Users" u CROSS JOIN "ChatMessages" m
            GROUP BY u."Id", m."WishListId";
            """);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "ChatReads");

        migrationBuilder.AlterColumn<string>(
            name: "Text",
            table: "ChatMessages",
            type: "character varying(255)",
            maxLength: 255,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "character varying(500)",
            oldMaxLength: 500);
    }
}
