import { Component, inject, signal, OnInit, OnDestroy } from '@angular/core';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { ChatService } from '../../core/services/chat.service';
import { AuthService } from '../../core/services/auth.service';
import { ConversationsCountVM } from '../../core/models';

interface StatCard {
  key: keyof ConversationsCountVM;
  label: string;
  icon: string;
  color: string;
}

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [MatCardModule, MatIconModule, MatProgressSpinnerModule],
  templateUrl: './dashboard.html',
  styleUrl: './dashboard.scss',
})
export class DashboardComponent implements OnInit, OnDestroy {
  private readonly chatService = inject(ChatService);
  private readonly authService = inject(AuthService);
  private refreshInterval: ReturnType<typeof setInterval> | null = null;

  readonly isLoading = signal(true);
  readonly counts = signal<ConversationsCountVM>({
    newCount: 0,
    assignedCount: 0,
    resolvedCount: 0,
    allAssignedCount: 0,
  });

  readonly statCards: StatCard[] = [
    { key: 'newCount', label: 'New Conversations', icon: 'fiber_new', color: '#3b82f6' },
    { key: 'assignedCount', label: 'Assigned', icon: 'person_add', color: '#f59e0b' },
    { key: 'resolvedCount', label: 'Resolved', icon: 'check_circle', color: '#22c55e' },
    { key: 'allAssignedCount', label: 'All Conversations', icon: 'forum', color: '#8b5cf6' },
  ];

  ngOnInit(): void {
    this.loadCounts();
    this.refreshInterval = setInterval(() => this.loadCounts(), 30000);
  }

  ngOnDestroy(): void {
    if (this.refreshInterval) {
      clearInterval(this.refreshInterval);
    }
  }

  private loadCounts(): void {
    const user = this.authService.getUser();
    if (!user) return;

    const userId = user.userId;
    const isAdmin = user.isSuperAdmin;

    this.chatService.getConversationsCount(userId, isAdmin).subscribe({
      next: (response) => {
        if (response.isSuccess && response.result?.length > 0) {
          this.counts.set(response.result[0]);
        }
        this.isLoading.set(false);
      },
      error: () => {
        this.isLoading.set(false);
      },
    });
  }

  getCountValue(key: keyof ConversationsCountVM): number {
    return this.counts()[key];
  }
}
