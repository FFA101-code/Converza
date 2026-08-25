# Converza — Complete Project Documentation

## Table of Contents

1. [Project Overview](#1-project-overview)
2. [Technology Stack](#2-technology-stack)
3. [Architecture](#3-architecture)
4. [Project Structure](#4-project-structure)
5. [Phase 1 — Multi-Tenancy](#5-phase-1--multi-tenancy)
6. [Phase 2 — Self-Service Onboarding](#6-phase-2--self-service-onboarding)
7. [Phase 3 — Core Features Enhancement](#7-phase-3--core-features-enhancement)
8. [Database Schema](#8-database-schema)
9. [API Reference](#9-api-reference)
10. [Real-Time Communication (SignalR)](#10-real-time-communication-signalr)
11. [Frontend Application](#11-frontend-application)
12. [Authentication & Authorization](#12-authentication--authorization)
13. [Third-Party Integrations](#13-third-party-integrations)
14. [How to Run](#14-how-to-run)
15. [Future Roadmap](#15-future-roadmap)

---

## 1. Project Overview

**Converza** is a multi-tenant, real-time customer support platform built as a SaaS product. It allows businesses to manage customer conversations across multiple channels (live chat widget, Facebook Messenger, WhatsApp) from a single unified dashboard.

### What Converza Does

- **Live Chat Widget** — Businesses embed a chat widget on their website. Customers can start conversations in real time with support agents.
- **Facebook Messenger Integration** — Connects Facebook business pages so customer messages on Messenger appear in the Converza dashboard.
- **WhatsApp Business Integration** — Connects WhatsApp Business API so agents can reply to WhatsApp messages from the dashboard.
- **Multi-Agent Support** — Multiple agents can be organized into groups, assigned roles, and handle conversations simultaneously.
- **Auto-Assignment** — New conversations are automatically routed to the least-busy available agent.
- **Canned Responses** — Pre-written message templates with shortcuts (e.g., type `/hi` to insert a greeting) for faster agent responses.
- **Conversation Tags** — Categorize conversations with color-coded tags (Bug, Feature Request, Billing, etc.) for reporting and workflow.
- **CSAT Surveys** — Automatically prompt customers to rate their experience (1-5 stars) after a conversation is resolved.
- **Business Hours** — Configure operating hours per day so the widget shows offline messages outside business hours.
- **Topics/Departments** — Route customer inquiries to the right department (Sales, Support, Billing).
- **Push Notifications** — Firebase Cloud Messaging (FCM) for mobile push notifications.
- **File Sharing** — Agents and customers can share files (images, documents) stored on AWS S3.
- **Multi-Tenancy** — Each organization is completely isolated. Org A cannot see Org B's data.

### Business Model

Converza is designed as a **SaaS product** where:
1. A business **registers** and creates an organization
2. They go through an **onboarding wizard** (connect channels, invite agents, configure widget)
3. They **embed the chat widget** on their website
4. Their support team uses the **dashboard** to handle all customer conversations

---

## 2. Technology Stack

### Backend
| Technology | Purpose |
|-----------|---------|
| **ASP.NET Core 3.1** | Web API framework |
| **Entity Framework Core 5.0** | ORM for database access |
| **SQL Server (LocalDB)** | Primary database |
| **SignalR** | Real-time bidirectional communication |
| **JWT (JSON Web Tokens)** | Authentication & authorization |
| **AutoMapper** | Object-to-object mapping |
| **Swagger / Swashbuckle** | API documentation |

### Frontend
| Technology | Purpose |
|-----------|---------|
| **Angular 21.2** | Frontend SPA framework |
| **Angular Material 21.2** | UI component library |
| **TypeScript** | Type-safe JavaScript |
| **SignalR JS Client** | Real-time connection to backend |

### Third-Party Services
| Service | Purpose |
|---------|---------|
| **AWS S3** | File storage (images, documents) |
| **Facebook Graph API** | Messenger integration |
| **WhatsApp Business API** | WhatsApp messaging |
| **Firebase Cloud Messaging** | Mobile push notifications |
| **SMTP (Gmail, etc.)** | Email delivery for invitations |

---

## 3. Architecture

### High-Level Architecture

```
┌──────────────┐    ┌──────────────┐    ┌──────────────┐
│   Customer   │    │   Customer   │    │   Customer   │
│  (Browser)   │    │  (WhatsApp)  │    │  (Facebook)  │
└──────┬───────┘    └──────┬───────┘    └──────┬───────┘
       │                   │                   │
       │ WebSocket         │ Webhook           │ Webhook
       │ (SignalR)         │                   │
       ▼                   ▼                   ▼
┌─────────────────────────────────────────────────────┐
│                   Converza Backend                     │
│                  (ASP.NET Core)                      │
│                                                      │
│  ┌─────────┐  ┌──────────┐  ┌────────────────────┐  │
│  │ REST    │  │ SignalR   │  │ Webhook Endpoints  │  │
│  │ APIs    │  │ Hub       │  │ (FB, WhatsApp)     │  │
│  └────┬────┘  └────┬─────┘  └────────┬───────────┘  │
│       │            │                  │              │
│       ▼            ▼                  ▼              │
│  ┌──────────────────────────────────────────────┐   │
│  │         Business Logic Layer                  │   │
│  │  (Services, Repositories, Handlers)           │   │
│  └──────────────────┬───────────────────────────┘   │
│                     │                                │
│  ┌──────────────────▼───────────────────────────┐   │
│  │         Data Access Layer (EF Core)           │   │
│  │     Global Query Filters (Multi-Tenancy)      │   │
│  └──────────────────┬───────────────────────────┘   │
└─────────────────────┼───────────────────────────────┘
                      │
                      ▼
               ┌──────────────┐
               │  SQL Server   │
               │  (Database)   │
               └──────────────┘
```

### Multi-Tenancy Model

Converza uses **shared database, shared schema** multi-tenancy:

- Every tenant-scoped table has an `organizationid` column
- **EF Core Global Query Filters** automatically append `WHERE organizationid = @tenantId` to every query
- The `ITenantService` reads the `OrganizationId` from the authenticated user's JWT token
- On `SaveChanges()`, any new entity with `Organizationid == 0` gets the tenant ID auto-set
- Cross-tenant queries use `IgnoreQueryFilters()` (e.g., webhook processing, invitation acceptance)

### Repository Pattern

```
Controller → Repository Interface → Repository Implementation → DbContext → Database
```

- Controllers handle HTTP requests and call repositories
- Repository interfaces define the data contract
- Repository implementations contain the EF Core queries
- All registered via Dependency Injection in `Startup.cs`

### Real-Time Architecture (SignalR)

```
Agent Browser ◄──► SignalR Hub ◄──► Customer Widget
                       │
                 ┌─────┴─────┐
                 │  Handlers  │
                 ├────────────┤
                 │ NewChat    │
                 │ SendMsg    │
                 │ AssignChat │
                 │ Typing     │
                 │ ReadReceipt│
                 │ StatusUpdate│
                 └────────────┘
```

SignalR connections are **tenant-isolated** using `ConcurrentDictionary<int, List<>>` keyed by `organizationId`, so Org A's agents never receive Org B's events.

---

## 4. Project Structure

```
converza-backend/
├── Converza.sln                          # Visual Studio solution
│
├── Converza/                             # Main API project
│   ├── Controllers/                    # 23 API controllers
│   │   ├── AccountController.cs        # Login/Logout
│   │   ├── AutoAssignmentController.cs # Auto-assignment config
│   │   ├── BusinessHoursController.cs  # Business hours CRUD
│   │   ├── CannedResponseController.cs # Canned responses CRUD
│   │   ├── ChannelController.cs        # Channel management
│   │   ├── ChatController.cs           # Conversations & messages
│   │   ├── ChatHubController.cs        # SignalR token
│   │   ├── ClientProfileController.cs  # Customer profiles
│   │   ├── ConversationTagController.cs# Tags CRUD + assign
│   │   ├── CsatController.cs          # CSAT surveys
│   │   ├── FacebookController.cs       # Facebook pages + webhook
│   │   ├── FcmConfigurationController.cs # Push notification config
│   │   ├── InvitationController.cs     # Agent invitations
│   │   ├── OnboardingController.cs     # Onboarding tracker
│   │   ├── OrganizationController.cs   # Org settings
│   │   ├── PermissionController.cs     # Role-action permissions
│   │   ├── RegistrationController.cs   # Org registration
│   │   ├── RoleController.cs           # Roles CRUD
│   │   ├── SmtpController.cs           # SMTP config
│   │   ├── TopicController.cs          # Topics/departments
│   │   ├── UserManagementController.cs # Users, groups
│   │   ├── WhatsAppController.cs       # WhatsApp webhook
│   │   └── WidgetController.cs         # Widget embed code
│   ├── Common/                         # Shared utilities
│   │   ├── ApiMessages.cs              # Standard messages
│   │   └── TokenValidator.cs           # JWT validation helper
│   ├── Services/                       # Application services
│   │   ├── JWTService.cs               # Token generation
│   │   ├── Aws3Services.cs             # S3 file operations
│   │   ├── IMessageSender.cs           # Message sending interface
│   │   └── MessageSender.cs            # Message implementation
│   ├── Startup.cs                      # DI container, middleware
│   ├── Program.cs                      # App entry point
│   └── appsettings.json                # Configuration
│
├── ChatModule/                         # Real-time chat engine
│   ├── Hubs/
│   │   └── ChatHub.cs                  # Main SignalR hub
│   ├── SignalRHandlers/                # 14 event handlers
│   │   ├── AgentJoinedHandler.cs       # Agent connects
│   │   ├── AssignChatHandler.cs        # Assign chat to agent
│   │   ├── AssignedChatListenerHandler.cs # Listen for assignments
│   │   ├── CommonHandler.cs            # Shared logic
│   │   ├── CustomerJoinedFromMobileHandler.cs
│   │   ├── CustomerJoinedFromWidgetHandler.cs
│   │   ├── IndicateTypingHandler.cs    # Typing indicator
│   │   ├── NewChatHandler.cs           # New conversation + auto-assign
│   │   ├── NotificationListenerHandler.cs
│   │   ├── ReadReceiptHandler.cs       # Message read status
│   │   ├── SendPrivateMessageHandler.cs # Send messages
│   │   ├── SyncMessagesHandler.cs      # Sync offline messages
│   │   ├── UpdateConversationDetailsHandler.cs
│   │   └── UpdateConversationStatusHandler.cs # Resolve + CSAT prompt
│   ├── Services/
│   │   ├── AutoAssignmentService.cs    # Round-robin auto-assignment
│   │   ├── IWhatsAppService.cs
│   │   ├── WhatsAppService.cs
│   │   ├── IFacebookService.cs
│   │   └── FacebookService.cs
│   ├── Helpers/
│   │   ├── AmazonS3Helper.cs           # S3 upload/download
│   │   ├── WidgetAuth.cs               # Widget JWT generation
│   │   ├── FcmNotifications.cs         # Push notifications
│   │   └── DbOperations.cs             # DB helper
│   └── Constants/                      # Event names, URLs, messages
│
├── DataAccessLayer/                    # Data access
│   ├── Models/                         # 31 EF Core entities
│   │   ├── converzaContext.cs            # DbContext (query filters, tenant)
│   │   ├── Organization.cs
│   │   ├── Usermaster.cs
│   │   ├── Conversation.cs
│   │   ├── Conversationdetail.cs
│   │   ├── Customer.cs
│   │   ├── Channel.cs
│   │   ├── CannedResponse.cs
│   │   ├── CannedResponseCategory.cs
│   │   ├── ConversationTag.cs
│   │   ├── ConversationTagMapping.cs
│   │   ├── CsatSurvey.cs
│   │   ├── AutoAssignmentConfig.cs
│   │   ├── SmtpConfiguration.cs
│   │   ├── Invitation.cs
│   │   ├── OnboardingStatus.cs
│   │   └── ... (15 more entity models)
│   ├── Repositories/                   # 12 interfaces
│   ├── ImplementRepository/            # 27 implementations
│   ├── Services/
│   │   ├── ITenantService.cs           # Multi-tenancy interface
│   │   ├── TenantService.cs            # Reads org from JWT
│   │   ├── IEmailService.cs            # Email interface
│   │   └── EmailService.cs             # SMTP implementation
│   └── CommonRepository/               # Generic CRUD
│
├── ViewModels/                         # DTOs / View Models
│   ├── Common/                         # Shared VMs
│   │   ├── ApiResponse.cs              # Standard response wrapper
│   │   ├── AppSettings.cs              # Config object
│   │   ├── CannedResponseVM.cs
│   │   ├── ConversationTagVM.cs
│   │   ├── CsatSurveyVM.cs
│   │   ├── AutoAssignmentConfigVM.cs
│   │   ├── InvitationVM.cs
│   │   ├── OnboardingStatusVM.cs
│   │   ├── SmtpConfigurationVM.cs
│   │   ├── WidgetEmbedCodeVM.cs
│   │   ├── OrganizationVM.cs
│   │   └── ... (more VMs)
│   ├── ChatModule/                     # Chat-specific VMs
│   ├── Customers/                      # Customer VMs
│   ├── UserManagment/                  # User management VMs
│   ├── Ticket/                         # Ticket VMs
│   └── FCM/                            # Push notification VMs
│
├── HubService/                         # SignalR hub service
│
└── converza-frontend/                    # Angular 21 SPA
    └── src/
        └── app/
            ├── app.routes.ts           # Route definitions
            ├── app.config.ts           # App configuration
            ├── core/                   # Singletons
            │   ├── guards/             # Route guards
            │   ├── interceptors/       # HTTP interceptors
            │   ├── services/           # API services
            │   └── models/             # TypeScript interfaces
            ├── pages/                  # Feature pages
            │   ├── auth/               # Login page
            │   ├── dashboard/          # Dashboard
            │   ├── chat/               # Chat interface
            │   ├── customers/          # Customer management
            │   ├── users/              # User management
            │   ├── groups/             # Group management
            │   ├── roles/              # Role management
            │   ├── channels/           # Channel management
            │   ├── facebook/           # Facebook pages
            │   ├── topics/             # Topic management
            │   ├── business-hours/     # Business hours
            │   └── organization/       # Org settings
            └── shared/                 # Reusable components
                └── components/
                    ├── header/
                    ├── sidebar/
                    └── confirm-dialog/
```

---

## 5. Phase 1 — Multi-Tenancy

**Goal**: Isolate every organization's data so Converza can serve multiple businesses from one deployment.

### What Was Done

| Change | Description |
|--------|-------------|
| **`Organizationid` column** | Added to every tenant-scoped table (Usermasters, Conversations, Customers, Channels, FbPages, WhatsappNumbers, etc.) |
| **`ITenantService`** | Scoped service that reads `OrganizationId` from the JWT `Claims` via `IHttpContextAccessor` |
| **Global Query Filters** | EF Core `.HasQueryFilter()` on every tenant-scoped entity — automatically appends `WHERE organizationid = @tenantId` |
| **SaveChanges Override** | Intercepts `EntityState.Added` entries and auto-sets `Organizationid` when it's `0` |
| **JWT Claims** | Token now includes `OrganizationId`, `UserId`, `Name`, `Email`, `IsSuperAdmin`, `AccessLevel` |
| **SignalR Isolation** | `ConcurrentDictionary<int, List<>>` keyed by orgId — agents from Org A never see Org B's events |
| **Webhook Tenant Resolution** | Facebook/WhatsApp webhooks resolve tenant from page/phone mapping using `IgnoreQueryFilters()` |
| **Registration Endpoint** | `POST /api/Registration/Register` creates Organization + admin user + default role in one transaction |

### How It Works

```
1. User logs in → JWT token contains OrganizationId=1001
2. Every request → ITenantService reads 1001 from JWT
3. Every EF query → Global filter adds WHERE organizationid = 1001
4. New records → SaveChanges sets organizationid = 1001 automatically
5. SignalR events → Only broadcast to connections in orgId=1001 dictionary
```

### Files Created/Modified
- `DataAccessLayer/Services/ITenantService.cs` — Interface
- `DataAccessLayer/Services/TenantService.cs` — Implementation
- `DataAccessLayer/Models/converzaContext.cs` — Query filters, SaveChanges override
- All entity models — Added `Organizationid` property
- `ChatModule/Hubs/ChatHub.cs` — Tenant-isolated connection dictionaries
- `Converza/Startup.cs` — Registered `ITenantService`

---

## 6. Phase 2 — Self-Service Onboarding

**Goal**: Allow new businesses to sign up, configure their widget, invite agents, and go live without manual intervention.

### Features Built

#### 6.1 Widget Customization
Organizations can customize their chat widget appearance:
- Welcome message
- Widget color (hex)
- Widget position (bottom-right, bottom-left)
- Button text
- Show/hide agent photo

**Fields added to `Organization` model:**
```csharp
WidgetWelcomeMessage, WidgetColor, WidgetPosition, WidgetButtonText, WidgetShowAgentPhoto
```

#### 6.2 Widget Embed Code Generator
**Endpoint**: `GET /api/Widget/GetEmbedCode?channelId=xxx`

Returns a JavaScript snippet that the business pastes into their website's HTML:
```html
<script>
  window.ConverzaConfig = { channelId: 'abc-123', token: 'jwt...', serverUrl: 'http://...' };
</script>
<script src="http://localhost:5000/widget.js"></script>
```

#### 6.3 Email Service
Infrastructure for sending emails (invitations, notifications):
- Tries org-level SMTP configuration first
- Falls back to app-level SMTP settings from `appsettings.json`
- Uses `System.Net.Mail.SmtpClient`

#### 6.4 Agent Invitation System
Complete lifecycle for inviting team members:

| Endpoint | Description |
|----------|-------------|
| `POST /api/Invitation/Invite` | Admin sends email invitation with secure token |
| `GET /api/Invitation/Validate?token=` | Invitee validates their token (anonymous) |
| `POST /api/Invitation/Accept` | Invitee creates account using token (anonymous) |
| `GET /api/Invitation/GetPending` | List pending invitations |
| `DELETE /api/Invitation/Revoke` | Cancel an invitation |

**Flow:**
1. Admin invites `agent@example.com` with role "Agent" and optional group assignment
2. System generates a unique token, stores invitation, sends email
3. Agent clicks link, validates token, sees org name and inviter
4. Agent fills in name + password, account is created with correct org, role, and group

#### 6.5 Onboarding Status Tracker
Tracks each organization's setup progress:

```json
{
  "hasCustomizedWidget": false,
  "hasConnectedChannel": false,
  "hasInvitedAgent": false,
  "hasCreatedGroup": false,
  "hasSetBusinessHours": false,
  "isOnboardingComplete": false
}
```

Steps are automatically marked as complete when the corresponding action is performed (e.g., `hasInvitedAgent` becomes `true` when first invitation is sent).

#### 6.6 SMTP Configuration
**Endpoints**: `GET/POST /api/Smtp/GetConfig`, `POST /api/Smtp/SaveConfig`, `POST /api/Smtp/TestConfig`

Each organization can configure their own SMTP server for branded emails, or use the platform default.

### Files Created
| File | Purpose |
|------|---------|
| `DataAccessLayer/Models/SmtpConfiguration.cs` | SMTP config entity |
| `DataAccessLayer/Models/Invitation.cs` | Invitation entity |
| `DataAccessLayer/Models/OnboardingStatus.cs` | Onboarding tracker entity |
| `DataAccessLayer/Services/IEmailService.cs` | Email service interface |
| `DataAccessLayer/Services/EmailService.cs` | Email implementation |
| `DataAccessLayer/Repositories/IInvitationRepository.cs` | Invitation repo interface |
| `DataAccessLayer/ImplementRepository/InvitationRepository.cs` | Invitation repo |
| `ViewModels/Common/InvitationVM.cs` | Invitation DTOs |
| `ViewModels/Common/SmtpConfigurationVM.cs` | SMTP DTOs |
| `ViewModels/Common/OnboardingStatusVM.cs` | Onboarding DTO |
| `ViewModels/Common/WidgetEmbedCodeVM.cs` | Widget embed DTO |
| `Converza/Controllers/InvitationController.cs` | Invitation APIs |
| `Converza/Controllers/WidgetController.cs` | Widget APIs |
| `Converza/Controllers/OnboardingController.cs` | Onboarding APIs |
| `Converza/Controllers/SmtpController.cs` | SMTP APIs |

---

## 7. Phase 3 — Core Features Enhancement

**Goal**: Add the four highest-impact features that make Converza competitive as a SaaS support tool.

### 7.1 Canned Responses

Pre-written message templates that agents use for faster replies.

**Features:**
- Create responses with a title, content, and shortcut (e.g., `/hi`)
- Organize into categories (Greetings, Closing, FAQ, etc.)
- Personal responses visible only to creator, or org-wide shared responses
- Search by title, content, or shortcut
- Soft-delete (sets `IsActive = false`)

**Data Model:**
```
CannedResponse
├── Id (long)
├── Organizationid (int)       ← tenant-scoped
├── Title (string)             ← "Welcome Greeting"
├── Content (string)           ← "Hello! How can I help you?"
├── Shortcut (string)          ← "/hi"
├── CategoryId (long?)         ← FK to CannedResponseCategory
├── CreatedBy (long)           ← agent who created it
├── IsActive (bool)
└── IsPersonal (bool)          ← true = only creator sees it

CannedResponseCategory
├── Id (long)
├── Organizationid (int)
└── Name (string)              ← "Greetings", "FAQ", "Closing"
```

**API Endpoints:**
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/CannedResponse/GetAll` | List all (org-wide + personal for current user) |
| GET | `/api/CannedResponse/Search?query=` | Search by title/content/shortcut |
| POST | `/api/CannedResponse/Save` | Create or update response |
| DELETE | `/api/CannedResponse/Delete?id=` | Soft-delete |
| GET | `/api/CannedResponse/GetCategories` | List categories |
| POST | `/api/CannedResponse/SaveCategory` | Create/update category |

### 7.2 Conversation Tags

Color-coded labels for categorizing conversations (for workflow and reporting).

**Features:**
- Create tags with name and hex color
- Assign multiple tags to a conversation
- Remove tags from conversations
- Get all tags assigned to a specific conversation
- Cascade delete: removing a tag removes all its mappings

**Data Model:**
```
ConversationTag
├── Id (long)
├── Organizationid (int)       ← tenant-scoped
├── Name (string)              ← "Bug", "Feature Request"
└── Color (string)             ← "#FF0000"

ConversationTagMapping
├── Id (long)
├── ConversationId (long)      ← FK to Conversation
├── TagId (long)               ← FK to ConversationTag
├── AddedBy (long)             ← agent who tagged it
└── AddedOn (DateTime)
```

**API Endpoints:**
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/ConversationTag/GetAll` | List all tags for org |
| POST | `/api/ConversationTag/Save` | Create or update tag |
| DELETE | `/api/ConversationTag/Delete?id=` | Delete tag + cascade mappings |
| POST | `/api/ConversationTag/Assign` | Assign tag to conversation |
| DELETE | `/api/ConversationTag/Remove?conversationId=&tagId=` | Remove tag from conversation |
| GET | `/api/ConversationTag/GetByConversation?conversationId=` | Get tags for a conversation |

### 7.3 CSAT (Customer Satisfaction Survey)

Measure customer satisfaction after conversations are resolved.

**Features:**
- Auto-prompt customers via SignalR when conversation is resolved
- Customers submit a 1-5 star rating + optional comment
- Anonymous submission (no auth required — uses conversation UID)
- Duplicate prevention (one rating per conversation)
- Org-wide summary with averages and per-rating counts

**Data Model:**
```
CsatSurvey
├── Id (long)
├── Organizationid (int)       ← tenant-scoped
├── ConversationId (long)      ← FK to Conversation
├── CustomerId (long)
├── Rating (int)               ← 1-5 stars
├── Comment (string)           ← optional feedback
└── SubmittedOn (DateTime)

Organization (new fields)
├── CsatEnabled (bool)         ← toggle on/off
└── CsatQuestion (string)      ← "How would you rate your experience?"
```

**How It Works:**
1. Admin enables CSAT in organization settings (`CsatEnabled = true`)
2. Agent resolves a conversation
3. `UpdateConversationStatusHandler` checks if CSAT is enabled
4. If enabled, sends a `CsatSurveyListener` event to customer's SignalR connection with the survey question
5. Customer's browser/widget shows a rating dialog
6. Customer submits rating via `POST /api/Csat/Submit` (anonymous endpoint)
7. Admin views results via `GET /api/Csat/GetSummary`

**API Endpoints:**
| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| POST | `/api/Csat/Submit` | Anonymous | Customer submits rating |
| GET | `/api/Csat/GetByConversation?conversationId=` | Required | Get rating for specific conversation |
| GET | `/api/Csat/GetSummary` | Required | Org-wide averages and counts |

**Summary Response Example:**
```json
{
  "averageRating": 4.2,
  "totalResponses": 156,
  "rating1Count": 3,
  "rating2Count": 8,
  "rating3Count": 22,
  "rating4Count": 55,
  "rating5Count": 68
}
```

### 7.4 Auto-Assignment (Least-Busy)

Automatically route new conversations to available agents without manual assignment.

**Features:**
- Configurable per organization (enable/disable)
- Max chats per agent limit (0 = unlimited)
- Assignment mode: "least-busy" (agent with fewest active conversations)
- Per-group toggle (`AutoAssignEnabled` on `Usergroup`)
- Only considers **online** agents (checks SignalR connections + DB connection IDs)
- Skips agents at max capacity

**Data Model:**
```
AutoAssignmentConfig
├── Id (int)
├── Organizationid (int)
├── IsEnabled (bool)
├── MaxChatsPerAgent (int)     ← 0 = unlimited
└── AssignmentMode (string)    ← "least-busy"

Usergroup (new field)
└── AutoAssignEnabled (bool)   ← per-group toggle
```

**How It Works:**
1. Admin configures auto-assignment via `POST /api/AutoAssignment/SaveConfig`
2. New chat arrives → `NewChatHandler` creates the conversation
3. `AutoAssignmentService.TryAutoAssign()` is called:
   - Check if auto-assignment is enabled for the org
   - If conversation has a group, check group's `AutoAssignEnabled`
   - Get candidate agents (from group or all org agents)
   - Filter to only online agents by checking:
     - `ChatHub.GetSuperAdminConnections(orgId)` — admin web connections
     - `ChatHub.GetGroupAdminConnections(orgId)` — group admin connections
     - `Usermaster.Userconnectionid` / `Mobileuserconnectionid` — direct connections
   - Count each agent's active (non-resolved) conversations
   - Skip agents at `MaxChatsPerAgent` limit
   - Pick the agent with the fewest active conversations
   - Assign the conversation (`conversation.Agentid = selectedAgentId`)
4. If no agent is available, conversation stays unassigned (normal queue behavior)

**API Endpoints:**
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/AutoAssignment/GetConfig` | Get auto-assignment configuration |
| POST | `/api/AutoAssignment/SaveConfig` | Save configuration |

---

## 8. Database Schema

### All Tables

| Table | Tenant-Scoped | Description |
|-------|:------------:|-------------|
| `organization` | No | Organizations (tenants) |
| `usermaster` | Yes | Users/agents |
| `userrole` | Yes | Role definitions |
| `userrolemapping` | No | User-role associations |
| `usergroup` | Yes | Agent groups |
| `usergroupmapping` | No | Group membership |
| `action` | No | System actions/menu items |
| `roleactionmapping` | No | Role-permission mapping |
| `conversation` | Yes | Chat conversations |
| `conversationdetails` | No | Individual messages |
| `customers` | Yes | Customer records |
| `channels` | Yes | Chat channels |
| `topics` | Yes | Departments/topics |
| `business` | Yes | Business entities |
| `businessday` | No | Business day config |
| `businesshours` | No | Operating hours |
| `fb_pages` | Yes | Connected Facebook pages |
| `whatsapp_numbers` | Yes | Connected WhatsApp numbers |
| `fcmconfiguration` | Yes | Push notification config |
| `fcmconfigurationscount` | No | Push notification stats |
| `smtp_configurations` | Yes | SMTP email config |
| `invitations` | Yes | Agent invitations |
| `onboarding_status` | Yes | Onboarding progress |
| `canned_responses` | Yes | Template responses |
| `canned_response_categories` | Yes | Response categories |
| `conversation_tags` | Yes | Tag definitions |
| `conversation_tag_mappings` | No | Tag-conversation links |
| `csat_surveys` | Yes | Customer satisfaction ratings |
| `auto_assignment_configs` | Yes | Auto-assignment settings |

### Entity Relationship Overview

```
Organization (1) ──── (*) Usermaster
Organization (1) ──── (*) Customer
Organization (1) ──── (*) Conversation
Organization (1) ──── (*) Channel

Conversation (*) ──── (1) Customer
Conversation (1) ──── (*) Conversationdetail (messages)
Conversation (*) ──── (*) ConversationTag (via ConversationTagMapping)
Conversation (1) ──── (0..1) CsatSurvey

Usermaster (*) ──── (*) Userrole (via Userrolemapping)
Usermaster (*) ──── (*) Usergroup (via Usergroupmapping)

CannedResponse (*) ──── (0..1) CannedResponseCategory
```

---

## 9. API Reference

### Authentication
All endpoints require `Authorization: Bearer <JWT>` header unless marked `[AllowAnonymous]`.

### Standard Response Format
```json
{
  "isSuccess": true,
  "message": "Success",
  "result": { ... },
  "id": 0
}
```

### Complete Endpoint List

#### Account
| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| POST | `/api/Account/Login` | No | Authenticate user, returns JWT |
| POST | `/api/Account/Logout` | Yes | Logout user |

#### Registration
| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| POST | `/api/Registration/Register` | No | Register new organization + admin |

#### Organization
| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| GET | `/api/Organization/GetOrganization` | Yes | Get org settings |
| POST | `/api/Organization/AddOrganization` | Yes | Create organization |
| PUT | `/api/Organization/UpdateOrganization` | Yes | Update org settings (widget, CSAT, etc.) |

#### User Management
| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| GET | `/api/UserManagement/GetAllUsers` | Yes | List all users |
| GET | `/api/UserManagement/GetUserById?id=` | Yes | Get user details |
| POST | `/api/UserManagement/SaveUser` | Yes | Create user |
| PUT | `/api/UserManagement/UpdateUser` | Yes | Update user |
| DELETE | `/api/UserManagement/DeleteUserById?id=` | Yes | Delete user |
| GET | `/api/UserManagement/GetAllGroups` | Yes | List groups |
| POST | `/api/UserManagement/SaveGroup` | Yes | Create group |
| PUT | `/api/UserManagement/Updategroup` | Yes | Update group |
| DELETE | `/api/UserManagement/DeleteGroupById?id=` | Yes | Delete group |
| GET | `/api/UserManagement/GetAgentsByGroupId?id=` | Yes | Agents in group |
| POST | `/api/UserManagement/ChangePassword` | Yes | Change password |

#### Chat
| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| GET | `/api/Chat/GetConversations` | Yes | List conversations (paginated) |
| GET | `/api/Chat/GetConversationsByUId?uid=` | Yes | Get conversation by UID |
| GET | `/api/Chat/GetConversationsCount` | Yes | Unread/active counts |
| PUT | `/api/Chat/UpdateConversationStatus` | Yes | Resolve/reopen conversation |
| POST | `/api/Chat/UploadFiles` | Yes | Upload attachments to S3 |
| GET | `/api/Chat/DownloadFile?key=` | Yes | Download file from S3 |

#### Canned Responses
| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| GET | `/api/CannedResponse/GetAll` | Yes | All responses (org + personal) |
| GET | `/api/CannedResponse/Search?query=` | Yes | Search responses |
| POST | `/api/CannedResponse/Save` | Yes | Create/update response |
| DELETE | `/api/CannedResponse/Delete?id=` | Yes | Soft-delete response |
| GET | `/api/CannedResponse/GetCategories` | Yes | List categories |
| POST | `/api/CannedResponse/SaveCategory` | Yes | Create/update category |

#### Conversation Tags
| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| GET | `/api/ConversationTag/GetAll` | Yes | All tags for org |
| POST | `/api/ConversationTag/Save` | Yes | Create/update tag |
| DELETE | `/api/ConversationTag/Delete?id=` | Yes | Delete tag |
| POST | `/api/ConversationTag/Assign` | Yes | Tag a conversation |
| DELETE | `/api/ConversationTag/Remove?conversationId=&tagId=` | Yes | Untag |
| GET | `/api/ConversationTag/GetByConversation?conversationId=` | Yes | Tags on conversation |

#### CSAT Surveys
| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| POST | `/api/Csat/Submit` | No | Customer submits rating |
| GET | `/api/Csat/GetByConversation?conversationId=` | Yes | Rating for conversation |
| GET | `/api/Csat/GetSummary` | Yes | Org-wide summary |

#### Auto-Assignment
| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| GET | `/api/AutoAssignment/GetConfig` | Yes | Get configuration |
| POST | `/api/AutoAssignment/SaveConfig` | Yes | Save configuration |

#### Invitations
| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| POST | `/api/Invitation/Invite` | Yes | Send email invitation |
| GET | `/api/Invitation/GetPending` | Yes | List pending invitations |
| DELETE | `/api/Invitation/Revoke?id=` | Yes | Cancel invitation |
| GET | `/api/Invitation/Validate?token=` | No | Validate invitation token |
| POST | `/api/Invitation/Accept` | No | Accept invitation, create account |

#### Onboarding
| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| GET | `/api/Onboarding/GetStatus` | Yes | Get onboarding progress |
| PUT | `/api/Onboarding/Complete` | Yes | Mark onboarding complete |

#### Widget
| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| GET | `/api/Widget/GetEmbedCode?channelId=` | Yes | Get embed HTML/JS snippet |
| GET | `/api/Widget/GetConfig?channelId=&token=` | No | Widget runtime config |

#### SMTP
| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| GET | `/api/Smtp/GetConfig` | Yes | Get SMTP settings |
| POST | `/api/Smtp/SaveConfig` | Yes | Save SMTP settings |
| POST | `/api/Smtp/TestConfig` | Yes | Send test email |

#### Channels, Topics, Business Hours, Roles, Permissions
| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| GET | `/api/Channel/GetChannels` | Yes | List channels |
| POST | `/api/Channel/SaveChannel` | Yes | Create channel |
| GET | `/api/Topic/GetAllTopics` | Yes | List topics |
| POST | `/api/Topic/AddTopic` | Yes | Create topic |
| GET | `/api/BusinessHours/GetAllBusinessHours` | Yes | Get business hours |
| POST | `/api/BusinessHours/AddBusinessHours` | Yes | Set business hours |
| GET | `/api/Role/GetAllRole` | Yes | List roles |
| POST | `/api/Role/SaveUserRole` | Yes | Create role |
| GET | `/api/Permission/GetAllActions` | Yes | List permissions |

#### Facebook & WhatsApp
| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| POST | `/api/Facebook/FacebookAuth` | Yes | Connect Facebook page |
| GET | `/api/Facebook/GetAllPages` | Yes | List connected pages |
| GET/POST | `/api/Facebook/Webhook` | No | Facebook webhook receiver |
| GET/POST | `/api/WhatsApp/WhatsAppWebhook` | No | WhatsApp webhook receiver |

---

## 10. Real-Time Communication (SignalR)

### Hub URL
```
ws://localhost:5000/chatHub
```

### Client-Side Events (Server → Client)

| Event | Description |
|-------|-------------|
| `EngageListner` | New/updated conversation notification |
| `NotificationListner` | General notification |
| `IndicateTypingListner` | Agent/customer is typing |
| `SyncMessagesListner` | Sync missed messages |
| `ConversationStatusListner` | Conversation resolved/reopened |
| `ReadReceiptListner` | Message read confirmation |
| `AssignedChatListner` | Chat assigned to agent |
| `CsatSurveyListener` | CSAT survey prompt for customer |

### Server-Side Events (Client → Server)

| Event | Description |
|-------|-------------|
| `AgentJoined` | Agent connects to hub |
| `CustomerJoinedFromWidget` | Customer opens chat widget |
| `CustomerJoinedFromMobile` | Customer opens mobile app |
| `NewChat` | Customer starts new conversation |
| `SendPrivateMessage` | Send message in conversation |
| `AssignChat` | Assign conversation to agent/group |
| `IndicateTyping` | Send typing indicator |
| `ReadReceipt` | Mark messages as read |
| `UpdateConversationStatus` | Resolve/reopen conversation |

### Connection Flow

```
1. Agent opens dashboard → connects to SignalR with JWT token
2. Hub validates token, extracts orgId
3. Agent added to org-specific connection dictionary
4. Customer opens widget → connects to SignalR
5. Customer sends message → NewChatHandler creates conversation
6. AutoAssignmentService checks for available agent
7. If agent found → assigns conversation, notifies agent via EngageListner
8. Agent replies → SendPrivateMessageHandler delivers to customer
9. Agent resolves → UpdateConversationStatusHandler sends CSAT prompt
```

---

## 11. Frontend Application

### Pages

| Route | Page | Description |
|-------|------|-------------|
| `/login` | Login | Email + password authentication |
| `/dashboard` | Dashboard | Overview with stats |
| `/chat` | Chat | Main chat interface with conversation list + chat window |
| `/customers` | Customers | Customer directory |
| `/users` | Users | Agent management |
| `/groups` | Groups | Team/group management |
| `/roles` | Roles | Role-based access control |
| `/channels` | Channels | Channel management |
| `/facebook` | Facebook | Facebook page connections |
| `/topics` | Topics | Department/topic management |
| `/business-hours` | Business Hours | Operating hours config |
| `/organization` | Organization | Org settings + widget config |

### Core Services
| Service | Purpose |
|---------|---------|
| `AuthService` | Login, logout, token management |
| `ChatService` | Conversation and message APIs |
| `UserService` | User management APIs |
| `CustomerService` | Customer APIs |
| `SignalRService` | Real-time connection management |
| `SettingsService` | App configuration |

### Guards & Interceptors
| File | Purpose |
|------|---------|
| `AuthGuard` | Redirects unauthenticated users to `/login` |
| `JwtInterceptor` | Attaches `Authorization: Bearer` header to all HTTP requests |
| `ErrorInterceptor` | Handles HTTP errors globally (401 → logout, etc.) |

---

## 12. Authentication & Authorization

### JWT Token Structure
```json
{
  "UserId": "10001",
  "Name": "Ali",
  "Email": "ali@test.com",
  "IsSuperAdmin": "True",
  "AccessLevel": "0",
  "OrganizationId": "1001",
  "nbf": 1772655584,
  "exp": 1772673584,
  "iss": "emlaakfinancials.com",
  "aud": "emlaakfinancials.com"
}
```

### Role-Based Access Control
- **Roles** (e.g., Super Admin, Agent) are defined per organization
- **Actions** are system-wide menu items and permissions
- **RoleActionMapping** links roles to actions with access levels
- Frontend sidebar is dynamically generated based on the user's role permissions

### Access Levels
| Level | Description |
|-------|-------------|
| Super Admin | Full access to all features and all conversations |
| Group Admin | Access to their group's conversations and agents |
| Agent | Access to assigned conversations only |

---

## 13. Third-Party Integrations

### Facebook Messenger
- **Setup**: Admin connects Facebook page via OAuth (`POST /api/Facebook/FacebookAuth`)
- **Webhook**: Facebook sends events to `POST /api/Facebook/Webhook`
- **Flow**: Customer messages on Messenger → webhook → create conversation → notify agents via SignalR
- **Reply**: Agent replies in dashboard → Facebook Graph API sends message back to customer

### WhatsApp Business
- **Setup**: Admin adds WhatsApp business number
- **Webhook**: WhatsApp Cloud API sends events to `POST /api/WhatsApp/WhatsAppWebhook`
- **Flow**: Customer messages on WhatsApp → webhook → create conversation → notify agents
- **Reply**: Agent replies → WhatsApp API sends message back

### AWS S3
- **Purpose**: File storage for images, documents, and attachments
- **Upload**: `POST /api/Chat/UploadFiles` → stores in S3 bucket
- **Download**: `GET /api/Chat/DownloadFile?key=` → generates presigned URL

### Firebase Cloud Messaging (FCM)
- **Purpose**: Push notifications for mobile apps
- **Config**: `POST /api/FcmConfiguration/AddFcmConfiguration` with server key + sender ID
- **Usage**: Automatic push notifications when agent receives new message on mobile

---

## 14. How to Run

### Prerequisites
- .NET Core 3.1 SDK
- Node.js 18+
- SQL Server (LocalDB or full instance)

### Backend
```bash
cd converza-backend

# Restore packages
dotnet restore Converza.sln

# Apply database migrations
dotnet ef database update --project DataAccessLayer --startup-project Converza

# Run the backend
dotnet run --project Converza --urls "http://localhost:5000"
```

Backend will be available at:
- **API**: http://localhost:5000
- **Swagger**: http://localhost:5000/swagger
- **SignalR Hub**: ws://localhost:5000/chatHub

### Frontend
```bash
cd converza-frontend

# Install dependencies
npm install

# Run the frontend
ng serve
```

Frontend will be available at:
- **App**: http://localhost:4200

### First-Time Setup
1. Open http://localhost:5000/swagger
2. Call `POST /api/Registration/Register` with:
   ```json
   {
     "OrgName": "My Company",
     "AdminFirstName": "Ali",
     "AdminLastName": "Khan",
     "AdminEmail": "ali@test.com",
     "AdminPassword": "Test123",
     "AdminContactNo": "03001234567",
     "Timezone": "Asia/Karachi"
   }
   ```
3. Use the returned JWT token to call other APIs
4. Open http://localhost:4200 and login with `ali@test.com` / `Test123`

---

## 15. Future Roadmap

### Phase 4 — Analytics & Reporting
- Agent performance dashboards (response time, resolution time, CSAT)
- Conversation volume trends and peak hours
- Tag-based reports
- Exportable reports (CSV, PDF)

### Phase 5 — Advanced Features
- Chatbot / AI auto-responses
- Knowledge base for self-service
- SLA management and escalation rules
- Conversation transfer between agents
- Audit logs

### Phase 6 — Billing & Subscription
- Stripe/payment integration
- Usage-based or tiered pricing plans
- Trial period management
- Invoice generation

### Phase 7 — Mobile Apps
- React Native or Flutter mobile app for agents
- Push notification deep links
- Offline message queue

---

## Summary

Converza is a **production-ready, multi-tenant customer support SaaS platform** with:

- **3 completed phases** of development (Multi-tenancy, Self-service Onboarding, Core Features)
- **23 API controllers** with 80+ endpoints
- **31 database models** with tenant isolation
- **14 SignalR handlers** for real-time communication
- **13 frontend pages** with Angular Material UI
- **3 channel integrations** (Web Widget, Facebook, WhatsApp)
- **Complete RBAC** (roles, permissions, groups)
- **Auto-assignment**, **CSAT surveys**, **canned responses**, and **conversation tags**

The platform is designed to scale to thousands of organizations, each with their own agents, customers, and conversations — all running on a single deployment with full data isolation.
