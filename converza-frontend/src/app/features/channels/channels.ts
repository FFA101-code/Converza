import { Component, inject, signal, OnInit, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule, ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { MatTableModule, MatTableDataSource } from '@angular/material/table';
import { MatPaginator, MatPaginatorModule } from '@angular/material/paginator';
import { MatSort, MatSortModule } from '@angular/material/sort';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatSlideToggleModule } from '@angular/material/slide-toggle';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatCardModule } from '@angular/material/card';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatChipsModule } from '@angular/material/chips';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { SettingsService } from '../../core/services/settings.service';
import { ChannelGroupVM } from '../../core/models';

export interface Channel {
  id: string;
  name: string;
  source: number;
}

@Component({
  selector: 'app-channels',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    ReactiveFormsModule,
    MatTableModule,
    MatPaginatorModule,
    MatSortModule,
    MatButtonModule,
    MatIconModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatSlideToggleModule,
    MatSnackBarModule,
    MatTooltipModule,
    MatCardModule,
    MatToolbarModule,
    MatChipsModule,
    MatProgressSpinnerModule,
  ],
  templateUrl: './channels.html',
  styleUrl: './channels.scss',
})
export class Channels implements OnInit {
  private fb = inject(FormBuilder);
  private snackBar = inject(MatSnackBar);
  private settingsService = inject(SettingsService);

  displayedColumns: string[] = ['name', 'type', 'actions'];
  dataSource = new MatTableDataSource<Channel>();
  isFormVisible = signal(false);
  isLoading = signal(false);
  isSaving = signal(false);
  editingChannel = signal<Channel | null>(null);
  channelForm!: FormGroup;

  channelTypes = [
    { value: 1, label: 'Web Chat', icon: 'language' },
    { value: 2, label: 'Facebook', icon: 'facebook' },
    { value: 3, label: 'WhatsApp', icon: 'chat' },
    { value: 4, label: 'Email', icon: 'email' },
    { value: 5, label: 'SMS', icon: 'sms' },
  ];

  @ViewChild(MatPaginator) paginator!: MatPaginator;
  @ViewChild(MatSort) sort!: MatSort;

  ngOnInit(): void {
    this.initForm();
    this.loadChannels();
  }

  ngAfterViewInit(): void {
    this.dataSource.paginator = this.paginator;
    this.dataSource.sort = this.sort;
  }

  initForm(): void {
    this.channelForm = this.fb.group({
      name: ['', [Validators.required, Validators.minLength(2)]],
      source: [null, [Validators.required]],
    });
  }

  loadChannels(): void {
    this.isLoading.set(true);
    this.settingsService.getChannels().subscribe({
      next: (response) => {
        if (response.isSuccess && response.result) {
          this.dataSource.data = response.result.map(ch => ({
            id: ch.id,
            name: ch.name,
            source: ch.source,
          }));
        } else {
          this.dataSource.data = [];
        }
        this.isLoading.set(false);
      },
      error: () => {
        this.isLoading.set(false);
        this.snackBar.open('Failed to load channels', 'Close', { duration: 3000 });
        this.dataSource.data = [];
      },
    });
  }

  getChannelIcon(source: number): string {
    return this.channelTypes.find(ct => ct.value === source)?.icon ?? 'message';
  }

  getChannelLabel(source: number): string {
    return this.channelTypes.find(ct => ct.value === source)?.label ?? 'Unknown';
  }

  applyFilter(event: Event): void {
    const filterValue = (event.target as HTMLInputElement).value;
    this.dataSource.filter = filterValue.trim().toLowerCase();

    if (this.dataSource.paginator) {
      this.dataSource.paginator.firstPage();
    }
  }

  showAddForm(): void {
    this.editingChannel.set(null);
    this.channelForm.reset();
    this.isFormVisible.set(true);
  }

  showEditForm(channel: Channel): void {
    this.editingChannel.set(channel);
    this.channelForm.patchValue({ name: channel.name, source: channel.source });
    this.isFormVisible.set(true);
  }

  cancelForm(): void {
    this.isFormVisible.set(false);
    this.editingChannel.set(null);
    this.channelForm.reset();
  }

  saveChannel(): void {
    if (this.channelForm.invalid) {
      this.channelForm.markAllAsTouched();
      return;
    }

    const formData = this.channelForm.value;
    const editing = this.editingChannel();
    this.isSaving.set(true);

    if (editing) {
      const model: ChannelGroupVM = {
        id: editing.id,
        name: formData.name,
        source: formData.source,
      };

      this.settingsService.updateChannel(model).subscribe({
        next: (res) => {
          this.isSaving.set(false);
          if (res.isSuccess) {
            this.snackBar.open('Channel updated successfully', 'Close', { duration: 3000 });
            this.cancelForm();
            this.loadChannels();
          } else {
            this.snackBar.open(res.message || 'Failed to update channel', 'Close', { duration: 3000 });
          }
        },
        error: () => {
          this.isSaving.set(false);
          this.snackBar.open('Failed to update channel', 'Close', { duration: 3000 });
        },
      });
    } else {
      const model: ChannelGroupVM = {
        id: '',
        name: formData.name,
        source: formData.source,
      };

      this.settingsService.saveChannel(model).subscribe({
        next: (res) => {
          this.isSaving.set(false);
          if (res.isSuccess) {
            this.snackBar.open('Channel added successfully', 'Close', { duration: 3000 });
            this.cancelForm();
            this.loadChannels();
          } else {
            this.snackBar.open(res.message || 'Failed to add channel', 'Close', { duration: 3000 });
          }
        },
        error: () => {
          this.isSaving.set(false);
          this.snackBar.open('Failed to add channel', 'Close', { duration: 3000 });
        },
      });
    }
  }
}
