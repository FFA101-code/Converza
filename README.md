# Converza

A multi-tenant, real-time customer support platform. Businesses handle customer conversations
from a live chat widget, Facebook Messenger and WhatsApp in one dashboard.

Backend in ASP.NET Core with SignalR and EF Core; frontend in Angular.

## Features

- **Live chat widget** that a business embeds on its website; customers talk to agents in real time.
- **Facebook Messenger and WhatsApp Business** messages arrive in the same dashboard through webhooks.
- **Multi-tenancy:** every organization's data is isolated (shared database, EF Core global query filters keyed on the organization in the JWT).
- **Self-service onboarding:** register an organization, connect channels, invite agents, configure the widget.
- **Agents, roles and permissions:** role-based access control, agent groups, invitations by email.
- **Auto-assignment:** new conversations go to the least-busy available agent.
- **Canned responses, conversation tags, topics/departments, business hours.**
- **CSAT surveys** after a conversation is resolved.
- **File sharing** through AWS S3 and **push notifications** through Firebase Cloud Messaging.

The solution also contains API controllers for analytics, SLA rules, a knowledge base, chat
transfer, audit logs and billing.

## Tech stack

| Layer | Technology |
| --- | --- |
| API | ASP.NET Core 3.1, JWT authentication, AutoMapper, Swagger |
| Real time | SignalR hub with one handler per event (new chat, message, assignment, typing, read receipt, status) |
| Data | Entity Framework Core 5, SQL Server |
| Frontend | Angular 21, Angular Material, TypeScript, SignalR JS client |
| Integrations | Facebook Graph API, WhatsApp Business API, AWS S3, Firebase Cloud Messaging, SMTP |

## Architecture

```
Customer (widget)   Customer (WhatsApp)   Customer (Facebook)
       | SignalR            | webhook             | webhook
       v                    v                     v
+---------------------------------------------------------+
|                 Converza backend (ASP.NET Core)         |
|   REST APIs      SignalR hub      Webhook endpoints     |
|          Services, repositories, SignalR handlers       |
|     Data access layer (EF Core, tenant query filters)   |
+---------------------------------------------------------+
                            |
                        SQL Server
```

SignalR connections are grouped per organization, so one tenant's agents never receive another
tenant's events.

## Project structure

| Path | Contents |
| --- | --- |
| `Converza/` | The Web API project: controllers, startup, configuration |
| `ChatModule/` | SignalR hub and handlers, WhatsApp and Facebook services, auto-assignment |
| `DataAccessLayer/` | EF Core models, DbContext, migrations, repositories |
| `ViewModels/` | Request and response models |
| `HubService/` | Hub service project |
| `Converza.Tests/` | xUnit tests: tenant isolation, tenant resolution, auto-assignment |
| `converza-frontend/` | The Angular dashboard |
| `PROJECT_DOCUMENTATION.md` | Full documentation: database schema, API reference, SignalR events, phases |

## Run locally

Prerequisites: .NET Core 3.1 SDK, Node.js 18+, SQL Server (LocalDB works).

**Backend**

    dotnet restore Converza.sln
    dotnet ef database update --project DataAccessLayer --startup-project Converza
    dotnet run --project Converza --urls "http://localhost:5000"

- API: http://localhost:5000
- Swagger: http://localhost:5000/swagger
- SignalR hub: `ws://localhost:5000/chatHub`

**Frontend**

    cd converza-frontend
    npm install
    ng serve

The app runs on http://localhost:4200.

**First use:** register an organization with `POST /api/Registration/Register` in Swagger, then
sign in to the dashboard with the admin email and password you registered.

## Configuration

Settings are in `Converza/appsettings.json`. The values in this repo are local development
placeholders. Before deploying, set your own JWT secret and database connection string, and add
credentials for the services you use (SMTP, AWS S3, Facebook, WhatsApp, Firebase). Keep real
credentials out of source control.

## Tests

```bash
dotnet test Converza.Tests
```

24 xUnit tests run against the EF Core in-memory provider, no database needed:

- **Tenant isolation:** the EF Core global query filters keep every organization's conversations, customers and agents invisible to other organizations, including lookups by id.
- **Tenant resolution:** the organization is read from the `OrganizationId` JWT claim; missing or malformed claims fall back to "no tenant".
- **Auto-assignment:** least-busy online agent wins, resolved chats don't count, offline agents and agents at their chat limit are skipped, group routing, and a chat is never assigned to an agent of another organization.

The last test found a real bug: the chat widget and webhooks run without a logged-in user, so the
tenant filter was off and auto-assignment could pick an idle agent from a different company. The
service now filters by organization explicitly.

## Roadmap

- Agent performance and conversation reports, with export
- Chatbot / AI auto-responses
- Payment integration and subscription plans
- Mobile app for agents
