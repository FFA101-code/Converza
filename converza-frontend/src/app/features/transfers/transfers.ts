import { Component, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { ApiService } from '../../core/services/api.service';
import { TransferHistoryVM } from '../../core/models';

@Component({
  selector: 'app-transfers',
  standalone: true,
  imports: [
    CommonModule, FormsModule,
    MatCardModule, MatIconModule, MatTableModule, MatButtonModule,
    MatFormFieldModule, MatInputModule, MatProgressSpinnerModule,
  ],
  templateUrl: './transfers.html',
  styleUrl: './transfers.scss',
})
export class TransfersComponent {
  private readonly api = inject(ApiService);

  readonly isLoading = signal(false);
  readonly transfers = signal<TransferHistoryVM[]>([]);
  readonly searched = signal(false);

  readonly columns = ['conversationId', 'fromAgentName', 'toAgentName', 'toGroupName', 'note', 'transferredOn'];

  searchId = '';

  search(): void {
    const id = parseInt(this.searchId, 10);
    if (!id || isNaN(id)) return;

    this.isLoading.set(true);
    this.searched.set(true);
    this.api.getTransferHistory(id).subscribe({
      next: (res) => {
        if (res.isSuccess) this.transfers.set(res.result ?? []);
        this.isLoading.set(false);
      },
      error: () => this.isLoading.set(false),
    });
  }
}
