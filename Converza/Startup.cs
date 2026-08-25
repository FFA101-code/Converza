
using DataAccessLayer.CommonRepository;
using DataAccessLayer.ImplementRepository;
using DataAccessLayer.Respositires;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System;
using System.Linq;
using System.Text;
using ViewModels.Common;
using ViewModels.Customers;
using ViewModels.UserManagment;
using DataAccessLayer.Repositories;
using Microsoft.AspNetCore.Diagnostics;
using Newtonsoft.Json;
using System.Net;
using Microsoft.AspNetCore.Http;
using DataAccessLayer.CommonFunctions;
using ChatModule.Hubs;
using System.Threading.Tasks;
using ViewModels.Ticket;
using Converza.Services;
using ViewModels.ChatHubViewModels;
using ChatModule.Services;
using ViewModels.FCM;
using DataAccessLayer.Services;

namespace Converza
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }
        
        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddControllers();
            
            services.AddCors(options =>
            {
                options.AddPolicy("AllowAllHeaders",
                      builder =>
                      {
                          builder.AllowAnyOrigin()
                                 .AllowAnyHeader()
                                 .AllowAnyMethod();
                      });


            });
            // Multi-tenancy services
            services.AddHttpContextAccessor();
            services.AddScoped<ITenantService, TenantService>();

            //getting DB connection from appsetting.json file
            var connectionString = Configuration.GetConnectionString("DefaultConnection");
            //for SQL Server
            services.AddDbContext<converzaContext>(options => options.UseSqlServer(connectionString));

            //For PostgreSQL
            //services.AddDbContext<converzaContext>(options => options.UseNpgsql(connectionString));

            services.AddAutoMapper(typeof(Startup));
            // configure strongly typed settings objects
            var appSettingsSection = Configuration.GetSection("AppSettings");
            services.Configure<AppSettings>(appSettingsSection);
            // JWT Authentication
            var appSettings = appSettingsSection.Get<AppSettings>();
            var key = Encoding.ASCII.GetBytes(appSettings.Secret);
            services.AddAuthentication(x =>
            {
                x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(x =>
            {
                x.RequireHttpsMetadata = false;
                x.SaveToken = true;
                x.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    ValidateLifetime = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidIssuer = appSettings.Issuer,
                    ValidAudience = appSettings.Issuer,
                    ClockSkew = TimeSpan.Zero
                };
                x.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        var accessToken = context.Request.Query["access_token"];
                        var path = context.HttpContext.Request.Path;
                        if (!string.IsNullOrEmpty(accessToken) &&
                            (path.StartsWithSegments("/chatHub")))
                        {
                            context.Token = accessToken;
                        }
                        return Task.CompletedTask;
                    }
                };
            });

            //Adding SignalR
            services.AddSignalR();


            //Repositories
            services.AddScoped(typeof(IUserMasterRepository), typeof(UserMasterRepository));
            services.AddScoped(typeof(IGenericRepository<UserRoleVM>), typeof(RoleRepository));
            services.AddScoped(typeof(IGenericRepository<UserRoleMappingVM>), typeof(UserRoleMapperRepository));
            services.AddScoped(typeof(IGenericRepository<UserGroupVM>), typeof(GroupRepository));
            services.AddScoped(typeof(IGenericRepository<GroupUserMappingVM>), typeof(UserGroupMapperRepository));
            services.AddScoped(typeof(IGenericRepository<PermissoinsVM>), typeof(RoleActionMappingRepository));
            services.AddScoped(typeof(IGenericRepository<AgentWiseRoleActionPermissonsVM>), typeof(UserRoleActionPermissionRepository));
            services.AddScoped(typeof(IGenericRepository<CustomerVM>), typeof(CustomerRepository));
            services.AddScoped(typeof(IGenericRepository<ConversationVM>), typeof(ConversationDetailRepository));
            services.AddScoped(typeof(IGenericRepository<MessageViewModel>), typeof(ChatRepository));
            services.AddScoped(typeof(IGenericRepository<UsersGroupVM>), typeof(UserWiseGroupRepository));
            services.AddScoped(typeof (IGroupAgentsRepository), typeof(GroupAgentsRepository));
            services.AddScoped(typeof(ICustomRepository), typeof(CustomRepository));
            services.AddScoped(typeof(IGenericRepository<ChannelGroupVM>), typeof(ChannelGroupRepository));
            services.AddScoped(typeof(IMessageSender), typeof(MessageSender));
            services.AddScoped(typeof(IFacebookService), typeof(FacebookService));
            services.AddScoped(typeof(IWhatsAppService), typeof(WhatsAppService));
            services.AddScoped(typeof(IFacebookPageRepository), typeof(FacebookPageRepository));
            services.AddScoped(typeof(IGenericRepository<ChannelVM>), typeof(ChannelRepository));
            services.AddScoped(typeof(IConversationsCountRepository), typeof(ConversationsCountRepository));
            services.AddScoped(typeof(IBusinessHoursRepository), typeof(BusinessHoursRepository));
            services.AddScoped(typeof(ITopicsRepository), typeof(TopicsRepository));
            services.AddScoped(typeof(IOrganizationRepository), typeof(OrganizationRepository));
            services.AddScoped(typeof(IGenericRepository<FcmConfigurationVM>), typeof(FcmConfigurationRepository));
            services.AddScoped(typeof(IWhatsAppRepository), typeof(WhatsAppRepository));
            services.AddScoped<ChatModule.Helpers.WidgetAuth>();
            services.AddScoped<IEmailService, EmailService>();
            services.AddScoped<IInvitationRepository, InvitationRepository>();
            services.AddScoped<ICannedResponseRepository, CannedResponseRepository>();
            services.AddScoped<ChatModule.Services.AutoAssignmentService>();

            // Register the Swagger generator
            services.AddSwaggerGen();
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                 
            }
            app.UseExceptionHandler(a => a.Run(async context =>
            {
                //var userEmail = context.User.Claims.First(i => i.Type == "Email").Value;
                var exceptionHandlerPathFeature = context.Features.Get<IExceptionHandlerPathFeature>();              
                var exception = exceptionHandlerPathFeature.Error;
                var innerException = (exception.InnerException != null) ? exception.InnerException.Message.ToString() : "";
                CommonFunctions.WriteErrorLog("API", exception);
                context.Response.ContentType = "application/json";
                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            }));

            app.UseSwagger();
            // Enable middleware to serve swagger-ui (HTML,1 JS, CSS, etc.),
            // specifying the Swagger JSON endpoint.
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "Converza");
            });

            
            app.UseHttpsRedirection();
            app.UseRouting();

            //global cors policy
            string[] urls = Configuration.GetSection("AllowedEndPoints:Urls").Get<string[]>().ToArray();
            app.UseCors(x => x
             .AllowAnyHeader()
             .AllowAnyMethod()
             .AllowCredentials()
             .WithOrigins(urls)
            );
           
            app.UseAuthentication();
            app.UseAuthorization();
            
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
                endpoints.MapHub<ChatHub>("/chatHub");               
                 
            });
        }
    }
}
