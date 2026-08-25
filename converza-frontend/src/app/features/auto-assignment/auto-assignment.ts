import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatSlideToggleModule } from '@angular/material/slide-toggle';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { ApiService } from '../../core/services/api.service';
import { AutoAssignmentConfigVM } from '../../core/models';

@Component({
  selector: 'app-auto-assignment',
  standalone: true,
  imports: [
    CommonModule, ReactiveFormsModule,
    MatCardModule, MatIconModule, MatButtonModule,
    MatFormFieldModule, MatInputModule, MatSelectModule,
    MatSlideToggleModule, MatSnackBarModule, MatProgressSpinnerModule,
  ],
  templateUrl: './auto-assignment.html',
  styleUrl: './auto-assignment.scss',
})
export class AutoAssignmentComponent implements OnInit {
  private readonly api = inject(ApiService);
  private readonly fb = inject(FormBuilder);
  private readonly snack = inject(MatSnackBar);

  readonly isLoading = signal(true);
  readonly configId = signal(0);

  readonly form = this.fb.group({
    isEnabled: [false],
    assignmentMode: ['round-robin', Validators.required],
    maxChatsPerAgent: [0, [Validators.required, Validators.min(0)]],
  });

  ngOnInit(): void {
    this.api.getAutoAssignConfig().subscribe({
      next: (res) => {
        if (res.isSuccess && res.result) {
          this.configId.set(res.result.id);
          this.form.patchValue({
            isEnabled: res.result.isEnabled,
            assignmentMode: res.result.assignmentMode,
            maxChatsPerAgent: res.result.maxChatsPerAgent,
          });
        }
        this.isLoading.set(false);
      },
      error: () => this.isLoading.set(false),
    });
  }

  save(): void {
    const config: AutoAssignmentConfigVM = {
      id: this.configId(),
      ...this.form.value,
    } as AutoAssignmentConfigVM;

    this.api.saveAutoAssignConfig(config).subscribe({
      next: (res) => {
        if (res.isSuccess) {
          this.snack.open('Configuration saved', 'OK', { duration: 2000 });
          if (res.result) this.configId.set(res.result.id);
        } else {
          this.snack.open(res.message, 'OK', { duration: 3000 });
        }
      },
    });
  }
}
