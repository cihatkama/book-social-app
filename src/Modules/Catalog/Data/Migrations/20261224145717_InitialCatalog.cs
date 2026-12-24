using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BookSocial.Catalog.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCatalog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "catalog");

            migrationBuilder.AlterDatabase()
                .Annotation("Npgsql:PostgresExtension:pg_trgm", ",,");

            migrationBuilder.CreateTable(
                name: "authors",
                schema: "catalog",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    search_name = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_authors", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "external_refs",
                schema: "catalog",
                columns: table => new
                {
                    source = table.Column<string>(type: "text", nullable: false),
                    external_id = table.Column<string>(type: "text", nullable: false),
                    entity_type = table.Column<string>(type: "text", nullable: false),
                    entity_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_external_refs", x => new { x.source, x.entity_type, x.external_id });
                });

            migrationBuilder.CreateTable(
                name: "external_searches",
                schema: "catalog",
                columns: table => new
                {
                    source = table.Column<string>(type: "text", nullable: false),
                    query = table.Column<string>(type: "text", nullable: false),
                    language = table.Column<string>(type: "text", nullable: false),
                    searched_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_external_searches", x => new { x.source, x.query, x.language });
                });

            migrationBuilder.CreateTable(
                name: "works",
                schema: "catalog",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    original_title = table.Column<string>(type: "text", nullable: false),
                    first_publish_year = table.Column<int>(type: "integer", nullable: true),
                    source_edition_count = table.Column<int>(type: "integer", nullable: false),
                    search_text = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_works", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "editions",
                schema: "catalog",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    work_id = table.Column<Guid>(type: "uuid", nullable: false),
                    title = table.Column<string>(type: "text", nullable: false),
                    language = table.Column<string>(type: "text", nullable: true),
                    isbn13 = table.Column<string>(type: "text", nullable: true),
                    publisher = table.Column<string>(type: "text", nullable: true),
                    cover_url = table.Column<string>(type: "text", nullable: true),
                    search_title = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_editions", x => x.id);
                    table.ForeignKey(
                        name: "fk_editions_works_work_id",
                        column: x => x.work_id,
                        principalSchema: "catalog",
                        principalTable: "works",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "work_authors",
                schema: "catalog",
                columns: table => new
                {
                    work_id = table.Column<Guid>(type: "uuid", nullable: false),
                    author_id = table.Column<Guid>(type: "uuid", nullable: false),
                    position = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_work_authors", x => new { x.work_id, x.author_id });
                    table.ForeignKey(
                        name: "fk_work_authors_authors_author_id",
                        column: x => x.author_id,
                        principalSchema: "catalog",
                        principalTable: "authors",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_work_authors_works_work_id",
                        column: x => x.work_id,
                        principalSchema: "catalog",
                        principalTable: "works",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_authors_search_name",
                schema: "catalog",
                table: "authors",
                column: "search_name")
                .Annotation("Npgsql:IndexMethod", "gin")
                .Annotation("Npgsql:IndexOperators", new[] { "gin_trgm_ops" });

            migrationBuilder.CreateIndex(
                name: "ix_editions_isbn13",
                schema: "catalog",
                table: "editions",
                column: "isbn13",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_editions_search_title",
                schema: "catalog",
                table: "editions",
                column: "search_title");

            migrationBuilder.CreateIndex(
                name: "ix_editions_work_id",
                schema: "catalog",
                table: "editions",
                column: "work_id");

            migrationBuilder.CreateIndex(
                name: "ix_work_authors_author_id",
                schema: "catalog",
                table: "work_authors",
                column: "author_id");

            migrationBuilder.CreateIndex(
                name: "ix_works_search_text",
                schema: "catalog",
                table: "works",
                column: "search_text")
                .Annotation("Npgsql:IndexMethod", "gin")
                .Annotation("Npgsql:IndexOperators", new[] { "gin_trgm_ops" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "editions",
                schema: "catalog");

            migrationBuilder.DropTable(
                name: "external_refs",
                schema: "catalog");

            migrationBuilder.DropTable(
                name: "external_searches",
                schema: "catalog");

            migrationBuilder.DropTable(
                name: "work_authors",
                schema: "catalog");

            migrationBuilder.DropTable(
                name: "authors",
                schema: "catalog");

            migrationBuilder.DropTable(
                name: "works",
                schema: "catalog");
        }
    }
}
