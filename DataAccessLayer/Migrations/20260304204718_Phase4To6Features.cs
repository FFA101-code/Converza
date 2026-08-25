using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace DataAccessLayer.Migrations
{
    public partial class Phase4To6Features : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "audit_logs",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    organizationid = table.Column<int>(type: "int", nullable: false),
                    user_id = table.Column<long>(type: "bigint", nullable: false),
                    user_name = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    action = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    entity_type = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    entity_id = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    details = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ip_address = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    created_on = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_audit_logs", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "billing_history",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    organizationid = table.Column<int>(type: "int", nullable: false),
                    subscription_id = table.Column<long>(type: "bigint", nullable: false),
                    invoice_number = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    amount = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    currency = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    billing_date = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false),
                    paid_on = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: true),
                    payment_method = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    external_payment_id = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_billing_history", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "conversation_transfers",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    conversation_id = table.Column<long>(type: "bigint", nullable: false),
                    from_agent_id = table.Column<long>(type: "bigint", nullable: false),
                    to_agent_id = table.Column<long>(type: "bigint", nullable: false),
                    to_group_id = table.Column<long>(type: "bigint", nullable: true),
                    note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    transferred_on = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_conversation_transfers", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "knowledge_base_articles",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    organizationid = table.Column<int>(type: "int", nullable: false),
                    category_id = table.Column<long>(type: "bigint", nullable: false),
                    title = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    content = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    slug = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    view_count = table.Column<int>(type: "int", nullable: false),
                    is_published = table.Column<bool>(type: "bit", nullable: false),
                    created_by = table.Column<long>(type: "bigint", nullable: false),
                    created_on = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false),
                    updated_by = table.Column<long>(type: "bigint", nullable: true),
                    updated_on = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_knowledge_base_articles", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "knowledge_base_categories",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    organizationid = table.Column<int>(type: "int", nullable: false),
                    name = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    icon = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    sort_order = table.Column<int>(type: "int", nullable: false),
                    is_active = table.Column<bool>(type: "bit", nullable: false),
                    created_by = table.Column<long>(type: "bigint", nullable: false),
                    created_on = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_knowledge_base_categories", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "organization_subscriptions",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    organizationid = table.Column<int>(type: "int", nullable: false),
                    plan_id = table.Column<int>(type: "int", nullable: false),
                    status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    billing_cycle = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    start_date = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false),
                    end_date = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: true),
                    trial_ends_on = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: true),
                    is_trial_used = table.Column<bool>(type: "bit", nullable: false),
                    amount_paid = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    currency = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    payment_method = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    external_subscription_id = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    created_on = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false),
                    cancelled_on = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_organization_subscriptions", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "sla_breach_logs",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    organizationid = table.Column<int>(type: "int", nullable: false),
                    conversation_id = table.Column<long>(type: "bigint", nullable: false),
                    sla_policy_id = table.Column<long>(type: "bigint", nullable: false),
                    breach_type = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    breached_on = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false),
                    is_escalated = table.Column<bool>(type: "bit", nullable: false),
                    escalated_to_agent_id = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_sla_breach_logs", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "sla_policies",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    organizationid = table.Column<int>(type: "int", nullable: false),
                    name = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    first_response_minutes = table.Column<int>(type: "int", nullable: false),
                    resolution_minutes = table.Column<int>(type: "int", nullable: false),
                    escalate_on_breach = table.Column<bool>(type: "bit", nullable: false),
                    escalate_to_agent_id = table.Column<long>(type: "bigint", nullable: true),
                    escalate_to_group_id = table.Column<long>(type: "bigint", nullable: true),
                    is_active = table.Column<bool>(type: "bit", nullable: false),
                    created_by = table.Column<long>(type: "bigint", nullable: false),
                    created_on = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_sla_policies", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "subscription_plans",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    monthly_price = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    annual_price = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    max_agents = table.Column<int>(type: "int", nullable: false),
                    max_conversations_per_month = table.Column<int>(type: "int", nullable: false),
                    has_facebook_integration = table.Column<bool>(type: "bit", nullable: false),
                    has_whatsapp_integration = table.Column<bool>(type: "bit", nullable: false),
                    has_csat = table.Column<bool>(type: "bit", nullable: false),
                    has_auto_assignment = table.Column<bool>(type: "bit", nullable: false),
                    has_knowledge_base = table.Column<bool>(type: "bit", nullable: false),
                    has_sla = table.Column<bool>(type: "bit", nullable: false),
                    has_analytics = table.Column<bool>(type: "bit", nullable: false),
                    has_audit_logs = table.Column<bool>(type: "bit", nullable: false),
                    sort_order = table.Column<int>(type: "int", nullable: false),
                    is_active = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_subscription_plans", x => x.id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "audit_logs");

            migrationBuilder.DropTable(
                name: "billing_history");

            migrationBuilder.DropTable(
                name: "conversation_transfers");

            migrationBuilder.DropTable(
                name: "knowledge_base_articles");

            migrationBuilder.DropTable(
                name: "knowledge_base_categories");

            migrationBuilder.DropTable(
                name: "organization_subscriptions");

            migrationBuilder.DropTable(
                name: "sla_breach_logs");

            migrationBuilder.DropTable(
                name: "sla_policies");

            migrationBuilder.DropTable(
                name: "subscription_plans");
        }
    }
}
