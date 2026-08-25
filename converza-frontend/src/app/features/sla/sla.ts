import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSlideToggleModule } from '@angular/material/slide-toggle';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatTabsModule } from '@angular/material/tabs';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { ApiService } from '../../core/services/api.service';
import { SlaPolicyVM, SlaBreachLogVM, SlaSummaryVM } from '../../core/models';

@Component({
  selector: 'app-sla',
  standalone: true,
  imports: [
    CommonModule, ReactiveFormsModule,
    MatCardModule, MatIconModule, MatTableModule, MatButtonModule,
    MatFormFieldModule, MatInputModule, MatSlideToggleModule,
    MatSnackBarModule, MatTabsModule, MatProgressSpinnerModule,
  ],
  templateUrl: './sla.html',
  styleUrl: './sla.scss',
})
export class SlaComponent implements OnInit {
  private readonly api = inject(ApiService);
  private readonly fb = inject(FormBuilder);
  private readonly snack = inject(MatSnackBar);

  readonly isLoading = signal(true);
  readonly summary = signal<SlaSummaryVM | null>(null);
  readonly policies = signal<SlaPolicyVM[]>([]);
  readonly breaches = signal<SlaBreachLogVM[]>([]);
  readonly showForm = signal(false);
  readonly editingId = signal(0);

  readonly policyColumns = ['name', 'firstResponseMinutes', 'resolutionMinutes', 'escalateOnBreach', 'isActive', 'actions'];
  readonly breachColumns = ['conversationId', 'policyName', 'breachType', 'breachedOn', 'isEscalated'];

  readonly form = this.fb.group({
    name: ['', Validators.required],
    firstResponseMinutes: [30, Validators.required],
    resolutionMinutes: [480, Validators.required],
    escalateOnBreach: [false],
    isActive: [true],
  });

  ngOnInit(): void { this.loadAll(); }

  loadAll(): void {
    this.api.getSlaSummary().subscribe({
      next: (res) => { if (res.isSuccess) this.summary.set(res.result); this.isLoading.set(false); },
      error: () => this.isLoading.set(false),
    });
    this.api.getSlaPolicies().subscribe({ next: (res) => { if (res.isSuccess) this.policies.set(res.result ?? []); } });
    this.api.getSlaBreaches().subscribe({ next: (res) => { if (res.isSuccess) this.breaches.set(res.result ?? []); } });
  }

  openForm(p?: SlaPolicyVM): void {
    this.showForm.set(true);
    this.editingId.set(p?.id ?? 0);
    if (p) {
      this.form.patchValue({ name: p.name, firstResponseMinutes: p.firstResponseMinutes, resolutionMinutes: p.resolutionMinutes, escalateOnBreach: p.escalateOnBreach, isActive: p.isActive });
    } else {
      this.form.reset({ name: '', firstResponseMinutes: 30, resolutionMinutes: 480, escalateOnBreach: false, isActive: true });
    }
  }

  save(): void {
    if (this.form.invalid) return;
    this.api.saveSlaPolicy({ ...this.form.value, id: this.editingId() } as Partial<SlaPolicyVM>).subscribe({
      next: (res) => {
        if (res.isSuccess) { this.snack.open('Policy saved', 'OK', { duration: 2000 }); this.showForm.set(false); this.loadAll(); }
      },
    });
  }

  deletePolicy(id: number): void {
    this.api.deleteSlaPolicy(id).subscribe({
      next: (res) => { if (res.isSuccess) { this.snack.open('Policy deleted', 'OK', { duration: 2000 }); this.loadAll(); } },
    });
  }
}
