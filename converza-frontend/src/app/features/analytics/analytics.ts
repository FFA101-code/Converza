import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatTableModule } from '@angular/material/table';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatTabsModule } from '@angular/material/tabs';
import { ApiService } from '../../core/services/api.service';
import {
  DashboardSummaryVM,
  AgentPerformanceVM,
  HourlyVolumeVM,
} from '../../core/models';

@Component({
  selector: 'app-analytics',
  standalone: true,
  imports: [CommonModule, MatCardModule, MatIconModule, MatTableModule, MatProgressSpinnerModule, MatTabsModule],
  templateUrl: './analytics.html',
  styleUrl: './analytics.scss',
})
export class AnalyticsComponent implements OnInit {
  private readonly api = inject(ApiService);

  readonly isLoading = signal(true);
  readonly summary = signal<DashboardSummaryVM | null>(null);
  readonly agents = signal<AgentPerformanceVM[]>([]);
  readonly peakHours = signal<HourlyVolumeVM[]>([]);

  readonly agentColumns = ['agentName', 'assignedConversations', 'resolvedConversations', 'avgFirstResponseMinutes', 'csatAverage'];

  ngOnInit(): void {
    this.loadData();
  }

  private loadData(): void {
    this.api.getDashboardSummary().subscribe({
      next: (res) => {
        if (res.isSuccess) this.summary.set(res.result);
        this.isLoading.set(false);
      },
      error: () => this.isLoading.set(false),
    });

    this.api.getAgentPerformance().subscribe({
      next: (res) => {
        if (res.isSuccess) this.agents.set(res.result ?? []);
      },
    });

    this.api.getPeakHours().subscribe({
      next: (res) => {
        if (res.isSuccess) this.peakHours.set(res.result ?? []);
      },
    });
  }

  getMaxHourCount(): number {
    const hours = this.peakHours();
    if (!hours.length) return 1;
    return Math.max(...hours.map((h) => h.count), 1);
  }
}
