using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.Extensions.Configuration;
using System.IO;
using System.Threading.Tasks;
using ViewModels.Customers;

namespace HubService
{
    public class HubService
    {
        private HubConnection connection;
        private string ChatHubUrl = string.Empty;

        public HubService()
        {
            var configuration = GetConfiguration();
            var section = configuration.GetSection("AppSettings");
            ChatHubUrl = section["ChatHubUrl"];

            // TODO: We have hardcoded token as incase of WhatsApp we are not getting channel related information
            this.connection = new HubConnectionBuilder().WithUrl(ChatHubUrl,options =>
            {
                options.AccessTokenProvider = () => Task.FromResult("eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJDaGFubmVsaWQiOiJmYjc4NGNkZS05NjU5LTRiOTYtYTJkMS02MWI1MTQ1NmEwZjMiLCJqdGkiOiIwMGMxZjY5Mi0yNTczLTRkNmEtYjUyYS0wMDY2NDRkYjAxOTkiLCJuYmYiOjE2OTA4ODU3MTYsImV4cCI6MTY5MDkwMzcxNiwiaWF0IjoxNjkwODg1NzE2LCJpc3MiOiJlbWxhYWtmaW5hbmNpYWxzLmNvbSIsImF1ZCI6ImVtbGFha2ZpbmFuY2lhbHMuY29tIn0.prVSm4A2wkTMLFO4AznG5kbjBU-M9tahn5CPE68lTLA");
            })
            .Build();
            connection.StartAsync();
        }

        public HubService(string token)
        {
            var configuration = GetConfiguration();
            var section = configuration.GetSection("AppSettings");
            ChatHubUrl = section["ChatHubUrl"];

            this.connection = new HubConnectionBuilder().WithUrl(ChatHubUrl, options =>
            {
                options.AccessTokenProvider = () => Task.FromResult(token);
                //("eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJDaGFubmVsaWQiOiJmYjc4NGNkZS05NjU5LTRiOTYtYTJkMS02MWI1MTQ1NmEwZjMiLCJqdGkiOiIwMGMxZjY5Mi0yNTczLTRkNmEtYjUyYS0wMDY2NDRkYjAxOTkiLCJuYmYiOjE2OTA4ODU3MTYsImV4cCI6MTY5MDkwMzcxNiwiaWF0IjoxNjkwODg1NzE2LCJpc3MiOiJlbWxhYWtmaW5hbmNpYWxzLmNvbSIsImF1ZCI6ImVtbGFha2ZpbmFuY2lhbHMuY29tIn0.prVSm4A2wkTMLFO4AznG5kbjBU-M9tahn5CPE68lTLA");
            })
            .Build();
            connection.StartAsync();
        }

        public Microsoft.Extensions.Configuration.IConfiguration GetConfiguration()
        {
            var builder = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddNewtonsoftJsonFile("appsettings.json", optional: true, reloadOnChange: true);
            return builder.Build();
        }

        public async Task SendMesageToAgent(CustomerChatVM model, PrivateChat privateChatModel)
        {
            if (!string.IsNullOrEmpty(privateChatModel.Message))
            {
                await connection.InvokeAsync("NewChat", model, true);
                await connection.InvokeAsync("SendPrivateMessage", privateChatModel);
            }
            else 
            {
                await connection.InvokeAsync("NewChat", model, true);
            }
        }

    }
}
