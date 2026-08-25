import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatSlideToggleModule } from '@angular/material/slide-toggle';
import { MatChipsModule } from '@angular/material/chips';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { ApiService } from '../../core/services/api.service';
import { CannedResponseVM, CannedResponseCategoryVM } from '../../core/models';

@Component({
  selector: 'app-canned-responses',
  standalone: true,
  imports: [
    CommonModule, ReactiveFormsModule,
    MatCardModule, MatIconModule, MatTableModule, MatButtonModule,
    MatFormFieldModule, MatInputModule, MatSelectModule, MatSlideToggleModule,
    MatChipsModule, MatSnackBarModule, MatProgressSpinnerModule,
  ],
  templateUrl: './canned-responses.html',
  styleUrl: './canned-responses.scss',
})
export class CannedResponsesComponent implements OnInit {
  private readonly api = inject(ApiService);
  private readonly fb = inject(FormBuilder);
  private readonly snack = inject(MatSnackBar);

  readonly isLoading = signal(true);
  readonly responses = signal<CannedResponseVM[]>([]);
  readonly categories = signal<CannedResponseCategoryVM[]>([]);
  readonly showForm = signal(false);
  readonly showCatForm = signal(false);
  readonly editingId = signal(0);

  readonly columns = ['title', 'shortcut', 'categoryName', 'isPersonal', 'actions'];

  readonly form = this.fb.group({
    title: ['', Validators.required],
    content: ['', Validators.required],
    shortcut: [''],
    categoryId: [null as number | null],
    isPersonal: [false],
  });

  readonly catForm = this.fb.group({ name: ['', Validators.required] });

  ngOnInit(): void { this.loadAll(); }

  loadAll(): void {
    this.api.getCannedResponses().subscribe({ next: (res) => { if (res.isSuccess) this.responses.set(res.result ?? []); this.isLoading.set(false); }, error: () => this.isLoading.set(false) });
    this.api.getCannedCategories().subscribe({ next: (res) => { if (res.isSuccess) this.categories.set(res.result ?? []); } });
  }

  openForm(r?: CannedResponseVM): void {
    this.showForm.set(true);
    this.editingId.set(r?.id ?? 0);
    if (r) { this.form.patchValue({ title: r.title, content: r.content, shortcut: r.shortcut, categoryId: r.categoryId, isPersonal: r.isPersonal }); }
    else { this.form.reset({ title: '', content: '', shortcut: '', categoryId: null, isPersonal: false }); }
  }

  save(): void {
    if (this.form.invalid) return;
    this.api.saveCannedResponse({ ...this.form.value, id: this.editingId() } as Partial<CannedResponseVM>).subscribe({
      next: (res) => { if (res.isSuccess) { this.snack.open('Saved', 'OK', { duration: 2000 }); this.showForm.set(false); this.loadAll(); } },
    });
  }

  deleteResponse(id: number): void {
    this.api.deleteCannedResponse(id).subscribe({
      next: (res) => { if (res.isSuccess) { this.snack.open('Deleted', 'OK', { duration: 2000 }); this.loadAll(); } },
    });
  }

  saveCat(): void {
    if (this.catForm.invalid) return;
    this.api.saveCannedCategory(this.catForm.value as Partial<CannedResponseCategoryVM>).subscribe({
      next: (res) => { if (res.isSuccess) { this.snack.open('Category saved', 'OK', { duration: 2000 }); this.showCatForm.set(false); this.loadAll(); } },
    });
  }
}
