import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { MatChipsModule } from '@angular/material/chips';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { ApiService } from '../../core/services/api.service';
import { OrganizationSubscriptionVM, UsageSummaryVM, SubscriptionPlanVM, BillingHistoryVM } from '../../core/models';

@Component({
  selector: 'app-billing',
  standalone: true,
  imports: [CommonModule, MatCardModule, MatIconModule, MatTableModule, MatButtonModule, MatChipsModule, MatSnackBarModule, MatProgressSpinnerModule],
  templateUrl: './billing.html',
  styleUrl: './billing.scss',
})
export class BillingComponent implements OnInit {
  private readonly api = inject(ApiService);
  private readonly snack = inject(MatSnackBar);

  readonly isLoading = signal(true);
  readonly subscription = signal<OrganizationSubscriptionVM | null>(null);
  readonly usage = signal<UsageSummaryVM | null>(null);
  readonly plans = signal<SubscriptionPlanVM[]>([]);
  readonly history = signal<BillingHistoryVM[]>([]);

  readonly historyColumns = ['invoiceNumber', 'description', 'amount', 'status', 'billingDate', 'paymentMethod'];

  ngOnInit(): void { this.loadAll(); }

  loadAll(): void {
    this.api.getSubscription().subscribe({ next: (res) => { if (res.isSuccess) this.subscription.set(res.result); this.isLoading.set(false); }, error: () => this.isLoading.set(false) });
    this.api.getUsage().subscribe({ next: (res) => { if (res.isSuccess) this.usage.set(res.result); } });
    this.api.getPlans().subscribe({ next: (res) => { if (res.isSuccess) this.plans.set(res.result ?? []); } });
    this.api.getBillingHistory().subscribe({ next: (res) => { if (res.isSuccess) this.history.set(res.result ?? []); } });
  }

  startTrial(planId: number): void {
    this.api.startTrial(planId).subscribe({
      next: (res) => { this.snack.open(res.message, 'OK', { duration: 3000 }); if (res.isSuccess) this.loadAll(); },
    });
  }

  subscribePlan(planId: number): void {
    this.api.subscribe({ planId, billingCycle: 'monthly', paymentMethod: 'card', externalPaymentId: '' }).subscribe({
      next: (res) => { this.snack.open(res.message, 'OK', { duration: 3000 }); if (res.isSuccess) this.loadAll(); },
    });
  }

  cancelSub(): void {
    this.api.cancelSubscription().subscribe({
      next: (res) => { this.snack.open(res.message, 'OK', { duration: 3000 }); if (res.isSuccess) this.loadAll(); },
    });
  }

  agentPercent(): number {
    const u = this.usage();
    return u ? Math.min(100, (u.currentAgents / u.maxAgents) * 100) : 0;
  }

  convPercent(): number {
    const u = this.usage();
    return u ? Math.min(100, (u.currentMonthConversations / u.maxConversationsPerMonth) * 100) : 0;
  }
}
