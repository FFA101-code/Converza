import { Routes } from '@angular/router';
import { authGuard } from './core/guards/auth.guard';
import { LoginComponent } from './features/auth/login/login';
import { DashboardComponent } from './features/dashboard/dashboard';

export const routes: Routes = [
  {
    path: '',
    redirectTo: 'dashboard',
    pathMatch: 'full',
  },
  {
    path: 'login',
    component: LoginComponent,
  },
  {
    path: 'dashboard',
    component: DashboardComponent,
    canActivate: [authGuard],
  },
  {
    path: 'chat',
    loadComponent: () =>
      import('./features/chat/chat').then((m) => m.Chat),
    canActivate: [authGuard],
  },
  {
    path: 'customers',
    loadComponent: () =>
      import('./features/customers/customers').then((m) => m.CustomersComponent),
    canActivate: [authGuard],
  },
  {
    path: 'users',
    loadComponent: () =>
      import('./features/users/users').then((m) => m.Users),
    canActivate: [authGuard],
  },
  {
    path: 'groups',
    loadComponent: () =>
      import('./features/groups/groups').then((m) => m.Groups),
    canActivate: [authGuard],
  },
  {
    path: 'roles',
    loadComponent: () =>
      import('./features/roles/roles').then((m) => m.Roles),
    canActivate: [authGuard],
  },
  {
    path: 'channels',
    loadComponent: () =>
      import('./features/channels/channels').then((m) => m.Channels),
    canActivate: [authGuard],
  },
  {
    path: 'facebook',
    loadComponent: () =>
      import('./features/facebook/facebook').then((m) => m.Facebook),
    canActivate: [authGuard],
  },
  {
    path: 'topics',
    loadComponent: () =>
      import('./features/topics/topics').then((m) => m.Topics),
    canActivate: [authGuard],
  },
  {
    path: 'business-hours',
    loadComponent: () =>
      import('./features/business-hours/business-hours').then((m) => m.BusinessHours),
    canActivate: [authGuard],
  },
  {
    path: 'organization',
    loadComponent: () =>
      import('./features/organization/organization').then((m) => m.Organization),
    canActivate: [authGuard],
  },
  {
    path: 'analytics',
    loadComponent: () =>
      import('./features/analytics/analytics').then((m) => m.AnalyticsComponent),
    canActivate: [authGuard],
  },
  {
    path: 'canned-responses',
    loadComponent: () =>
      import('./features/canned-responses/canned-responses').then((m) => m.CannedResponsesComponent),
    canActivate: [authGuard],
  },
  {
    path: 'conversation-tags',
    loadComponent: () =>
      import('./features/conversation-tags/conversation-tags').then((m) => m.ConversationTagsComponent),
    canActivate: [authGuard],
  },
  {
    path: 'knowledge-base',
    loadComponent: () =>
      import('./features/knowledge-base/knowledge-base').then((m) => m.KnowledgeBaseComponent),
    canActivate: [authGuard],
  },
  {
    path: 'sla',
    loadComponent: () =>
      import('./features/sla/sla').then((m) => m.SlaComponent),
    canActivate: [authGuard],
  },
  {
    path: 'csat',
    loadComponent: () =>
      import('./features/csat/csat').then((m) => m.CsatComponent),
    canActivate: [authGuard],
  },
  {
    path: 'transfers',
    loadComponent: () =>
      import('./features/transfers/transfers').then((m) => m.TransfersComponent),
    canActivate: [authGuard],
  },
  {
    path: 'auto-assignment',
    loadComponent: () =>
      import('./features/auto-assignment/auto-assignment').then((m) => m.AutoAssignmentComponent),
    canActivate: [authGuard],
  },
  {
    path: 'billing',
    loadComponent: () =>
      import('./features/billing/billing').then((m) => m.BillingComponent),
    canActivate: [authGuard],
  },
  {
    path: 'audit-logs',
    loadComponent: () =>
      import('./features/audit-logs/audit-logs').then((m) => m.AuditLogsComponent),
    canActivate: [authGuard],
  },
  {
    path: '**',
    redirectTo: 'dashboard',
  },
];
