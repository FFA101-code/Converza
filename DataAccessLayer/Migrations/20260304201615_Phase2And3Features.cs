using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace DataAccessLayer.Migrations
{
    public partial class Phase2And3Features : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "organizationid",
                table: "whatsapp_numbers",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "organizationid",
                table: "userrole",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "organizationid",
                table: "usermaster",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "auto_assign_enabled",
                table: "usergroup",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "organizationid",
                table: "usergroup",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "csat_enabled",
                table: "organization",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "csat_question",
                table: "organization",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "widget_button_text",
                table: "organization",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "widget_color",
                table: "organization",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "widget_position",
                table: "organization",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "widget_show_agent_photo",
                table: "organization",
                type: "bit",
                nullable: false,
                defaultValueSql: "0");

            migrationBuilder.AddColumn<string>(
                name: "widget_welcome_message",
                table: "organization",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "organizationid",
                table: "fcmconfiguration",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "organizationid",
                table: "fb_pages",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "organizationid",
                table: "customers",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "organizationid",
                table: "conversation",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "organizationid",
                table: "channels",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "auto_assignment_configs",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    organizationid = table.Column<int>(type: "int", nullable: false),
                    is_enabled = table.Column<bool>(type: "bit", nullable: false),
                    max_chats_per_agent = table.Column<int>(type: "int", nullable: false),
                    assignment_mode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_auto_assignment_configs", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "canned_response_categories",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    organizationid = table.Column<int>(type: "int", nullable: false),
                    name = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_canned_response_categories", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "canned_responses",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    organizationid = table.Column<int>(type: "int", nullable: false),
                    title = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    content = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    shortcut = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    category_id = table.Column<long>(type: "bigint", nullable: true),
                    created_by = table.Column<long>(type: "bigint", nullable: false),
                    created_on = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false),
                    is_active = table.Column<bool>(type: "bit", nullable: false),
                    is_personal = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_canned_responses", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "conversation_tag_mappings",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    conversation_id = table.Column<long>(type: "bigint", nullable: false),
                    tag_id = table.Column<long>(type: "bigint", nullable: false),
                    added_by = table.Column<long>(type: "bigint", nullable: false),
                    added_on = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_conversation_tag_mappings", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "conversation_tags",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    organizationid = table.Column<int>(type: "int", nullable: false),
                    name = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    color = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_conversation_tags", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "csat_surveys",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    organizationid = table.Column<int>(type: "int", nullable: false),
                    conversation_id = table.Column<long>(type: "bigint", nullable: false),
                    customer_id = table.Column<long>(type: "bigint", nullable: false),
                    rating = table.Column<int>(type: "int", nullable: false),
                    comment = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    submitted_on = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_csat_surveys", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "invitations",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    organizationid = table.Column<int>(type: "int", nullable: false),
                    email = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    token = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    role_name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    user_group_id = table.Column<long>(type: "bigint", nullable: true),
                    invited_by = table.Column<long>(type: "bigint", nullable: false),
                    created_on = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false),
                    expires_on = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false),
                    is_accepted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_invitations", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "onboarding_status",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    organizationid = table.Column<int>(type: "int", nullable: false),
                    has_customized_widget = table.Column<bool>(type: "bit", nullable: false),
                    has_connected_channel = table.Column<bool>(type: "bit", nullable: false),
                    has_invited_agent = table.Column<bool>(type: "bit", nullable: false),
                    has_created_group = table.Column<bool>(type: "bit", nullable: false),
                    has_set_business_hours = table.Column<bool>(type: "bit", nullable: false),
                    is_onboarding_complete = table.Column<bool>(type: "bit", nullable: false),
                    created_on = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false),
                    completed_on = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_onboarding_status", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "smtp_configurations",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    organizationid = table.Column<int>(type: "int", nullable: false),
                    smtp_host = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    smtp_port = table.Column<int>(type: "int", nullable: false),
                    smtp_username = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    smtp_password = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    from_email = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    from_name = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    use_ssl = table.Column<bool>(type: "bit", nullable: false),
                    is_active = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_smtp_configurations", x => x.id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "auto_assignment_configs");

            migrationBuilder.DropTable(
                name: "canned_response_categories");

            migrationBuilder.DropTable(
                name: "canned_responses");

            migrationBuilder.DropTable(
                name: "conversation_tag_mappings");

            migrationBuilder.DropTable(
                name: "conversation_tags");

            migrationBuilder.DropTable(
                name: "csat_surveys");

            migrationBuilder.DropTable(
                name: "invitations");

            migrationBuilder.DropTable(
                name: "onboarding_status");

            migrationBuilder.DropTable(
                name: "smtp_configurations");

            migrationBuilder.DropColumn(
                name: "organizationid",
                table: "whatsapp_numbers");

            migrationBuilder.DropColumn(
                name: "organizationid",
                table: "userrole");

            migrationBuilder.DropColumn(
                name: "organizationid",
                table: "usermaster");

            migrationBuilder.DropColumn(
                name: "auto_assign_enabled",
                table: "usergroup");

            migrationBuilder.DropColumn(
                name: "organizationid",
                table: "usergroup");

            migrationBuilder.DropColumn(
                name: "csat_enabled",
                table: "organization");

            migrationBuilder.DropColumn(
                name: "csat_question",
                table: "organization");

            migrationBuilder.DropColumn(
                name: "widget_button_text",
                table: "organization");

            migrationBuilder.DropColumn(
                name: "widget_color",
                table: "organization");

            migrationBuilder.DropColumn(
                name: "widget_position",
                table: "organization");

            migrationBuilder.DropColumn(
                name: "widget_show_agent_photo",
                table: "organization");

            migrationBuilder.DropColumn(
                name: "widget_welcome_message",
                table: "organization");

            migrationBuilder.DropColumn(
                name: "organizationid",
                table: "fcmconfiguration");

            migrationBuilder.DropColumn(
                name: "organizationid",
                table: "fb_pages");

            migrationBuilder.DropColumn(
                name: "organizationid",
                table: "customers");

            migrationBuilder.DropColumn(
                name: "organizationid",
                table: "conversation");

            migrationBuilder.DropColumn(
                name: "organizationid",
                table: "channels");
        }
    }
}
