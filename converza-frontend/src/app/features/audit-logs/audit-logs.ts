import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { ApiService } from '../../core/services/api.service';
import { AuditLogVM } from '../../core/models';

@Component({
  selector: 'app-audit-logs',
  standalone: true,
  imports: [
    CommonModule, FormsModule,
    MatCardModule, MatIconModule, MatTableModule, MatButtonModule,
    MatFormFieldModule, MatInputModule, MatSelectModule, MatProgressSpinnerModule,
  ],
  templateUrl: './audit-logs.html',
  styleUrl: './audit-logs.scss',
})
export class AuditLogsComponent implements OnInit {
  private readonly api = inject(ApiService);

  readonly isLoading = signal(true);
  readonly logs = signal<AuditLogVM[]>([]);
  readonly actionTypes = signal<string[]>([]);
  readonly entityTypes = signal<string[]>([]);

  readonly columns = ['createdOn', 'userName', 'action', 'entityType', 'entityId', 'details', 'ipAddress'];

  filterAction = '';
  filterEntity = '';
  pageNo = 1;
  pageSize = 50;

  ngOnInit(): void {
    this.api.getAuditActionTypes().subscribe({ next: (res) => { if (res.isSuccess) this.actionTypes.set(res.result ?? []); } });
    this.api.getAuditEntityTypes().subscribe({ next: (res) => { if (res.isSuccess) this.entityTypes.set(res.result ?? []); } });
    this.loadLogs();
  }

  loadLogs(): void {
    this.isLoading.set(true);
    this.api.getAuditLogs({
      action: this.filterAction || undefined,
      entityType: this.filterEntity || undefined,
      pageNo: this.pageNo,
      pageSize: this.pageSize,
    }).subscribe({
      next: (res) => { if (res.isSuccess) this.logs.set(res.result ?? []); this.isLoading.set(false); },
      error: () => this.isLoading.set(false),
    });
  }

  applyFilter(): void {
    this.pageNo = 1;
    this.loadLogs();
  }

  clearFilter(): void {
    this.filterAction = '';
    this.filterEntity = '';
    this.pageNo = 1;
    this.loadLogs();
  }
}
