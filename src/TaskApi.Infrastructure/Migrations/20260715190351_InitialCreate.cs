using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TaskApi.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "master");

            migrationBuilder.CreateTable(
                name: "departments",
                schema: "master",
                columns: table => new
                {
                    id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    initial = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_departments", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "products",
                schema: "master",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    unit_price = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    category_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_products", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "roles",
                schema: "master",
                columns: table => new
                {
                    id = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_roles", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "purchase_requests",
                schema: "master",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    request_no = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    po_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    request_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    department_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    grand_total = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    line_order = table.Column<int>(type: "integer", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    created_by_id = table.Column<string>(type: "text", nullable: true),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updated_by_id = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_purchase_requests", x => x.id);
                    table.ForeignKey(
                        name: "fk_purchase_requests_departments_department_id",
                        column: x => x.department_id,
                        principalSchema: "master",
                        principalTable: "departments",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "users",
                schema: "master",
                columns: table => new
                {
                    id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    department_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    email = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_users", x => x.id);
                    table.ForeignKey(
                        name: "fk_users_departments_department_id",
                        column: x => x.department_id,
                        principalSchema: "master",
                        principalTable: "departments",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "stocks",
                schema: "master",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    product_id = table.Column<Guid>(type: "uuid", nullable: false),
                    quantity = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_stocks", x => x.id);
                    table.ForeignKey(
                        name: "fk_stocks_products_product_id",
                        column: x => x.product_id,
                        principalSchema: "master",
                        principalTable: "products",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "purchase_request_items",
                schema: "master",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    purchase_request_id = table.Column<Guid>(type: "uuid", nullable: false),
                    product_id = table.Column<Guid>(type: "uuid", nullable: false),
                    item_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    qty = table.Column<int>(type: "integer", nullable: false),
                    price = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    total = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_purchase_request_items", x => x.id);
                    table.ForeignKey(
                        name: "fk_purchase_request_items_products_product_id",
                        column: x => x.product_id,
                        principalSchema: "master",
                        principalTable: "products",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_purchase_request_items_purchase_requests_purchase_request_id",
                        column: x => x.purchase_request_id,
                        principalSchema: "master",
                        principalTable: "purchase_requests",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "purchase_request_line_histories",
                schema: "master",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    purchase_request_id = table.Column<Guid>(type: "uuid", nullable: false),
                    type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    notes = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    action_by_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    action_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_purchase_request_line_histories", x => x.id);
                    table.ForeignKey(
                        name: "fk_purchase_request_line_histories_purchase_requests_purchase_",
                        column: x => x.purchase_request_id,
                        principalSchema: "master",
                        principalTable: "purchase_requests",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "purchase_request_lines",
                schema: "master",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    purchase_request_id = table.Column<Guid>(type: "uuid", nullable: false),
                    order = table.Column<int>(type: "integer", nullable: false),
                    type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    is_completed = table.Column<bool>(type: "boolean", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_purchase_request_lines", x => x.id);
                    table.ForeignKey(
                        name: "fk_purchase_request_lines_purchase_requests_purchase_request_id",
                        column: x => x.purchase_request_id,
                        principalSchema: "master",
                        principalTable: "purchase_requests",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "purchase_request_logs",
                schema: "master",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    purchase_request_id = table.Column<Guid>(type: "uuid", nullable: false),
                    description = table.Column<string>(type: "character varying(400)", maxLength: 400, nullable: false),
                    action_by_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    action_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_purchase_request_logs", x => x.id);
                    table.ForeignKey(
                        name: "fk_purchase_request_logs_purchase_requests_purchase_request_id",
                        column: x => x.purchase_request_id,
                        principalSchema: "master",
                        principalTable: "purchase_requests",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "user_role",
                schema: "master",
                columns: table => new
                {
                    user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    role_id = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_user_role", x => new { x.user_id, x.role_id });
                    table.ForeignKey(
                        name: "fk_user_role_roles_role_id",
                        column: x => x.role_id,
                        principalSchema: "master",
                        principalTable: "roles",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_user_role_users_user_id",
                        column: x => x.user_id,
                        principalSchema: "master",
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "purchase_request_line_candidates",
                schema: "master",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    purchase_request_line_id = table.Column<Guid>(type: "uuid", nullable: false),
                    purchase_request_line_history_id = table.Column<Guid>(type: "uuid", nullable: true),
                    candidate_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    department_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_purchase_request_line_candidates", x => x.id);
                    table.ForeignKey(
                        name: "fk_purchase_request_line_candidates_purchase_request_lines_pur",
                        column: x => x.purchase_request_line_id,
                        principalSchema: "master",
                        principalTable: "purchase_request_lines",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                schema: "master",
                table: "departments",
                columns: new[] { "id", "initial", "name" },
                values: new object[,]
                {
                    { "0101", "BOD", "Board of Directors" },
                    { "0110", "Fin", "Finance" },
                    { "0117", "IT", "Information Technology" }
                });

            migrationBuilder.InsertData(
                schema: "master",
                table: "products",
                columns: new[] { "id", "category_id", "code", "name", "unit_price" },
                values: new object[,]
                {
                    { new Guid("11111111-1111-1111-1111-111111111101"), null, "PRD-001", "Laptop 14 inch", 15000000m },
                    { new Guid("11111111-1111-1111-1111-111111111102"), null, "PRD-002", "Wireless Mouse", 250000m },
                    { new Guid("11111111-1111-1111-1111-111111111103"), null, "PRD-003", "Mechanical Keyboard", 750000m },
                    { new Guid("11111111-1111-1111-1111-111111111104"), null, "PRD-004", "27 inch Monitor", 3500000m }
                });

            migrationBuilder.InsertData(
                schema: "master",
                table: "roles",
                columns: new[] { "id", "name" },
                values: new object[,]
                {
                    { "approver", "Approver" },
                    { "requester", "Requester" }
                });

            migrationBuilder.InsertData(
                schema: "master",
                table: "stocks",
                columns: new[] { "id", "product_id", "quantity" },
                values: new object[,]
                {
                    { new Guid("22222222-2222-2222-2222-222222222201"), new Guid("11111111-1111-1111-1111-111111111101"), 25 },
                    { new Guid("22222222-2222-2222-2222-222222222202"), new Guid("11111111-1111-1111-1111-111111111102"), 200 },
                    { new Guid("22222222-2222-2222-2222-222222222203"), new Guid("11111111-1111-1111-1111-111111111103"), 100 },
                    { new Guid("22222222-2222-2222-2222-222222222204"), new Guid("11111111-1111-1111-1111-111111111104"), 40 }
                });

            migrationBuilder.InsertData(
                schema: "master",
                table: "users",
                columns: new[] { "id", "department_id", "email", "name" },
                values: new object[,]
                {
                    { "APP01", "0110", "approver@tob-ins.com", "Approver User" },
                    { "REQ01", "0117", "requester@tob-ins.com", "Requester User" }
                });

            migrationBuilder.CreateIndex(
                name: "ix_products_code",
                schema: "master",
                table: "products",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_purchase_request_items_product_id",
                schema: "master",
                table: "purchase_request_items",
                column: "product_id");

            migrationBuilder.CreateIndex(
                name: "ix_purchase_request_items_purchase_request_id",
                schema: "master",
                table: "purchase_request_items",
                column: "purchase_request_id");

            migrationBuilder.CreateIndex(
                name: "ix_purchase_request_line_candidates_purchase_request_line_id",
                schema: "master",
                table: "purchase_request_line_candidates",
                column: "purchase_request_line_id");

            migrationBuilder.CreateIndex(
                name: "ix_purchase_request_line_histories_purchase_request_id",
                schema: "master",
                table: "purchase_request_line_histories",
                column: "purchase_request_id");

            migrationBuilder.CreateIndex(
                name: "ix_purchase_request_lines_purchase_request_id",
                schema: "master",
                table: "purchase_request_lines",
                column: "purchase_request_id");

            migrationBuilder.CreateIndex(
                name: "ix_purchase_request_logs_purchase_request_id",
                schema: "master",
                table: "purchase_request_logs",
                column: "purchase_request_id");

            migrationBuilder.CreateIndex(
                name: "ix_purchase_requests_department_id",
                schema: "master",
                table: "purchase_requests",
                column: "department_id");

            migrationBuilder.CreateIndex(
                name: "ix_purchase_requests_request_no",
                schema: "master",
                table: "purchase_requests",
                column: "request_no",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_stocks_product_id",
                schema: "master",
                table: "stocks",
                column: "product_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_user_role_role_id",
                schema: "master",
                table: "user_role",
                column: "role_id");

            migrationBuilder.CreateIndex(
                name: "ix_users_department_id",
                schema: "master",
                table: "users",
                column: "department_id");

            migrationBuilder.CreateIndex(
                name: "ix_users_email",
                schema: "master",
                table: "users",
                column: "email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "purchase_request_items",
                schema: "master");

            migrationBuilder.DropTable(
                name: "purchase_request_line_candidates",
                schema: "master");

            migrationBuilder.DropTable(
                name: "purchase_request_line_histories",
                schema: "master");

            migrationBuilder.DropTable(
                name: "purchase_request_logs",
                schema: "master");

            migrationBuilder.DropTable(
                name: "stocks",
                schema: "master");

            migrationBuilder.DropTable(
                name: "user_role",
                schema: "master");

            migrationBuilder.DropTable(
                name: "purchase_request_lines",
                schema: "master");

            migrationBuilder.DropTable(
                name: "products",
                schema: "master");

            migrationBuilder.DropTable(
                name: "roles",
                schema: "master");

            migrationBuilder.DropTable(
                name: "users",
                schema: "master");

            migrationBuilder.DropTable(
                name: "purchase_requests",
                schema: "master");

            migrationBuilder.DropTable(
                name: "departments",
                schema: "master");
        }
    }
}
