import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule, ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatTabsModule } from '@angular/material/tabs';
import { MatSlideToggleModule } from '@angular/material/slide-toggle';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { ApiService } from '../../core/services/api.service';
import { KnowledgeBaseCategoryVM, KnowledgeBaseArticleVM } from '../../core/models';

@Component({
  selector: 'app-knowledge-base',
  standalone: true,
  imports: [
    CommonModule, FormsModule, ReactiveFormsModule,
    MatCardModule, MatIconModule, MatTableModule, MatButtonModule,
    MatFormFieldModule, MatInputModule, MatSelectModule, MatTabsModule,
    MatSlideToggleModule, MatSnackBarModule, MatProgressSpinnerModule,
  ],
  templateUrl: './knowledge-base.html',
  styleUrl: './knowledge-base.scss',
})
export class KnowledgeBaseComponent implements OnInit {
  private readonly api = inject(ApiService);
  private readonly fb = inject(FormBuilder);
  private readonly snack = inject(MatSnackBar);

  readonly isLoading = signal(true);
  readonly categories = signal<KnowledgeBaseCategoryVM[]>([]);
  readonly articles = signal<KnowledgeBaseArticleVM[]>([]);
  readonly showCatForm = signal(false);
  readonly showArticleForm = signal(false);
  readonly editingCatId = signal(0);
  readonly editingArticleId = signal(0);

  readonly catColumns = ['name', 'description', 'articleCount', 'sortOrder', 'actions'];
  readonly articleColumns = ['title', 'categoryName', 'isPublished', 'viewCount', 'createdOn', 'actions'];

  readonly catForm = this.fb.group({
    name: ['', Validators.required],
    description: [''],
    icon: [''],
    sortOrder: [0],
    isActive: [true],
  });

  readonly articleForm = this.fb.group({
    title: ['', Validators.required],
    categoryId: [0, Validators.required],
    content: ['', Validators.required],
    isPublished: [true],
  });

  ngOnInit(): void {
    this.loadCategories();
    this.loadArticles();
  }

  loadCategories(): void {
    this.api.getKbCategories().subscribe({
      next: (res) => {
        if (res.isSuccess) this.categories.set(res.result ?? []);
        this.isLoading.set(false);
      },
      error: () => this.isLoading.set(false),
    });
  }

  loadArticles(): void {
    this.api.getKbArticles().subscribe({
      next: (res) => {
        if (res.isSuccess) this.articles.set(res.result ?? []);
      },
    });
  }

  openCatForm(cat?: KnowledgeBaseCategoryVM): void {
    this.showCatForm.set(true);
    this.editingCatId.set(cat?.id ?? 0);
    if (cat) {
      this.catForm.patchValue({ name: cat.name, description: cat.description, icon: cat.icon, sortOrder: cat.sortOrder, isActive: cat.isActive });
    } else {
      this.catForm.reset({ name: '', description: '', icon: '', sortOrder: 0, isActive: true });
    }
  }

  saveCat(): void {
    if (this.catForm.invalid) return;
    const data = { ...this.catForm.value, id: this.editingCatId() };
    this.api.saveKbCategory(data as Partial<KnowledgeBaseCategoryVM>).subscribe({
      next: (res) => {
        if (res.isSuccess) {
          this.snack.open('Category saved', 'OK', { duration: 2000 });
          this.showCatForm.set(false);
          this.loadCategories();
        }
      },
    });
  }

  deleteCat(id: number): void {
    this.api.deleteKbCategory(id).subscribe({
      next: (res) => {
        if (res.isSuccess) {
          this.snack.open('Category deleted', 'OK', { duration: 2000 });
          this.loadCategories();
        }
      },
    });
  }

  openArticleForm(article?: KnowledgeBaseArticleVM): void {
    this.showArticleForm.set(true);
    this.editingArticleId.set(article?.id ?? 0);
    if (article) {
      this.articleForm.patchValue({ title: article.title, categoryId: article.categoryId, content: article.content, isPublished: article.isPublished });
    } else {
      this.articleForm.reset({ title: '', categoryId: 0, content: '', isPublished: true });
    }
  }

  saveArticle(): void {
    if (this.articleForm.invalid) return;
    const data = { ...this.articleForm.value, id: this.editingArticleId() };
    this.api.saveKbArticle(data as Partial<KnowledgeBaseArticleVM>).subscribe({
      next: (res) => {
        if (res.isSuccess) {
          this.snack.open('Article saved', 'OK', { duration: 2000 });
          this.showArticleForm.set(false);
          this.loadArticles();
        }
      },
    });
  }

  deleteArticle(id: number): void {
    this.api.deleteKbArticle(id).subscribe({
      next: (res) => {
        if (res.isSuccess) {
          this.snack.open('Article deleted', 'OK', { duration: 2000 });
          this.loadArticles();
        }
      },
    });
  }
}
