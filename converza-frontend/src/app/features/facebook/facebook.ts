import { Component, inject, signal, OnInit, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatTableModule, MatTableDataSource } from '@angular/material/table';
import { MatPaginator, MatPaginatorModule } from '@angular/material/paginator';
import { MatSort, MatSortModule } from '@angular/material/sort';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatSlideToggleModule } from '@angular/material/slide-toggle';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatCardModule } from '@angular/material/card';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatChipsModule } from '@angular/material/chips';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { SettingsService } from '../../core/services/settings.service';
import { FbPageVM } from '../../core/models';

export interface FacebookPage {
  id: number;
  pageId: string;
  pageName: string;
  isActive: boolean;
  connectedAt: string;
}

@Component({
  selector: 'app-facebook',
  standalone: true,
  imports: [
    CommonModule,
    MatTableModule,
    MatPaginatorModule,
    MatSortModule,
    MatButtonModule,
    MatIconModule,
    MatSlideToggleModule,
    MatSnackBarModule,
    MatTooltipModule,
    MatCardModule,
    MatToolbarModule,
    MatChipsModule,
    MatProgressSpinnerModule,
  ],
  templateUrl: './facebook.html',
  styleUrl: './facebook.scss',
})
export class Facebook implements OnInit {
  private snackBar = inject(MatSnackBar);
  private settingsService = inject(SettingsService);

  displayedColumns: string[] = ['pageName', 'pageId', 'status', 'connectedAt', 'actions'];
  dataSource = new MatTableDataSource<FacebookPage>();
  isLoading = signal(false);
  isConnecting = signal(false);

  @ViewChild(MatPaginator) paginator!: MatPaginator;
  @ViewChild(MatSort) sort!: MatSort;

  ngOnInit(): void {
    this.loadPages();
  }

  ngAfterViewInit(): void {
    this.dataSource.paginator = this.paginator;
    this.dataSource.sort = this.sort;
  }

  loadPages(): void {
    this.isLoading.set(true);
    this.settingsService.getAllPages().subscribe({
      next: (response) => {
        if (response.isSuccess && response.result) {
          this.dataSource.data = response.result.map(p => this.mapFromFbPageVM(p));
        } else {
          this.dataSource.data = [];
        }
        this.isLoading.set(false);
      },
      error: () => {
        this.isLoading.set(false);
        this.snackBar.open('Failed to load Facebook pages', 'Close', { duration: 3000 });
        this.dataSource.data = [];
      },
    });
  }

  private mapFromFbPageVM(vm: FbPageVM): FacebookPage {
    return {
      id: vm.id,
      pageId: vm.pageId,
      pageName: vm.pageName,
      isActive: vm.isActive ?? false,
      connectedAt: vm.createdOn || '',
    };
  }

  connectFacebook(): void {
    this.isConnecting.set(true);
    // Facebook OAuth flow would be triggered here
    // For now, show a message since this requires Facebook App configuration
    this.snackBar.open('Facebook connection requires Facebook App configuration', 'Close', { duration: 3000 });
    this.isConnecting.set(false);
  }

  togglePageStatus(page: FacebookPage): void {
    const newStatus = !page.isActive;
    this.settingsService.updateFacebookPageStatus(page.id, newStatus).subscribe({
      next: (response) => {
        if (response.isSuccess) {
          const status = newStatus ? 'activated' : 'deactivated';
          this.snackBar.open(`Page "${page.pageName}" ${status}`, 'Close', { duration: 3000 });
          this.loadPages();
        } else {
          this.snackBar.open(response.message || 'Failed to update page status', 'Close', { duration: 3000 });
        }
      },
      error: () => {
        this.snackBar.open('Failed to update page status', 'Close', { duration: 3000 });
      },
    });
  }

  deletePage(page: FacebookPage): void {
    if (confirm(`Are you sure you want to disconnect "${page.pageName}"?`)) {
      this.isLoading.set(true);
      this.settingsService.deleteFacebookPage(page.id).subscribe({
        next: (response) => {
          this.isLoading.set(false);
          if (response.isSuccess) {
            this.snackBar.open(`Page "${page.pageName}" disconnected`, 'Close', { duration: 3000 });
            this.loadPages();
          } else {
            this.snackBar.open(response.message || 'Failed to disconnect page', 'Close', { duration: 3000 });
          }
        },
        error: () => {
          this.isLoading.set(false);
          this.snackBar.open('Failed to disconnect page', 'Close', { duration: 3000 });
        },
      });
    }
  }
}
