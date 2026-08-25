import { Component, inject, input, output } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { AsyncPipe } from '@angular/common';
import { MatListModule } from '@angular/material/list';
import { MatIconModule } from '@angular/material/icon';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatDividerModule } from '@angular/material/divider';
import { MatButtonModule } from '@angular/material/button';
import { AuthService } from '../../../core/services/auth.service';

export interface NavItem {
  label: string;
  icon: string;
  route: string;
}

@Component({
  selector: 'app-sidebar',
  standalone: true,
  imports: [
    RouterLink,
    RouterLinkActive,
    AsyncPipe,
    MatListModule,
    MatIconModule,
    MatTooltipModule,
    MatDividerModule,
    MatButtonModule,
  ],
  templateUrl: './sidebar.html',
  styleUrl: './sidebar.scss',
})
export class SidebarComponent {
  private readonly authService = inject(AuthService);

  readonly isExpanded = input<boolean>(true);
  readonly toggleSidenav = output<void>();

  readonly currentUser$ = this.authService.currentUser$;

  readonly navItems: NavItem[] = [
    { label: 'Dashboard', icon: 'dashboard', route: '/dashboard' },
    { label: 'Chat', icon: 'chat', route: '/chat' },
    { label: 'Analytics', icon: 'analytics', route: '/analytics' },
    { label: 'Customers', icon: 'people', route: '/customers' },
    { label: 'Users', icon: 'person', route: '/users' },
    { label: 'Groups', icon: 'group_work', route: '/groups' },
    { label: 'Roles', icon: 'admin_panel_settings', route: '/roles' },
    { label: 'Canned Responses', icon: 'quickreply', route: '/canned-responses' },
    { label: 'Tags', icon: 'label', route: '/conversation-tags' },
    { label: 'Channels', icon: 'device_hub', route: '/channels' },
    { label: 'Facebook Pages', icon: 'facebook', route: '/facebook' },
    { label: 'Topics', icon: 'topic', route: '/topics' },
    { label: 'Knowledge Base', icon: 'library_books', route: '/knowledge-base' },
    { label: 'SLA', icon: 'timer', route: '/sla' },
    { label: 'CSAT', icon: 'star_rate', route: '/csat' },
    { label: 'Transfers', icon: 'swap_horiz', route: '/transfers' },
    { label: 'Auto-Assignment', icon: 'auto_fix_high', route: '/auto-assignment' },
    { label: 'Business Hours', icon: 'schedule', route: '/business-hours' },
    { label: 'Organization', icon: 'business', route: '/organization' },
    { label: 'Billing', icon: 'payment', route: '/billing' },
    { label: 'Audit Logs', icon: 'history', route: '/audit-logs' },
  ];

  onToggle(): void {
    this.toggleSidenav.emit();
  }

  onLogout(): void {
    this.authService.logout().subscribe({
      next: () => {},
      error: () => {
        // Force logout even if the server call fails
        this.authService.forceLogout();
      },
    });
  }
}
