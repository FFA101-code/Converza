using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace DataAccessLayer.Migrations
{
    public partial class InitialCreate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "action",
                columns: table => new
                {
                    actionid = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    actionname = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    description = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    parentactionid = table.Column<int>(type: "int", nullable: true),
                    actionorder = table.Column<int>(type: "int", nullable: true),
                    actionurl = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    applicationcode = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    iconstyle = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    isactive = table.Column<bool>(type: "bit", nullable: true),
                    createdby = table.Column<long>(type: "bigint", nullable: true),
                    createddate = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: true),
                    updateby = table.Column<long>(type: "bigint", nullable: true),
                    updatedate = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_action", x => x.actionid);
                });

            migrationBuilder.CreateTable(
                name: "business",
                columns: table => new
                {
                    business_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    offline_message = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    organizationid = table.Column<int>(type: "int", nullable: false),
                    is_active = table.Column<bool>(type: "bit", nullable: false),
                    online_message = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_business", x => x.business_id);
                });

            migrationBuilder.CreateTable(
                name: "channels",
                columns: table => new
                {
                    id = table.Column<string>(type: "nchar(36)", fixedLength: true, maxLength: 36, nullable: false),
                    name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    source = table.Column<int>(type: "int", nullable: true),
                    config_id = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_channels", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "conversation",
                columns: table => new
                {
                    conversationid = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    agentid = table.Column<long>(type: "bigint", nullable: true),
                    groupid = table.Column<long>(type: "bigint", nullable: true),
                    customerid = table.Column<long>(type: "bigint", nullable: true),
                    conversationuid = table.Column<string>(type: "nvarchar(72)", maxLength: 72, nullable: true),
                    content = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    timestamp = table.Column<DateTime>(type: "datetime2(6)", precision: 6, nullable: false),
                    source = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    forwardedto = table.Column<long>(type: "bigint", nullable: true),
                    isagentreplied = table.Column<bool>(type: "bit", nullable: false),
                    replycount = table.Column<int>(type: "int", nullable: false),
                    browserversion = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    os = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    browser = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    city = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    country = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    conversation_type = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    page_id = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    page_name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    status = table.Column<int>(type: "int", nullable: false),
                    is_resolved = table.Column<bool>(type: "bit", nullable: true, defaultValueSql: "0"),
                    timezone = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    is_seen = table.Column<bool>(type: "bit", nullable: true, defaultValueSql: "0"),
                    caption = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_conversation", x => x.conversationid);
                });

            migrationBuilder.CreateTable(
                name: "conversationdetails",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    conversationid = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    fromuserid = table.Column<long>(type: "bigint", nullable: false),
                    touserid = table.Column<long>(type: "bigint", nullable: false),
                    content = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    timestamp = table.Column<DateTime>(type: "datetime2(6)", precision: 6, nullable: false),
                    isfromwidget = table.Column<bool>(type: "bit", nullable: true, defaultValueSql: "0"),
                    tiggerevent = table.Column<int>(type: "int", nullable: false),
                    groupid = table.Column<long>(type: "bigint", nullable: true),
                    type = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    documentorignalname = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    documentname = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    document_type = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    icon = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    timezone = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    is_seen = table.Column<bool>(type: "bit", nullable: true, defaultValueSql: "0"),
                    caption = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    temp_chat_id = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    sendtocustomer = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_conversationdetails", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "customers",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    fullname = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    emailaddress = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    contactno = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    cnic = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ipaddress = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    createddate = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: true),
                    connectionid = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    mobiletoken = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    mobileconnectionid = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_customers", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "fb_pages",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    page_id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    page_name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    page_token = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    created_on = table.Column<DateTime>(type: "datetime2", nullable: false),
                    created_by = table.Column<long>(type: "bigint", nullable: false),
                    is_active = table.Column<bool>(type: "bit", nullable: true, defaultValueSql: "0"),
                    user_id = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_fb_pages", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "fcmconfiguration",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    senderid = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    serverkey = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    iscustomer = table.Column<bool>(type: "bit", nullable: false),
                    apptype = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_fcmconfiguration", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "fcmconfigurationscount",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    customerid = table.Column<long>(type: "bigint", nullable: false),
                    notifications_count = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_fcmconfigurationscount", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "organization",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    name = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    email = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    phone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    address = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    displayname = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    timezone = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    orgcolor = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    logo = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    chat_resolved_message = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_organization", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "topics",
                columns: table => new
                {
                    topic_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    organizationid = table.Column<int>(type: "int", nullable: false),
                    group_id = table.Column<long>(type: "bigint", nullable: false),
                    bot_id = table.Column<long>(type: "bigint", nullable: false),
                    name = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    message = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    profile_pic = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    is_group_assigned = table.Column<bool>(type: "bit", nullable: false),
                    topic_visibility = table.Column<int>(type: "int", nullable: false),
                    custom_text = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    is_trigger_bot = table.Column<bool>(type: "bit", nullable: false),
                    bot_schedule = table.Column<int>(type: "int", nullable: false),
                    is_active = table.Column<bool>(type: "bit", nullable: false, defaultValueSql: "1")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_topics", x => x.topic_id);
                });

            migrationBuilder.CreateTable(
                name: "usergroup",
                columns: table => new
                {
                    usergroupid = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    groupname = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    description = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    isactive = table.Column<bool>(type: "bit", nullable: true),
                    createdby = table.Column<long>(type: "bigint", nullable: true),
                    createddate = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: true),
                    updateby = table.Column<long>(type: "bigint", nullable: true),
                    updatedate = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_usergroup", x => x.usergroupid);
                });

            migrationBuilder.CreateTable(
                name: "usermaster",
                columns: table => new
                {
                    userid = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    firstname = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    lastname = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    username = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    password = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    contactno = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    contactemail = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    lastlogindate = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: true),
                    userblocked = table.Column<bool>(type: "bit", nullable: true),
                    bolckeddate = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: true),
                    isfirstlogin = table.Column<bool>(type: "bit", nullable: true),
                    passwordexpirydate = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: true),
                    loginattemptcount = table.Column<int>(type: "int", nullable: true),
                    isactive = table.Column<bool>(type: "bit", nullable: false),
                    userphoto = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    createdby = table.Column<long>(type: "bigint", nullable: true),
                    createddate = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: true),
                    updatedby = table.Column<long>(type: "bigint", nullable: true),
                    updateddate = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: true),
                    issuperadmin = table.Column<bool>(type: "bit", nullable: false),
                    ispasswordreset = table.Column<bool>(type: "bit", nullable: false),
                    userconnectionid = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    device_token = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    mobileuserconnectionid = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_usermaster", x => x.userid);
                });

            migrationBuilder.CreateTable(
                name: "userrole",
                columns: table => new
                {
                    roleid = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    role = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    isactive = table.Column<bool>(type: "bit", nullable: false),
                    createdby = table.Column<long>(type: "bigint", nullable: true),
                    createddate = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: true),
                    updatedby = table.Column<long>(type: "bigint", nullable: true),
                    updateddate = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: true),
                    issuperadmin = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_userrole", x => x.roleid);
                });

            migrationBuilder.CreateTable(
                name: "whatsapp_numbers",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    phone_id = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    phone_number = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    created_on = table.Column<DateTime>(type: "datetime2", nullable: true),
                    created_by = table.Column<long>(type: "bigint", nullable: true),
                    is_active = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_whatsapp_numbers", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "businessday",
                columns: table => new
                {
                    day_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    business_id = table.Column<int>(type: "int", nullable: true),
                    day_index = table.Column<int>(type: "int", nullable: false),
                    is_active = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("businessday_pkey", x => x.day_id);
                    table.ForeignKey(
                        name: "businessday_business_id_fkey",
                        column: x => x.business_id,
                        principalTable: "business",
                        principalColumn: "business_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "usergroupmapping",
                columns: table => new
                {
                    userid = table.Column<long>(type: "bigint", nullable: false),
                    usergroupid = table.Column<long>(type: "bigint", nullable: false),
                    createdby = table.Column<long>(type: "bigint", nullable: true),
                    createddate = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: true),
                    updateby = table.Column<long>(type: "bigint", nullable: true),
                    updatedate = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_usergroupmapping", x => new { x.userid, x.usergroupid });
                    table.ForeignKey(
                        name: "usergroupmapping_usergroupid_fkey",
                        column: x => x.usergroupid,
                        principalTable: "usergroup",
                        principalColumn: "usergroupid",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "usergroupmapping_userid_fkey",
                        column: x => x.userid,
                        principalTable: "usermaster",
                        principalColumn: "userid",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "roleactionmapping",
                columns: table => new
                {
                    actionid = table.Column<long>(type: "bigint", nullable: false),
                    roleid = table.Column<long>(type: "bigint", nullable: false),
                    accesslevel = table.Column<int>(type: "int", nullable: true),
                    createdby = table.Column<long>(type: "bigint", nullable: true),
                    createddate = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: true),
                    updateby = table.Column<long>(type: "bigint", nullable: true),
                    updatedate = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk__roleacti__474c5838d8a685df", x => new { x.actionid, x.roleid });
                    table.ForeignKey(
                        name: "roleactionmapping_actionid_fkey",
                        column: x => x.actionid,
                        principalTable: "action",
                        principalColumn: "actionid",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "roleactionmapping_roleid_fkey",
                        column: x => x.roleid,
                        principalTable: "userrole",
                        principalColumn: "roleid",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "userrolemapping",
                columns: table => new
                {
                    userid = table.Column<long>(type: "bigint", nullable: false),
                    roleid = table.Column<long>(type: "bigint", nullable: false),
                    createdby = table.Column<long>(type: "bigint", nullable: true),
                    createddate = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: true),
                    updateby = table.Column<long>(type: "bigint", nullable: true),
                    updatedate = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk__userrole__af2760adabf1db40", x => new { x.userid, x.roleid });
                    table.ForeignKey(
                        name: "fk__userrolem__rolei__59063a47",
                        column: x => x.roleid,
                        principalTable: "userrole",
                        principalColumn: "roleid",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk__userrolem__useri__5812160e",
                        column: x => x.userid,
                        principalTable: "usermaster",
                        principalColumn: "userid",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "businesshours",
                columns: table => new
                {
                    hour_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    day_id = table.Column<int>(type: "int", nullable: true),
                    start_time = table.Column<int>(type: "int", nullable: true),
                    end_time = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("businesshours_pkey", x => x.hour_id);
                    table.ForeignKey(
                        name: "businesshours_day_id_fkey",
                        column: x => x.day_id,
                        principalTable: "businessday",
                        principalColumn: "day_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_businessday_business_id",
                table: "businessday",
                column: "business_id");

            migrationBuilder.CreateIndex(
                name: "IX_businesshours_day_id",
                table: "businesshours",
                column: "day_id");

            migrationBuilder.CreateIndex(
                name: "fb_pages_page_id_key",
                table: "fb_pages",
                column: "page_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_roleactionmapping_roleid",
                table: "roleactionmapping",
                column: "roleid");

            migrationBuilder.CreateIndex(
                name: "IX_usergroupmapping_usergroupid",
                table: "usergroupmapping",
                column: "usergroupid");

            migrationBuilder.CreateIndex(
                name: "IX_userrolemapping_roleid",
                table: "userrolemapping",
                column: "roleid");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "businesshours");

            migrationBuilder.DropTable(
                name: "channels");

            migrationBuilder.DropTable(
                name: "conversation");

            migrationBuilder.DropTable(
                name: "conversationdetails");

            migrationBuilder.DropTable(
                name: "customers");

            migrationBuilder.DropTable(
                name: "fb_pages");

            migrationBuilder.DropTable(
                name: "fcmconfiguration");

            migrationBuilder.DropTable(
                name: "fcmconfigurationscount");

            migrationBuilder.DropTable(
                name: "organization");

            migrationBuilder.DropTable(
                name: "roleactionmapping");

            migrationBuilder.DropTable(
                name: "topics");

            migrationBuilder.DropTable(
                name: "usergroupmapping");

            migrationBuilder.DropTable(
                name: "userrolemapping");

            migrationBuilder.DropTable(
                name: "whatsapp_numbers");

            migrationBuilder.DropTable(
                name: "businessday");

            migrationBuilder.DropTable(
                name: "action");

            migrationBuilder.DropTable(
                name: "usergroup");

            migrationBuilder.DropTable(
                name: "userrole");

            migrationBuilder.DropTable(
                name: "usermaster");

            migrationBuilder.DropTable(
                name: "business");
        }
    }
}
