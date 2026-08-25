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
import { MatSlideToggleModule } from '@angular/material/slide-toggle';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatCardModule } from '@angular/material/card';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { SettingsService } from '../../core/services/settings.service';
import { TopicsVM } from '../../core/models';

export interface Topic {
  topicId: number;
  name: string;
  description: string;
  isActive: boolean;
  groupId: number;
  groupName: string;
}

@Component({
  selector: 'app-topics',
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
    MatSlideToggleModule,
    MatSnackBarModule,
    MatTooltipModule,
    MatCardModule,
    MatToolbarModule,
    MatProgressSpinnerModule,
  ],
  templateUrl: './topics.html',
  styleUrl: './topics.scss',
})
export class Topics implements OnInit {
  private fb = inject(FormBuilder);
  private snackBar = inject(MatSnackBar);
  private settingsService = inject(SettingsService);

  displayedColumns: string[] = ['name', 'description', 'status', 'actions'];
  dataSource = new MatTableDataSource<Topic>();
  isFormVisible = signal(false);
  editingTopic = signal<Topic | null>(null);
  isLoading = signal(false);
  isSaving = signal(false);
  topicForm!: FormGroup;

  @ViewChild(MatPaginator) paginator!: MatPaginator;
  @ViewChild(MatSort) sort!: MatSort;

  ngOnInit(): void {
    this.initForm();
    this.loadTopics();
  }

  ngAfterViewInit(): void {
    this.dataSource.paginator = this.paginator;
    this.dataSource.sort = this.sort;
  }

  initForm(): void {
    this.topicForm = this.fb.group({
      name: ['', [Validators.required, Validators.minLength(2)]],
      description: [''],
      isActive: [true],
    });
  }

  loadTopics(): void {
    this.isLoading.set(true);
    this.settingsService.getAllTopics().subscribe({
      next: (response) => {
        if (response.isSuccess && response.result) {
          this.dataSource.data = response.result.map((t) => this.mapFromTopicsVM(t));
        } else {
          this.dataSource.data = [];
        }
        this.isLoading.set(false);
      },
      error: () => {
        this.snackBar.open('Failed to load topics', 'Close', { duration: 3000 });
        this.dataSource.data = [];
        this.isLoading.set(false);
      },
    });
  }

  applyFilter(event: Event): void {
    const filterValue = (event.target as HTMLInputElement).value;
    this.dataSource.filter = filterValue.trim().toLowerCase();

    if (this.dataSource.paginator) {
      this.dataSource.paginator.firstPage();
    }
  }

  showAddForm(): void {
    this.editingTopic.set(null);
    this.topicForm.reset({ isActive: true });
    this.isFormVisible.set(true);
  }

  showEditForm(topic: Topic): void {
    this.editingTopic.set(topic);
    this.topicForm.patchValue({
      name: topic.name,
      description: topic.description,
      isActive: topic.isActive,
    });
    this.isFormVisible.set(true);
  }

  cancelForm(): void {
    this.isFormVisible.set(false);
    this.editingTopic.set(null);
    this.topicForm.reset();
  }

  saveTopic(): void {
    if (this.topicForm.invalid) {
      this.topicForm.markAllAsTouched();
      return;
    }

    const formData = this.topicForm.value;
    const editing = this.editingTopic();
    this.isSaving.set(true);

    if (editing) {
      const topicVM = this.mapToTopicsVM(formData, editing.topicId);
      this.settingsService.updateTopic(topicVM).subscribe({
        next: (response) => {
          this.isSaving.set(false);
          if (response.isSuccess) {
            this.snackBar.open('Topic updated successfully', 'Close', { duration: 3000 });
            this.cancelForm();
            this.loadTopics();
          } else {
            this.snackBar.open(response.message || 'Failed to update topic', 'Close', { duration: 3000 });
          }
        },
        error: () => {
          this.isSaving.set(false);
          this.snackBar.open('Failed to update topic', 'Close', { duration: 3000 });
        },
      });
    } else {
      const topicVM = this.mapToTopicsVM(formData, 0);
      this.settingsService.addTopic(topicVM).subscribe({
        next: (response) => {
          this.isSaving.set(false);
          if (response.isSuccess) {
            this.snackBar.open('Topic added successfully', 'Close', { duration: 3000 });
            this.cancelForm();
            this.loadTopics();
          } else {
            this.snackBar.open(response.message || 'Failed to add topic', 'Close', { duration: 3000 });
          }
        },
        error: () => {
          this.isSaving.set(false);
          this.snackBar.open('Failed to add topic', 'Close', { duration: 3000 });
        },
      });
    }
  }

  toggleTopicStatus(topic: Topic): void {
    const newStatus = !topic.isActive;
    this.settingsService.updateTopicStatus(topic.topicId, newStatus).subscribe({
      next: (response) => {
        if (response.isSuccess) {
          const status = newStatus ? 'activated' : 'deactivated';
          this.snackBar.open(`Topic "${topic.name}" ${status}`, 'Close', { duration: 3000 });
          this.loadTopics();
        } else {
          this.snackBar.open(response.message || 'Failed to update status', 'Close', { duration: 3000 });
        }
      },
      error: () => {
        this.snackBar.open('Failed to update topic status', 'Close', { duration: 3000 });
      },
    });
  }

  private mapFromTopicsVM(vm: TopicsVM): Topic {
    return {
      topicId: vm.topicId,
      name: vm.name,
      description: vm.message || '',
      isActive: vm.isActive ?? true,
      groupId: vm.groupId,
      groupName: vm.groupName,
    };
  }

  private mapToTopicsVM(
    formData: { name: string; description: string; isActive: boolean },
    topicId: number
  ): TopicsVM {
    return {
      topicId,
      groupId: 0,
      groupName: '',
      botId: 0,
      name: formData.name,
      message: formData.description || '',
      isGroupAssigned: false,
      topicVisibility: 0,
      customText: '',
      isTriggerBot: false,
      botSchedule: 0,
      isActive: formData.isActive,
      errorCode: 0,
    };
  }
}
