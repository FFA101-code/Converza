import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { ApiService } from '../../core/services/api.service';
import { ConversationTagVM } from '../../core/models';

@Component({
  selector: 'app-conversation-tags',
  standalone: true,
  imports: [
    CommonModule, ReactiveFormsModule,
    MatCardModule, MatIconModule, MatButtonModule,
    MatFormFieldModule, MatInputModule, MatSnackBarModule, MatProgressSpinnerModule,
  ],
  templateUrl: './conversation-tags.html',
  styleUrl: './conversation-tags.scss',
})
export class ConversationTagsComponent implements OnInit {
  private readonly api = inject(ApiService);
  private readonly fb = inject(FormBuilder);
  private readonly snack = inject(MatSnackBar);

  readonly isLoading = signal(true);
  readonly tags = signal<ConversationTagVM[]>([]);
  readonly showForm = signal(false);
  readonly editingId = signal(0);

  readonly presetColors = ['#ef5350', '#ab47bc', '#5c6bc0', '#29b6f6', '#26a69a', '#66bb6a', '#ffa726', '#8d6e63', '#78909c', '#ec407a'];

  readonly form = this.fb.group({
    name: ['', Validators.required],
    color: ['#5c6bc0', Validators.required],
  });

  ngOnInit(): void { this.loadTags(); }

  loadTags(): void {
    this.api.getConversationTags().subscribe({
      next: (res) => { if (res.isSuccess) this.tags.set(res.result ?? []); this.isLoading.set(false); },
      error: () => this.isLoading.set(false),
    });
  }

  openForm(tag?: ConversationTagVM): void {
    this.showForm.set(true);
    this.editingId.set(tag?.id ?? 0);
    if (tag) { this.form.patchValue({ name: tag.name, color: tag.color }); }
    else { this.form.reset({ name: '', color: '#5c6bc0' }); }
  }

  selectColor(color: string): void { this.form.patchValue({ color }); }

  save(): void {
    if (this.form.invalid) return;
    this.api.saveConversationTag({ ...this.form.value, id: this.editingId() } as Partial<ConversationTagVM>).subscribe({
      next: (res) => { if (res.isSuccess) { this.snack.open('Tag saved', 'OK', { duration: 2000 }); this.showForm.set(false); this.loadTags(); } },
    });
  }

  deleteTag(id: number): void {
    this.api.deleteConversationTag(id).subscribe({
      next: (res) => { if (res.isSuccess) { this.snack.open('Tag deleted', 'OK', { duration: 2000 }); this.loadTags(); } },
    });
  }
}
