using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using DataAccessLayer.Services;

#nullable disable

namespace DataAccessLayer.Models
{
    public partial class converzaContext : DbContext
    {
        private readonly ITenantService _tenantService;

        public converzaContext()
        {

        }

        public converzaContext(DbContextOptions<converzaContext> options)
            : base(options)
        {
        }

        public converzaContext(DbContextOptions<converzaContext> options, ITenantService tenantService)
            : base(options)
        {
            _tenantService = tenantService;
        }

        public virtual DbSet<Action> Actions { get; set; }
        public virtual DbSet<Business> Businesses { get; set; }
        public virtual DbSet<Businessday> Businessdays { get; set; }
        public virtual DbSet<Businesshour> Businesshours { get; set; }
        public virtual DbSet<Channel> Channels { get; set; }
        public virtual DbSet<Conversation> Conversations { get; set; }
        public virtual DbSet<Conversationdetail> Conversationdetails { get; set; }
        public virtual DbSet<Customer> Customers { get; set; }
        public virtual DbSet<FbPage> FbPages { get; set; }
        public virtual DbSet<Fcmconfiguration> Fcmconfigurations { get; set; }
        public virtual DbSet<Fcmconfigurationscount> Fcmconfigurationscounts { get; set; }
        public virtual DbSet<Organization> Organizations { get; set; }
        public virtual DbSet<Roleactionmapping> Roleactionmappings { get; set; }
        public virtual DbSet<Topic> Topics { get; set; }
        public virtual DbSet<Usergroup> Usergroups { get; set; }
        public virtual DbSet<Usergroupmapping> Usergroupmappings { get; set; }
        public virtual DbSet<Usermaster> Usermasters { get; set; }
        public virtual DbSet<Userrole> Userroles { get; set; }
        public virtual DbSet<Userrolemapping> Userrolemappings { get; set; }
        public virtual DbSet<WhatsappNumber> WhatsappNumbers { get; set; }
        public virtual DbSet<SmtpConfiguration> SmtpConfigurations { get; set; }
        public virtual DbSet<Invitation> Invitations { get; set; }
        public virtual DbSet<OnboardingStatus> OnboardingStatuses { get; set; }
        public virtual DbSet<CannedResponse> CannedResponses { get; set; }
        public virtual DbSet<CannedResponseCategory> CannedResponseCategories { get; set; }
        public virtual DbSet<ConversationTag> ConversationTags { get; set; }
        public virtual DbSet<ConversationTagMapping> ConversationTagMappings { get; set; }
        public virtual DbSet<CsatSurvey> CsatSurveys { get; set; }
        public virtual DbSet<AutoAssignmentConfig> AutoAssignmentConfigs { get; set; }
        public virtual DbSet<KnowledgeBaseCategory> KnowledgeBaseCategories { get; set; }
        public virtual DbSet<KnowledgeBaseArticle> KnowledgeBaseArticles { get; set; }
        public virtual DbSet<SlaPolicy> SlaPolicies { get; set; }
        public virtual DbSet<SlaBreachLog> SlaBreachLogs { get; set; }
        public virtual DbSet<ConversationTransfer> ConversationTransfers { get; set; }
        public virtual DbSet<AuditLog> AuditLogs { get; set; }
        public virtual DbSet<SubscriptionPlan> SubscriptionPlans { get; set; }
        public virtual DbSet<OrganizationSubscription> OrganizationSubscriptions { get; set; }
        public virtual DbSet<BillingHistory> BillingHistories { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.
                optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=Converza;Trusted_Connection=True;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //modelBuilder.HasAnnotation("Relational:Collation", "English_United States.1252");

            modelBuilder.Entity<Action>(entity =>
            {
                entity.ToTable("action");

                entity.Property(e => e.Actionid)
                    .HasColumnName("actionid")
                    .UseIdentityColumn();

                entity.Property(e => e.Actionname)
                    .HasMaxLength(200)
                    .HasColumnName("actionname");

                entity.Property(e => e.Actionorder).HasColumnName("actionorder");

                entity.Property(e => e.Actionurl)
                    .HasMaxLength(300)
                    .HasColumnName("actionurl");

                entity.Property(e => e.Applicationcode)
                    .HasMaxLength(500)
                    .HasColumnName("applicationcode");

                entity.Property(e => e.Createdby).HasColumnName("createdby");

                entity.Property(e => e.Createddate)
                    .HasPrecision(3)
                    .HasColumnName("createddate");

                entity.Property(e => e.Description)
                    .HasMaxLength(300)
                    .HasColumnName("description");

                entity.Property(e => e.Iconstyle)
                    .HasMaxLength(30)
                    .HasColumnName("iconstyle");

                entity.Property(e => e.Isactive).HasColumnName("isactive");

                entity.Property(e => e.Parentactionid).HasColumnName("parentactionid");

                entity.Property(e => e.Updateby).HasColumnName("updateby");

                entity.Property(e => e.Updatedate)
                    .HasPrecision(3)
                    .HasColumnName("updatedate");
            });

            modelBuilder.Entity<Business>(entity =>
            {
                entity.ToTable("business");

                entity.Property(e => e.BusinessId)
                    .HasColumnName("business_id")
                    .UseIdentityColumn();

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasColumnName("description");

                entity.Property(e => e.IsActive).HasColumnName("is_active");

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(150)
                    .HasColumnName("name");

                entity.Property(e => e.OfflineMessage)
                    .IsRequired()
                    .HasColumnName("offline_message");

                entity.Property(e => e.OnlineMessage).HasColumnName("online_message");

                entity.Property(e => e.Organizationid).HasColumnName("organizationid");
            });

            modelBuilder.Entity<Businessday>(entity =>
            {
                entity.HasKey(e => e.DayId)
                    .HasName("businessday_pkey");

                entity.ToTable("businessday");

                entity.Property(e => e.DayId)
                    .HasColumnName("day_id")
                    .UseIdentityColumn();

                entity.Property(e => e.BusinessId).HasColumnName("business_id");

                entity.Property(e => e.DayIndex).HasColumnName("day_index");

                entity.Property(e => e.IsActive).HasColumnName("is_active");

                entity.HasOne(d => d.Business)
                    .WithMany(p => p.Businessdays)
                    .HasForeignKey(d => d.BusinessId)
                    .HasConstraintName("businessday_business_id_fkey");
            });

            modelBuilder.Entity<Businesshour>(entity =>
            {
                entity.HasKey(e => e.HourId)
                    .HasName("businesshours_pkey");

                entity.ToTable("businesshours");

                entity.Property(e => e.HourId)
                    .HasColumnName("hour_id")
                    .UseIdentityColumn();

                entity.Property(e => e.DayId).HasColumnName("day_id");

                entity.Property(e => e.EndTime).HasColumnName("end_time");

                entity.Property(e => e.StartTime).HasColumnName("start_time");

                entity.HasOne(d => d.Day)
                    .WithMany(p => p.Businesshours)
                    .HasForeignKey(d => d.DayId)
                    .HasConstraintName("businesshours_day_id_fkey");
            });

            modelBuilder.Entity<Channel>(entity =>
            {
                entity.ToTable("channels");

                entity.Property(e => e.Id)
                    .HasMaxLength(36)
                    .HasColumnName("id")
                    .IsFixedLength(true);

                entity.Property(e => e.ConfigId)
                    .HasColumnType("nvarchar(max)")
                    .HasColumnName("config_id");

                entity.Property(e => e.Name)
                    .HasMaxLength(50)
                    .HasColumnName("name");

                entity.Property(e => e.Source).HasColumnName("source");

                entity.Property(e => e.Organizationid).HasColumnName("organizationid");
            });

            modelBuilder.Entity<Conversation>(entity =>
            {
                entity.ToTable("conversation");

                entity.Property(e => e.Conversationid)
                    .HasColumnName("conversationid")
                    .UseIdentityColumn();

                entity.Property(e => e.Agentid).HasColumnName("agentid");

                entity.Property(e => e.Browser)
                    .HasMaxLength(255)
                    .HasColumnName("browser");

                entity.Property(e => e.Browserversion)
                    .HasMaxLength(255)
                    .HasColumnName("browserversion");

                entity.Property(e => e.Caption)
                    .HasColumnType("nvarchar(max)")
                    .HasColumnName("caption");

                entity.Property(e => e.City)
                    .HasMaxLength(255)
                    .HasColumnName("city");

                entity.Property(e => e.Content)
                    .IsRequired()
                    .HasColumnName("content");

                entity.Property(e => e.ConversationType)
                    .HasMaxLength(255)
                    .HasColumnName("conversation_type");

                entity.Property(e => e.Conversationuid)
                    .HasMaxLength(72)
                    .HasColumnName("conversationuid");

                entity.Property(e => e.Country)
                    .HasMaxLength(255)
                    .HasColumnName("country");

                entity.Property(e => e.Customerid).HasColumnName("customerid");

                entity.Property(e => e.Forwardedto).HasColumnName("forwardedto");

                entity.Property(e => e.Groupid).HasColumnName("groupid");

                entity.Property(e => e.IsResolved)
                    .HasColumnName("is_resolved")
                    .HasDefaultValueSql("0");

                entity.Property(e => e.IsSeen)
                    .HasColumnName("is_seen")
                    .HasDefaultValueSql("0");

                entity.Property(e => e.Isagentreplied).HasColumnName("isagentreplied");

                entity.Property(e => e.Os)
                    .HasMaxLength(255)
                    .HasColumnName("os");

                entity.Property(e => e.PageId)
                    .HasColumnType("nvarchar(max)")
                    .HasColumnName("page_id");

                entity.Property(e => e.PageName)
                    .HasColumnType("nvarchar(max)")
                    .HasColumnName("page_name");

                entity.Property(e => e.Replycount).HasColumnName("replycount");

                entity.Property(e => e.Source)
                    .HasMaxLength(150)
                    .HasColumnName("source");

                entity.Property(e => e.Status).HasColumnName("status");

                entity.Property(e => e.Timestamp)
                    .HasPrecision(6)
                    .HasColumnName("timestamp");

                entity.Property(e => e.Timezone)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("timezone");

                entity.Property(e => e.Organizationid).HasColumnName("organizationid");
            });

            modelBuilder.Entity<Conversationdetail>(entity =>
            {
                entity.ToTable("conversationdetails");

                entity.Property(e => e.Id)
                    .HasColumnName("id")
                    .UseIdentityColumn();

                entity.Property(e => e.Caption)
                    .HasColumnType("nvarchar(max)")
                    .HasColumnName("caption");

                entity.Property(e => e.Content)
                    .IsRequired()
                    .HasColumnName("content");

                entity.Property(e => e.Conversationid)
                    .IsRequired()
                    .HasColumnName("conversationid");

                entity.Property(e => e.DocumentType)
                    .HasMaxLength(255)
                    .HasColumnName("document_type");

                entity.Property(e => e.Documentname)
                    .HasMaxLength(255)
                    .HasColumnName("documentname");

                entity.Property(e => e.Documentorignalname)
                    .HasMaxLength(255)
                    .HasColumnName("documentorignalname");

                entity.Property(e => e.Fromuserid).HasColumnName("fromuserid");

                entity.Property(e => e.Groupid).HasColumnName("groupid");

                entity.Property(e => e.Icon)
                    .HasMaxLength(255)
                    .HasColumnName("icon");

                entity.Property(e => e.IsSeen)
                    .HasColumnName("is_seen")
                    .HasDefaultValueSql("0");

                entity.Property(e => e.Isfromwidget)
                    .HasColumnName("isfromwidget")
                    .HasDefaultValueSql("0");

                entity.Property(e => e.Sendtocustomer).HasColumnName("sendtocustomer");

                entity.Property(e => e.TempChatId).HasColumnName("temp_chat_id");

                entity.Property(e => e.Tiggerevent).HasColumnName("tiggerevent");

                entity.Property(e => e.Timestamp)
                    .HasPrecision(6)
                    .HasColumnName("timestamp");

                entity.Property(e => e.Timezone)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("timezone");

                entity.Property(e => e.Touserid).HasColumnName("touserid");

                entity.Property(e => e.Type).HasColumnName("type");
            });

            modelBuilder.Entity<Customer>(entity =>
            {
                entity.ToTable("customers");

                entity.Property(e => e.Id)
                    .HasColumnName("id")
                    .UseIdentityColumn();

                entity.Property(e => e.Cnic)
                    .HasMaxLength(50)
                    .HasColumnName("cnic");

                entity.Property(e => e.Connectionid)
                    .HasMaxLength(50)
                    .HasColumnName("connectionid");

                entity.Property(e => e.Contactno)
                    .HasMaxLength(50)
                    .HasColumnName("contactno");

                entity.Property(e => e.Createddate)
                    .HasPrecision(3)
                    .HasColumnName("createddate");

                entity.Property(e => e.Emailaddress)
                    .HasMaxLength(50)
                    .HasColumnName("emailaddress");

                entity.Property(e => e.Fullname)
                    .IsRequired()
                    .HasMaxLength(150)
                    .HasColumnName("fullname");

                entity.Property(e => e.Ipaddress)
                    .HasMaxLength(50)
                    .HasColumnName("ipaddress");

                entity.Property(e => e.Mobileconnectionid)
                    .HasMaxLength(50)
                    .HasColumnName("mobileconnectionid");

                entity.Property(e => e.Mobiletoken)
                    .HasColumnType("nvarchar(max)")
                    .HasColumnName("mobiletoken");

                entity.Property(e => e.Organizationid).HasColumnName("organizationid");
            });

            modelBuilder.Entity<FbPage>(entity =>
            {
                entity.ToTable("fb_pages");

                entity.HasIndex(e => e.PageId, "fb_pages_page_id_key")
                    .IsUnique();

                entity.Property(e => e.Id)
                    .HasColumnName("id")
                    .UseIdentityColumn();

                entity.Property(e => e.CreatedBy).HasColumnName("created_by");

                entity.Property(e => e.CreatedOn).HasColumnName("created_on");

                entity.Property(e => e.IsActive)
                    .HasColumnName("is_active")
                    .HasDefaultValueSql("0");

                entity.Property(e => e.PageId)
                    .IsRequired()
                    .HasColumnType("nvarchar(450)")
                    .HasColumnName("page_id");

                entity.Property(e => e.PageName)
                    .IsRequired()
                    .HasMaxLength(150)
                    .HasColumnName("page_name");

                entity.Property(e => e.PageToken)
                    .IsRequired()
                    .HasColumnType("nvarchar(max)")
                    .HasColumnName("page_token");

                entity.Property(e => e.UserId)
                    .IsRequired()
                    .HasColumnType("nvarchar(max)")
                    .HasColumnName("user_id");

                entity.Property(e => e.Organizationid).HasColumnName("organizationid");
            });

            modelBuilder.Entity<Fcmconfiguration>(entity =>
            {
                entity.ToTable("fcmconfiguration");

                entity.Property(e => e.Id)
                    .HasColumnName("id")
                    .UseIdentityColumn();

                entity.Property(e => e.Apptype)
                    .IsRequired()
                    .HasMaxLength(150)
                    .HasColumnName("apptype");

                entity.Property(e => e.Iscustomer).HasColumnName("iscustomer");

                entity.Property(e => e.Senderid)
                    .IsRequired()
                    .HasMaxLength(150)
                    .HasColumnName("senderid");

                entity.Property(e => e.Serverkey)
                    .IsRequired()
                    .HasColumnName("serverkey");

                entity.Property(e => e.Organizationid).HasColumnName("organizationid");
            });

            modelBuilder.Entity<Fcmconfigurationscount>(entity =>
            {
                entity.ToTable("fcmconfigurationscount");

                entity.Property(e => e.Id)
                    .HasColumnName("id")
                    .UseIdentityColumn();

                entity.Property(e => e.Customerid).HasColumnName("customerid");

                entity.Property(e => e.NotificationsCount).HasColumnName("notifications_count");
            });

            modelBuilder.Entity<Organization>(entity =>
            {
                entity.ToTable("organization");

                entity.Property(e => e.Id)
                    .HasColumnName("id")
                    .UseIdentityColumn();

                entity.Property(e => e.Address)
                    .HasMaxLength(255)
                    .HasColumnName("address");

                entity.Property(e => e.ChatResolvedMessage).HasColumnName("chat_resolved_message");

                entity.Property(e => e.Displayname)
                    .HasMaxLength(255)
                    .HasColumnName("displayname");

                entity.Property(e => e.Email)
                    .HasMaxLength(255)
                    .HasColumnName("email");

                entity.Property(e => e.Logo)
                    .HasMaxLength(255)
                    .HasColumnName("logo");

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(255)
                    .HasColumnName("name");

                entity.Property(e => e.Orgcolor)
                    .HasMaxLength(10)
                    .HasColumnName("orgcolor");

                entity.Property(e => e.Phone)
                    .HasMaxLength(20)
                    .HasColumnName("phone");

                entity.Property(e => e.Timezone)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("timezone");

                entity.Property(e => e.WidgetWelcomeMessage).HasColumnName("widget_welcome_message");
                entity.Property(e => e.WidgetColor).HasMaxLength(10).HasColumnName("widget_color");
                entity.Property(e => e.WidgetPosition).HasMaxLength(20).HasColumnName("widget_position");
                entity.Property(e => e.WidgetButtonText).HasMaxLength(100).HasColumnName("widget_button_text");
                entity.Property(e => e.WidgetShowAgentPhoto).HasColumnName("widget_show_agent_photo").HasDefaultValueSql("0");
                entity.Property(e => e.CsatEnabled).HasColumnName("csat_enabled");
                entity.Property(e => e.CsatQuestion).HasColumnName("csat_question");
            });

            modelBuilder.Entity<Roleactionmapping>(entity =>
            {
                entity.HasKey(e => new { e.Actionid, e.Roleid })
                    .HasName("pk__roleacti__474c5838d8a685df");

                entity.ToTable("roleactionmapping");

                entity.Property(e => e.Actionid).HasColumnName("actionid");

                entity.Property(e => e.Roleid).HasColumnName("roleid");

                entity.Property(e => e.Accesslevel).HasColumnName("accesslevel");

                entity.Property(e => e.Createdby).HasColumnName("createdby");

                entity.Property(e => e.Createddate)
                    .HasPrecision(3)
                    .HasColumnName("createddate");

                entity.Property(e => e.Updateby).HasColumnName("updateby");

                entity.Property(e => e.Updatedate)
                    .HasPrecision(3)
                    .HasColumnName("updatedate");

                entity.HasOne(d => d.Action)
                    .WithMany(p => p.Roleactionmappings)
                    .HasForeignKey(d => d.Actionid)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("roleactionmapping_actionid_fkey");

                entity.HasOne(d => d.Role)
                    .WithMany(p => p.Roleactionmappings)
                    .HasForeignKey(d => d.Roleid)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("roleactionmapping_roleid_fkey");
            });

            modelBuilder.Entity<Topic>(entity =>
            {
                entity.ToTable("topics");

                entity.Property(e => e.TopicId)
                    .HasColumnName("topic_id")
                    .UseIdentityColumn();

                entity.Property(e => e.BotId).HasColumnName("bot_id");

                entity.Property(e => e.BotSchedule).HasColumnName("bot_schedule");

                entity.Property(e => e.CustomText).HasColumnName("custom_text");

                entity.Property(e => e.GroupId).HasColumnName("group_id");

                entity.Property(e => e.IsActive)
                    .IsRequired()
                    .HasColumnName("is_active")
                    .HasDefaultValueSql("1");

                entity.Property(e => e.IsGroupAssigned).HasColumnName("is_group_assigned");

                entity.Property(e => e.IsTriggerBot).HasColumnName("is_trigger_bot");

                entity.Property(e => e.Message)
                    .IsRequired()
                    .HasMaxLength(255)
                    .HasColumnName("message");

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(255)
                    .HasColumnName("name");

                entity.Property(e => e.Organizationid).HasColumnName("organizationid");

                entity.Property(e => e.ProfilePic).HasColumnName("profile_pic");

                entity.Property(e => e.TopicVisibility).HasColumnName("topic_visibility");
            });

            modelBuilder.Entity<Usergroup>(entity =>
            {
                entity.ToTable("usergroup");

                entity.Property(e => e.Usergroupid)
                    .HasColumnName("usergroupid")
                    .UseIdentityColumn();

                entity.Property(e => e.Createdby).HasColumnName("createdby");

                entity.Property(e => e.Createddate)
                    .HasPrecision(3)
                    .HasColumnName("createddate");

                entity.Property(e => e.Description)
                    .HasMaxLength(300)
                    .HasColumnName("description");

                entity.Property(e => e.Groupname)
                    .IsRequired()
                    .HasMaxLength(200)
                    .HasColumnName("groupname");

                entity.Property(e => e.Isactive).HasColumnName("isactive");

                entity.Property(e => e.Updateby).HasColumnName("updateby");

                entity.Property(e => e.Updatedate)
                    .HasPrecision(3)
                    .HasColumnName("updatedate");

                entity.Property(e => e.Organizationid).HasColumnName("organizationid");
                entity.Property(e => e.AutoAssignEnabled).HasColumnName("auto_assign_enabled");
            });

            modelBuilder.Entity<Usergroupmapping>(entity =>
            {
                entity.HasKey(e => new { e.Userid, e.Usergroupid })
                    .HasName("pk_usergroupmapping");

                entity.ToTable("usergroupmapping");

                entity.Property(e => e.Userid).HasColumnName("userid");

                entity.Property(e => e.Usergroupid).HasColumnName("usergroupid");

                entity.Property(e => e.Createdby).HasColumnName("createdby");

                entity.Property(e => e.Createddate)
                    .HasPrecision(3)
                    .HasColumnName("createddate");

                entity.Property(e => e.Updateby).HasColumnName("updateby");

                entity.Property(e => e.Updatedate)
                    .HasPrecision(3)
                    .HasColumnName("updatedate");

                entity.HasOne(d => d.Usergroup)
                    .WithMany(p => p.Usergroupmappings)
                    .HasForeignKey(d => d.Usergroupid)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("usergroupmapping_usergroupid_fkey");

                entity.HasOne(d => d.User)
                    .WithMany(p => p.Usergroupmappings)
                    .HasForeignKey(d => d.Userid)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("usergroupmapping_userid_fkey");
            });

            modelBuilder.Entity<Usermaster>(entity =>
            {
                entity.HasKey(e => e.Userid)
                    .HasName("pk_usermaster");

                entity.ToTable("usermaster");

                entity.Property(e => e.Userid)
                    .HasColumnName("userid")
                    .UseIdentityColumn();

                entity.Property(e => e.Bolckeddate)
                    .HasPrecision(3)
                    .HasColumnName("bolckeddate");

                entity.Property(e => e.Contactemail)
                    .IsRequired()
                    .HasMaxLength(150)
                    .HasColumnName("contactemail");

                entity.Property(e => e.Contactno)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("contactno");

                entity.Property(e => e.Createdby).HasColumnName("createdby");

                entity.Property(e => e.Createddate)
                    .HasPrecision(3)
                    .HasColumnName("createddate");

                entity.Property(e => e.DeviceToken)
                    .HasColumnType("nvarchar(max)")
                    .HasColumnName("device_token");

                entity.Property(e => e.Firstname)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasColumnName("firstname");

                entity.Property(e => e.Isactive).HasColumnName("isactive");

                entity.Property(e => e.Isfirstlogin).HasColumnName("isfirstlogin");

                entity.Property(e => e.Ispasswordreset).HasColumnName("ispasswordreset");

                entity.Property(e => e.Issuperadmin).HasColumnName("issuperadmin");

                entity.Property(e => e.Lastlogindate)
                    .HasPrecision(3)
                    .HasColumnName("lastlogindate");

                entity.Property(e => e.Lastname)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasColumnName("lastname");

                entity.Property(e => e.Loginattemptcount).HasColumnName("loginattemptcount");

                entity.Property(e => e.Mobileuserconnectionid)
                    .HasMaxLength(50)
                    .HasColumnName("mobileuserconnectionid");

                entity.Property(e => e.Password)
                    .IsRequired()
                    .HasMaxLength(200)
                    .HasColumnName("password");

                entity.Property(e => e.Passwordexpirydate)
                    .HasPrecision(3)
                    .HasColumnName("passwordexpirydate");

                entity.Property(e => e.Updatedby).HasColumnName("updatedby");

                entity.Property(e => e.Updateddate)
                    .HasPrecision(3)
                    .HasColumnName("updateddate");

                entity.Property(e => e.Userblocked).HasColumnName("userblocked");

                entity.Property(e => e.Userconnectionid)
                    .HasMaxLength(50)
                    .HasColumnName("userconnectionid");

                entity.Property(e => e.Username)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasColumnName("username");

                entity.Property(e => e.Userphoto)
                    .HasMaxLength(1000)
                    .HasColumnName("userphoto");

                entity.Property(e => e.Organizationid).HasColumnName("organizationid");
            });

            modelBuilder.Entity<Userrole>(entity =>
            {
                entity.HasKey(e => e.Roleid)
                    .HasName("pk_userrole");

                entity.ToTable("userrole");

                entity.Property(e => e.Roleid)
                    .HasColumnName("roleid")
                    .UseIdentityColumn();

                entity.Property(e => e.Createdby).HasColumnName("createdby");

                entity.Property(e => e.Createddate)
                    .HasPrecision(3)
                    .HasColumnName("createddate");

                entity.Property(e => e.Description)
                    .HasMaxLength(500)
                    .HasColumnName("description");

                entity.Property(e => e.Isactive).HasColumnName("isactive");

                entity.Property(e => e.Issuperadmin).HasColumnName("issuperadmin");

                entity.Property(e => e.Role)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("role");

                entity.Property(e => e.Updatedby).HasColumnName("updatedby");

                entity.Property(e => e.Updateddate)
                    .HasPrecision(3)
                    .HasColumnName("updateddate");

                entity.Property(e => e.Organizationid).HasColumnName("organizationid");
            });

            modelBuilder.Entity<Userrolemapping>(entity =>
            {
                entity.HasKey(e => new { e.Userid, e.Roleid })
                    .HasName("pk__userrole__af2760adabf1db40");

                entity.ToTable("userrolemapping");

                entity.Property(e => e.Userid).HasColumnName("userid");

                entity.Property(e => e.Roleid).HasColumnName("roleid");

                entity.Property(e => e.Createdby).HasColumnName("createdby");

                entity.Property(e => e.Createddate)
                    .HasPrecision(3)
                    .HasColumnName("createddate");

                entity.Property(e => e.Updateby).HasColumnName("updateby");

                entity.Property(e => e.Updatedate)
                    .HasPrecision(3)
                    .HasColumnName("updatedate");

                entity.HasOne(d => d.Role)
                    .WithMany(p => p.Userrolemappings)
                    .HasForeignKey(d => d.Roleid)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("fk__userrolem__rolei__59063a47");

                entity.HasOne(d => d.User)
                    .WithMany(p => p.Userrolemappings)
                    .HasForeignKey(d => d.Userid)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("fk__userrolem__useri__5812160e");
            });

            modelBuilder.Entity<WhatsappNumber>(entity =>
            {
                entity.ToTable("whatsapp_numbers");

                entity.Property(e => e.Id)
                    .HasColumnName("id")
                    .UseIdentityColumn();

                entity.Property(e => e.CreatedBy).HasColumnName("created_by");

                entity.Property(e => e.CreatedOn).HasColumnName("created_on");

                entity.Property(e => e.IsActive).HasColumnName("is_active");

                entity.Property(e => e.PhoneId)
                    .IsRequired()
                    .HasColumnType("nvarchar(max)")
                    .HasColumnName("phone_id");

                entity.Property(e => e.PhoneNumber)
                    .IsRequired()
                    .HasColumnType("nvarchar(max)")
                    .HasColumnName("phone_number");

                entity.Property(e => e.Organizationid).HasColumnName("organizationid");
            });

            modelBuilder.Entity<SmtpConfiguration>(entity =>
            {
                entity.ToTable("smtp_configurations");

                entity.Property(e => e.Id)
                    .HasColumnName("id")
                    .UseIdentityColumn();

                entity.Property(e => e.Organizationid).HasColumnName("organizationid");
                entity.Property(e => e.SmtpHost).HasMaxLength(255).HasColumnName("smtp_host");
                entity.Property(e => e.SmtpPort).HasColumnName("smtp_port");
                entity.Property(e => e.SmtpUsername).HasMaxLength(255).HasColumnName("smtp_username");
                entity.Property(e => e.SmtpPassword).HasColumnName("smtp_password");
                entity.Property(e => e.FromEmail).HasMaxLength(255).HasColumnName("from_email");
                entity.Property(e => e.FromName).HasMaxLength(255).HasColumnName("from_name");
                entity.Property(e => e.UseSsl).HasColumnName("use_ssl");
                entity.Property(e => e.IsActive).HasColumnName("is_active");
            });

            modelBuilder.Entity<Invitation>(entity =>
            {
                entity.ToTable("invitations");

                entity.Property(e => e.Id)
                    .HasColumnName("id")
                    .UseIdentityColumn();

                entity.Property(e => e.Organizationid).HasColumnName("organizationid");
                entity.Property(e => e.Email).IsRequired().HasMaxLength(255).HasColumnName("email");
                entity.Property(e => e.Token).IsRequired().HasMaxLength(100).HasColumnName("token");
                entity.Property(e => e.RoleName).HasMaxLength(50).HasColumnName("role_name");
                entity.Property(e => e.UserGroupId).HasColumnName("user_group_id");
                entity.Property(e => e.InvitedBy).HasColumnName("invited_by");
                entity.Property(e => e.CreatedOn).HasPrecision(3).HasColumnName("created_on");
                entity.Property(e => e.ExpiresOn).HasPrecision(3).HasColumnName("expires_on");
                entity.Property(e => e.IsAccepted).HasColumnName("is_accepted");
            });

            modelBuilder.Entity<OnboardingStatus>(entity =>
            {
                entity.ToTable("onboarding_status");

                entity.Property(e => e.Id)
                    .HasColumnName("id")
                    .UseIdentityColumn();

                entity.Property(e => e.Organizationid).HasColumnName("organizationid");
                entity.Property(e => e.HasCustomizedWidget).HasColumnName("has_customized_widget");
                entity.Property(e => e.HasConnectedChannel).HasColumnName("has_connected_channel");
                entity.Property(e => e.HasInvitedAgent).HasColumnName("has_invited_agent");
                entity.Property(e => e.HasCreatedGroup).HasColumnName("has_created_group");
                entity.Property(e => e.HasSetBusinessHours).HasColumnName("has_set_business_hours");
                entity.Property(e => e.IsOnboardingComplete).HasColumnName("is_onboarding_complete");
                entity.Property(e => e.CreatedOn).HasPrecision(3).HasColumnName("created_on");
                entity.Property(e => e.CompletedOn).HasPrecision(3).HasColumnName("completed_on");
            });

            modelBuilder.Entity<CannedResponse>(entity =>
            {
                entity.ToTable("canned_responses");

                entity.Property(e => e.Id)
                    .HasColumnName("id")
                    .UseIdentityColumn();

                entity.Property(e => e.Organizationid).HasColumnName("organizationid");
                entity.Property(e => e.Title).HasMaxLength(255).HasColumnName("title");
                entity.Property(e => e.Content).HasColumnName("content");
                entity.Property(e => e.Shortcut).HasMaxLength(50).HasColumnName("shortcut");
                entity.Property(e => e.CategoryId).HasColumnName("category_id");
                entity.Property(e => e.CreatedBy).HasColumnName("created_by");
                entity.Property(e => e.CreatedOn).HasPrecision(3).HasColumnName("created_on");
                entity.Property(e => e.IsActive).HasColumnName("is_active");
                entity.Property(e => e.IsPersonal).HasColumnName("is_personal");
            });

            modelBuilder.Entity<CannedResponseCategory>(entity =>
            {
                entity.ToTable("canned_response_categories");

                entity.Property(e => e.Id)
                    .HasColumnName("id")
                    .UseIdentityColumn();

                entity.Property(e => e.Organizationid).HasColumnName("organizationid");
                entity.Property(e => e.Name).HasMaxLength(255).HasColumnName("name");
            });

            modelBuilder.Entity<ConversationTag>(entity =>
            {
                entity.ToTable("conversation_tags");

                entity.Property(e => e.Id)
                    .HasColumnName("id")
                    .UseIdentityColumn();

                entity.Property(e => e.Organizationid).HasColumnName("organizationid");
                entity.Property(e => e.Name).HasMaxLength(255).HasColumnName("name");
                entity.Property(e => e.Color).HasMaxLength(10).HasColumnName("color");
            });

            modelBuilder.Entity<ConversationTagMapping>(entity =>
            {
                entity.ToTable("conversation_tag_mappings");

                entity.Property(e => e.Id)
                    .HasColumnName("id")
                    .UseIdentityColumn();

                entity.Property(e => e.ConversationId).HasColumnName("conversation_id");
                entity.Property(e => e.TagId).HasColumnName("tag_id");
                entity.Property(e => e.AddedBy).HasColumnName("added_by");
                entity.Property(e => e.AddedOn).HasPrecision(3).HasColumnName("added_on");
            });

            modelBuilder.Entity<CsatSurvey>(entity =>
            {
                entity.ToTable("csat_surveys");

                entity.Property(e => e.Id)
                    .HasColumnName("id")
                    .UseIdentityColumn();

                entity.Property(e => e.Organizationid).HasColumnName("organizationid");
                entity.Property(e => e.ConversationId).HasColumnName("conversation_id");
                entity.Property(e => e.CustomerId).HasColumnName("customer_id");
                entity.Property(e => e.Rating).HasColumnName("rating");
                entity.Property(e => e.Comment).HasColumnName("comment");
                entity.Property(e => e.SubmittedOn).HasPrecision(3).HasColumnName("submitted_on");
            });

            modelBuilder.Entity<AutoAssignmentConfig>(entity =>
            {
                entity.ToTable("auto_assignment_configs");

                entity.Property(e => e.Id)
                    .HasColumnName("id")
                    .UseIdentityColumn();

                entity.Property(e => e.Organizationid).HasColumnName("organizationid");
                entity.Property(e => e.IsEnabled).HasColumnName("is_enabled");
                entity.Property(e => e.MaxChatsPerAgent).HasColumnName("max_chats_per_agent");
                entity.Property(e => e.AssignmentMode).HasMaxLength(50).HasColumnName("assignment_mode");
            });

            modelBuilder.Entity<KnowledgeBaseCategory>(entity =>
            {
                entity.ToTable("knowledge_base_categories");
                entity.Property(e => e.Id).HasColumnName("id").UseIdentityColumn();
                entity.Property(e => e.Organizationid).HasColumnName("organizationid");
                entity.Property(e => e.Name).HasMaxLength(255).HasColumnName("name");
                entity.Property(e => e.Description).HasColumnName("description");
                entity.Property(e => e.Icon).HasMaxLength(100).HasColumnName("icon");
                entity.Property(e => e.SortOrder).HasColumnName("sort_order");
                entity.Property(e => e.IsActive).HasColumnName("is_active");
                entity.Property(e => e.CreatedBy).HasColumnName("created_by");
                entity.Property(e => e.CreatedOn).HasPrecision(3).HasColumnName("created_on");
            });

            modelBuilder.Entity<KnowledgeBaseArticle>(entity =>
            {
                entity.ToTable("knowledge_base_articles");
                entity.Property(e => e.Id).HasColumnName("id").UseIdentityColumn();
                entity.Property(e => e.Organizationid).HasColumnName("organizationid");
                entity.Property(e => e.CategoryId).HasColumnName("category_id");
                entity.Property(e => e.Title).HasMaxLength(500).HasColumnName("title");
                entity.Property(e => e.Content).HasColumnName("content");
                entity.Property(e => e.Slug).HasMaxLength(500).HasColumnName("slug");
                entity.Property(e => e.ViewCount).HasColumnName("view_count");
                entity.Property(e => e.IsPublished).HasColumnName("is_published");
                entity.Property(e => e.CreatedBy).HasColumnName("created_by");
                entity.Property(e => e.CreatedOn).HasPrecision(3).HasColumnName("created_on");
                entity.Property(e => e.UpdatedBy).HasColumnName("updated_by");
                entity.Property(e => e.UpdatedOn).HasPrecision(3).HasColumnName("updated_on");
            });

            modelBuilder.Entity<SlaPolicy>(entity =>
            {
                entity.ToTable("sla_policies");
                entity.Property(e => e.Id).HasColumnName("id").UseIdentityColumn();
                entity.Property(e => e.Organizationid).HasColumnName("organizationid");
                entity.Property(e => e.Name).HasMaxLength(255).HasColumnName("name");
                entity.Property(e => e.FirstResponseMinutes).HasColumnName("first_response_minutes");
                entity.Property(e => e.ResolutionMinutes).HasColumnName("resolution_minutes");
                entity.Property(e => e.EscalateOnBreach).HasColumnName("escalate_on_breach");
                entity.Property(e => e.EscalateToAgentId).HasColumnName("escalate_to_agent_id");
                entity.Property(e => e.EscalateToGroupId).HasColumnName("escalate_to_group_id");
                entity.Property(e => e.IsActive).HasColumnName("is_active");
                entity.Property(e => e.CreatedBy).HasColumnName("created_by");
                entity.Property(e => e.CreatedOn).HasPrecision(3).HasColumnName("created_on");
            });

            modelBuilder.Entity<SlaBreachLog>(entity =>
            {
                entity.ToTable("sla_breach_logs");
                entity.Property(e => e.Id).HasColumnName("id").UseIdentityColumn();
                entity.Property(e => e.Organizationid).HasColumnName("organizationid");
                entity.Property(e => e.ConversationId).HasColumnName("conversation_id");
                entity.Property(e => e.SlaPolicyId).HasColumnName("sla_policy_id");
                entity.Property(e => e.BreachType).HasMaxLength(50).HasColumnName("breach_type");
                entity.Property(e => e.BreachedOn).HasPrecision(3).HasColumnName("breached_on");
                entity.Property(e => e.IsEscalated).HasColumnName("is_escalated");
                entity.Property(e => e.EscalatedToAgentId).HasColumnName("escalated_to_agent_id");
            });

            modelBuilder.Entity<ConversationTransfer>(entity =>
            {
                entity.ToTable("conversation_transfers");
                entity.Property(e => e.Id).HasColumnName("id").UseIdentityColumn();
                entity.Property(e => e.ConversationId).HasColumnName("conversation_id");
                entity.Property(e => e.FromAgentId).HasColumnName("from_agent_id");
                entity.Property(e => e.ToAgentId).HasColumnName("to_agent_id");
                entity.Property(e => e.ToGroupId).HasColumnName("to_group_id");
                entity.Property(e => e.Note).HasColumnName("note");
                entity.Property(e => e.TransferredOn).HasPrecision(3).HasColumnName("transferred_on");
            });

            modelBuilder.Entity<AuditLog>(entity =>
            {
                entity.ToTable("audit_logs");
                entity.Property(e => e.Id).HasColumnName("id").UseIdentityColumn();
                entity.Property(e => e.Organizationid).HasColumnName("organizationid");
                entity.Property(e => e.UserId).HasColumnName("user_id");
                entity.Property(e => e.UserName).HasMaxLength(255).HasColumnName("user_name");
                entity.Property(e => e.Action).HasMaxLength(100).HasColumnName("action");
                entity.Property(e => e.EntityType).HasMaxLength(100).HasColumnName("entity_type");
                entity.Property(e => e.EntityId).HasMaxLength(100).HasColumnName("entity_id");
                entity.Property(e => e.Details).HasColumnName("details");
                entity.Property(e => e.IpAddress).HasMaxLength(50).HasColumnName("ip_address");
                entity.Property(e => e.CreatedOn).HasPrecision(3).HasColumnName("created_on");
            });

            modelBuilder.Entity<SubscriptionPlan>(entity =>
            {
                entity.ToTable("subscription_plans");
                entity.Property(e => e.Id).HasColumnName("id").UseIdentityColumn();
                entity.Property(e => e.Name).HasMaxLength(100).HasColumnName("name");
                entity.Property(e => e.Description).HasColumnName("description");
                entity.Property(e => e.MonthlyPrice).HasColumnType("decimal(10,2)").HasColumnName("monthly_price");
                entity.Property(e => e.AnnualPrice).HasColumnType("decimal(10,2)").HasColumnName("annual_price");
                entity.Property(e => e.MaxAgents).HasColumnName("max_agents");
                entity.Property(e => e.MaxConversationsPerMonth).HasColumnName("max_conversations_per_month");
                entity.Property(e => e.HasFacebookIntegration).HasColumnName("has_facebook_integration");
                entity.Property(e => e.HasWhatsAppIntegration).HasColumnName("has_whatsapp_integration");
                entity.Property(e => e.HasCsat).HasColumnName("has_csat");
                entity.Property(e => e.HasAutoAssignment).HasColumnName("has_auto_assignment");
                entity.Property(e => e.HasKnowledgeBase).HasColumnName("has_knowledge_base");
                entity.Property(e => e.HasSla).HasColumnName("has_sla");
                entity.Property(e => e.HasAnalytics).HasColumnName("has_analytics");
                entity.Property(e => e.HasAuditLogs).HasColumnName("has_audit_logs");
                entity.Property(e => e.SortOrder).HasColumnName("sort_order");
                entity.Property(e => e.IsActive).HasColumnName("is_active");
            });

            modelBuilder.Entity<OrganizationSubscription>(entity =>
            {
                entity.ToTable("organization_subscriptions");
                entity.Property(e => e.Id).HasColumnName("id").UseIdentityColumn();
                entity.Property(e => e.Organizationid).HasColumnName("organizationid");
                entity.Property(e => e.PlanId).HasColumnName("plan_id");
                entity.Property(e => e.Status).HasMaxLength(50).HasColumnName("status");
                entity.Property(e => e.BillingCycle).HasMaxLength(20).HasColumnName("billing_cycle");
                entity.Property(e => e.StartDate).HasPrecision(3).HasColumnName("start_date");
                entity.Property(e => e.EndDate).HasPrecision(3).HasColumnName("end_date");
                entity.Property(e => e.TrialEndsOn).HasPrecision(3).HasColumnName("trial_ends_on");
                entity.Property(e => e.IsTrialUsed).HasColumnName("is_trial_used");
                entity.Property(e => e.AmountPaid).HasColumnType("decimal(10,2)").HasColumnName("amount_paid");
                entity.Property(e => e.Currency).HasMaxLength(10).HasColumnName("currency");
                entity.Property(e => e.PaymentMethod).HasMaxLength(50).HasColumnName("payment_method");
                entity.Property(e => e.ExternalSubscriptionId).HasMaxLength(255).HasColumnName("external_subscription_id");
                entity.Property(e => e.CreatedOn).HasPrecision(3).HasColumnName("created_on");
                entity.Property(e => e.CancelledOn).HasPrecision(3).HasColumnName("cancelled_on");
            });

            modelBuilder.Entity<BillingHistory>(entity =>
            {
                entity.ToTable("billing_history");
                entity.Property(e => e.Id).HasColumnName("id").UseIdentityColumn();
                entity.Property(e => e.Organizationid).HasColumnName("organizationid");
                entity.Property(e => e.SubscriptionId).HasColumnName("subscription_id");
                entity.Property(e => e.InvoiceNumber).HasMaxLength(100).HasColumnName("invoice_number");
                entity.Property(e => e.Amount).HasColumnType("decimal(10,2)").HasColumnName("amount");
                entity.Property(e => e.Currency).HasMaxLength(10).HasColumnName("currency");
                entity.Property(e => e.Status).HasMaxLength(50).HasColumnName("status");
                entity.Property(e => e.Description).HasColumnName("description");
                entity.Property(e => e.BillingDate).HasPrecision(3).HasColumnName("billing_date");
                entity.Property(e => e.PaidOn).HasPrecision(3).HasColumnName("paid_on");
                entity.Property(e => e.PaymentMethod).HasMaxLength(50).HasColumnName("payment_method");
                entity.Property(e => e.ExternalPaymentId).HasMaxLength(255).HasColumnName("external_payment_id");
            });

            // Multi-tenancy global query filters
            modelBuilder.Entity<Usermaster>().HasQueryFilter(e => _tenantService == null || _tenantService.GetTenantId() == 0 || e.Organizationid == _tenantService.GetTenantId());
            modelBuilder.Entity<Userrole>().HasQueryFilter(e => _tenantService == null || _tenantService.GetTenantId() == 0 || e.Organizationid == _tenantService.GetTenantId());
            modelBuilder.Entity<Usergroup>().HasQueryFilter(e => _tenantService == null || _tenantService.GetTenantId() == 0 || e.Organizationid == _tenantService.GetTenantId());
            modelBuilder.Entity<Conversation>().HasQueryFilter(e => _tenantService == null || _tenantService.GetTenantId() == 0 || e.Organizationid == _tenantService.GetTenantId());
            modelBuilder.Entity<Customer>().HasQueryFilter(e => _tenantService == null || _tenantService.GetTenantId() == 0 || e.Organizationid == _tenantService.GetTenantId());
            modelBuilder.Entity<FbPage>().HasQueryFilter(e => _tenantService == null || _tenantService.GetTenantId() == 0 || e.Organizationid == _tenantService.GetTenantId());
            modelBuilder.Entity<WhatsappNumber>().HasQueryFilter(e => _tenantService == null || _tenantService.GetTenantId() == 0 || e.Organizationid == _tenantService.GetTenantId());
            modelBuilder.Entity<Channel>().HasQueryFilter(e => _tenantService == null || _tenantService.GetTenantId() == 0 || e.Organizationid == _tenantService.GetTenantId());
            modelBuilder.Entity<Fcmconfiguration>().HasQueryFilter(e => _tenantService == null || _tenantService.GetTenantId() == 0 || e.Organizationid == _tenantService.GetTenantId());
            modelBuilder.Entity<Business>().HasQueryFilter(e => _tenantService == null || _tenantService.GetTenantId() == 0 || e.Organizationid == _tenantService.GetTenantId());
            modelBuilder.Entity<Topic>().HasQueryFilter(e => _tenantService == null || _tenantService.GetTenantId() == 0 || e.Organizationid == _tenantService.GetTenantId());
            modelBuilder.Entity<SmtpConfiguration>().HasQueryFilter(e => _tenantService == null || _tenantService.GetTenantId() == 0 || e.Organizationid == _tenantService.GetTenantId());
            modelBuilder.Entity<Invitation>().HasQueryFilter(e => _tenantService == null || _tenantService.GetTenantId() == 0 || e.Organizationid == _tenantService.GetTenantId());
            modelBuilder.Entity<OnboardingStatus>().HasQueryFilter(e => _tenantService == null || _tenantService.GetTenantId() == 0 || e.Organizationid == _tenantService.GetTenantId());
            modelBuilder.Entity<CannedResponse>().HasQueryFilter(e => _tenantService == null || _tenantService.GetTenantId() == 0 || e.Organizationid == _tenantService.GetTenantId());
            modelBuilder.Entity<CannedResponseCategory>().HasQueryFilter(e => _tenantService == null || _tenantService.GetTenantId() == 0 || e.Organizationid == _tenantService.GetTenantId());
            modelBuilder.Entity<ConversationTag>().HasQueryFilter(e => _tenantService == null || _tenantService.GetTenantId() == 0 || e.Organizationid == _tenantService.GetTenantId());
            modelBuilder.Entity<CsatSurvey>().HasQueryFilter(e => _tenantService == null || _tenantService.GetTenantId() == 0 || e.Organizationid == _tenantService.GetTenantId());
            modelBuilder.Entity<AutoAssignmentConfig>().HasQueryFilter(e => _tenantService == null || _tenantService.GetTenantId() == 0 || e.Organizationid == _tenantService.GetTenantId());
            modelBuilder.Entity<KnowledgeBaseCategory>().HasQueryFilter(e => _tenantService == null || _tenantService.GetTenantId() == 0 || e.Organizationid == _tenantService.GetTenantId());
            modelBuilder.Entity<KnowledgeBaseArticle>().HasQueryFilter(e => _tenantService == null || _tenantService.GetTenantId() == 0 || e.Organizationid == _tenantService.GetTenantId());
            modelBuilder.Entity<SlaPolicy>().HasQueryFilter(e => _tenantService == null || _tenantService.GetTenantId() == 0 || e.Organizationid == _tenantService.GetTenantId());
            modelBuilder.Entity<SlaBreachLog>().HasQueryFilter(e => _tenantService == null || _tenantService.GetTenantId() == 0 || e.Organizationid == _tenantService.GetTenantId());
            modelBuilder.Entity<AuditLog>().HasQueryFilter(e => _tenantService == null || _tenantService.GetTenantId() == 0 || e.Organizationid == _tenantService.GetTenantId());
            modelBuilder.Entity<OrganizationSubscription>().HasQueryFilter(e => _tenantService == null || _tenantService.GetTenantId() == 0 || e.Organizationid == _tenantService.GetTenantId());
            modelBuilder.Entity<BillingHistory>().HasQueryFilter(e => _tenantService == null || _tenantService.GetTenantId() == 0 || e.Organizationid == _tenantService.GetTenantId());

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);

        public override int SaveChanges()
        {
            SetTenantIdOnNewEntities();
            return base.SaveChanges();
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            SetTenantIdOnNewEntities();
            return await base.SaveChangesAsync(cancellationToken);
        }

        private void SetTenantIdOnNewEntities()
        {
            if (_tenantService == null) return;
            var tenantId = _tenantService.GetTenantId();
            if (tenantId == 0) return;

            foreach (var entry in ChangeTracker.Entries().Where(e => e.State == EntityState.Added))
            {
                var orgProp = entry.Properties.FirstOrDefault(p => p.Metadata.Name == "Organizationid");
                if (orgProp != null && (int)orgProp.CurrentValue == 0)
                {
                    orgProp.CurrentValue = tenantId;
                }
            }
        }
    }
}
