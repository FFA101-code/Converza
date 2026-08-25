import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { ApiService } from '../../core/services/api.service';
import { CsatSummaryVM } from '../../core/models';

@Component({
  selector: 'app-csat',
  standalone: true,
  imports: [CommonModule, MatCardModule, MatIconModule, MatProgressSpinnerModule],
  templateUrl: './csat.html',
  styleUrl: './csat.scss',
})
export class CsatComponent implements OnInit {
  private readonly api = inject(ApiService);

  readonly isLoading = signal(true);
  readonly summary = signal<CsatSummaryVM | null>(null);
  readonly stars = [1, 2, 3, 4, 5];

  ngOnInit(): void {
    this.api.getCsatSummary().subscribe({
      next: (res) => {
        if (res.isSuccess) this.summary.set(res.result);
        this.isLoading.set(false);
      },
      error: () => this.isLoading.set(false),
    });
  }

  getRatingCount(rating: number): number {
    const s = this.summary();
    if (!s?.ratingDistribution) return 0;
    return s.ratingDistribution[rating] ?? 0;
  }

  getRatingPercent(rating: number): number {
    const s = this.summary();
    if (!s || !s.totalResponses) return 0;
    return (this.getRatingCount(rating) / s.totalResponses) * 100;
  }
}
