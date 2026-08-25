import { Component, inject, signal, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule, ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatTableModule } from '@angular/material/table';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatDividerModule } from '@angular/material/divider';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatListModule } from '@angular/material/list';
import { CustomerService } from '../../core/services/customer.service';
import { CustomerVM, ConversationVM } from '../../core/models';

@Component({
  selector: 'app-customers',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    ReactiveFormsModule,
    MatCardModule,
    MatIconModule,
    MatButtonModule,
    MatFormFieldModule,
    MatInputModule,
    MatTableModule,
    MatSnackBarModule,
    MatToolbarModule,
    MatDividerModule,
    MatProgressSpinnerModule,
    MatTooltipModule,
    MatListModule,
  ],
  template: `
    <div class="customers-container">
      <mat-toolbar class="page-header">
        <h1>Customers</h1>
      </mat-toolbar>

      <!-- Search Bar -->
      <mat-card class="search-card">
        <mat-card-content>
          <div class="search-row">
            <mat-form-field appearance="outline" class="search-field">
              <mat-label>Search by name or email</mat-label>
              <mat-icon matPrefix>search</mat-icon>
              <input
                matInput
                [(ngModel)]="searchQuery"
                placeholder="Enter customer name or email..."
                (keyup.enter)="searchCustomer()"
              />
            </mat-form-field>
            <button
              mat-raised-button
              color="primary"
              (click)="searchCustomer()"
              [disabled]="isSearching() || !searchQuery.trim()"
            >
              @if (isSearching()) {
                <mat-spinner diameter="20" />
              } @else {
                <mat-icon>search</mat-icon>
              }
              Search
            </button>
          </div>
        </mat-card-content>
      </mat-card>

      @if (isSearching()) {
        <div class="loading-container">
          <mat-spinner diameter="40" />
          <p>Searching customers...</p>
        </div>
      }

      @if (hasSearched() && !selectedCustomer() && !isSearching()) {
        <mat-card class="placeholder-card">
          <mat-card-content>
            <mat-icon class="placeholder-icon">person_search</mat-icon>
            <h2>No customer found</h2>
            <p>Try searching with a different name or email address.</p>
          </mat-card-content>
        </mat-card>
      }

      @if (selectedCustomer(); as customer) {
        <div class="customer-content">
          <mat-card class="customer-card">
            <mat-card-header>
              <mat-icon mat-card-avatar class="customer-avatar-icon">person</mat-icon>
              <mat-card-title>{{ customer.fullName || 'Unknown' }}</mat-card-title>
              <mat-card-subtitle>Customer ID: {{ customer.id }}</mat-card-subtitle>
            </mat-card-header>
            <mat-card-content>
              <div class="info-grid">
                <div class="info-item">
                  <mat-icon>email</mat-icon>
                  <div>
                    <label>Email</label>
                    <span>{{ customer.emailAddress || 'N/A' }}</span>
                  </div>
                </div>
                <div class="info-item">
                  <mat-icon>phone</mat-icon>
                  <div>
                    <label>Phone</label>
                    <span>{{ customer.contactNo || 'N/A' }}</span>
                  </div>
                </div>
                <div class="info-item">
                  <mat-icon>badge</mat-icon>
                  <div>
                    <label>CNIC</label>
                    <span>{{ customer.cnic || 'N/A' }}</span>
                  </div>
                </div>
                <div class="info-item">
                  <mat-icon>language</mat-icon>
                  <div>
                    <label>IP Address</label>
                    <span>{{ customer.ipAddress || 'N/A' }}</span>
                  </div>
                </div>
                <div class="info-item">
                  <mat-icon>calendar_today</mat-icon>
                  <div>
                    <label>Created</label>
                    <span>{{ customer.createdDate || 'N/A' }}</span>
                  </div>
                </div>
              </div>
            </mat-card-content>
            <mat-card-actions>
              <button mat-button color="primary" (click)="showEditForm()">
                <mat-icon>edit</mat-icon>
                Edit Customer
              </button>
              <button mat-button (click)="loadPreviousChats()">
                <mat-icon>chat</mat-icon>
                View Chat History
              </button>
            </mat-card-actions>
          </mat-card>

          @if (isEditing()) {
            <mat-card class="edit-card">
              <mat-card-header>
                <mat-card-title>Edit Customer Info</mat-card-title>
              </mat-card-header>
              <mat-card-content>
                <form [formGroup]="editForm" (ngSubmit)="saveCustomer()" class="edit-form">
                  <mat-form-field appearance="outline">
                    <mat-label>Full Name</mat-label>
                    <input matInput formControlName="fullName" placeholder="Enter full name" />
                    @if (editForm.get('fullName')?.hasError('required') && editForm.get('fullName')?.touched) {
                      <mat-error>Full name is required</mat-error>
                    }
                  </mat-form-field>

                  <mat-form-field appearance="outline">
                    <mat-label>Email Address</mat-label>
                    <input matInput formControlName="emailAddress" placeholder="Enter email" type="email" />
                  </mat-form-field>

                  <mat-form-field appearance="outline">
                    <mat-label>Phone Number</mat-label>
                    <input matInput formControlName="contactNo" placeholder="Enter phone number" />
                  </mat-form-field>

                  <div class="form-actions">
                    <button mat-button type="button" (click)="cancelEdit()">Cancel</button>
                    <button
                      mat-raised-button
                      color="primary"
                      type="submit"
                      [disabled]="isSaving() || editForm.invalid"
                    >
                      @if (isSaving()) {
                        <mat-spinner diameter="20" />
                      }
                      Save Changes
                    </button>
                  </div>
                </form>
              </mat-card-content>
            </mat-card>
          }

          @if (showChatHistory()) {
            <mat-card class="chat-history-card">
              <mat-card-header>
                <mat-card-title>Previous Chat History</mat-card-title>
              </mat-card-header>
              <mat-card-content>
                @if (isLoadingChats()) {
                  <div class="loading-container">
                    <mat-spinner diameter="32" />
                    <p>Loading chat history...</p>
                  </div>
                } @else if (previousChats().length === 0) {
                  <div class="empty-state">
                    <mat-icon>chat_bubble_outline</mat-icon>
                    <p>No previous chat history found.</p>
                  </div>
                } @else {
                  <mat-list>
                    @for (chat of previousChats(); track chat.conversationUid) {
                      <mat-list-item class="chat-item">
                        <mat-icon matListItemIcon>chat</mat-icon>
                        <div matListItemTitle class="chat-title">
                          {{ chat.conversationUid }}
                          <span class="chat-timestamp">{{ chat.timestamp }}</span>
                        </div>
                        <div matListItemLine class="chat-content">{{ chat.content }}</div>
                      </mat-list-item>
                      <mat-divider />
                    }
                  </mat-list>
                }
              </mat-card-content>
            </mat-card>
          }
        </div>
      }

      @if (!hasSearched() && !isSearching()) {
        <mat-card class="placeholder-card">
          <mat-card-content>
            <mat-icon class="placeholder-icon">people</mat-icon>
            <h2>Customer Management</h2>
            <p>Search for a customer by name or email to view and manage their information.</p>
          </mat-card-content>
        </mat-card>
      }
    </div>
  `,
  styles: [
    `
      .customers-container { padding: 32px; max-width: 1200px; margin: 0 auto; }
      .page-header { background: transparent; padding: 0 0 24px;
        h1 { font-size: 28px; font-weight: 700; color: #1e293b; margin: 0; }
      }
      .search-card { margin-bottom: 24px; border-radius: 12px; }
      .search-row { display: flex; align-items: center; gap: 16px; }
      .search-field { flex: 1; }
      .loading-container { display: flex; flex-direction: column; align-items: center; padding: 48px; gap: 16px;
        p { color: #64748b; font-size: 14px; }
      }
      .placeholder-card { text-align: center; padding: 64px 32px; border-radius: 16px; }
      .placeholder-icon { font-size: 64px; width: 64px; height: 64px; color: #94a3b8; margin-bottom: 16px; }
      .placeholder-card h2 { color: #1e293b; margin: 0 0 8px; }
      .placeholder-card p { color: #94a3b8; }
      .customer-content { display: flex; flex-direction: column; gap: 24px; }
      .customer-card { border-radius: 12px; }
      .customer-avatar-icon { font-size: 40px; width: 40px; height: 40px; color: #1976d2; background: #e3f2fd; border-radius: 50%; display: flex; align-items: center; justify-content: center; }
      .info-grid { display: grid; grid-template-columns: repeat(auto-fill, minmax(250px, 1fr)); gap: 16px; margin-top: 16px; }
      .info-item { display: flex; align-items: flex-start; gap: 12px;
        mat-icon { color: #64748b; margin-top: 2px; }
        label { display: block; font-size: 12px; color: #94a3b8; text-transform: uppercase; letter-spacing: 0.5px; margin-bottom: 2px; }
        span { font-size: 14px; color: #1e293b; }
      }
      .edit-card { border-radius: 12px; }
      .edit-form { display: flex; flex-direction: column; gap: 8px; max-width: 500px; margin-top: 16px; }
      .form-actions { display: flex; gap: 12px; justify-content: flex-end; margin-top: 8px; }
      .chat-history-card { border-radius: 12px; }
      .chat-title { display: flex; align-items: center; gap: 12px; font-weight: 500; }
      .chat-timestamp { font-size: 12px; color: #94a3b8; font-weight: 400; }
      .chat-content { color: #64748b; font-size: 13px; white-space: nowrap; overflow: hidden; text-overflow: ellipsis; }
      .empty-state { text-align: center; padding: 32px;
        mat-icon { font-size: 48px; width: 48px; height: 48px; color: #cbd5e1; }
        p { color: #94a3b8; margin-top: 8px; }
      }
    `,
  ],
})
export class CustomersComponent implements OnInit {
  private fb = inject(FormBuilder);
  private snackBar = inject(MatSnackBar);
  private customerService = inject(CustomerService);

  searchQuery = '';
  editForm!: FormGroup;

  selectedCustomer = signal<CustomerVM | null>(null);
  previousChats = signal<ConversationVM[]>([]);
  isSearching = signal(false);
  isEditing = signal(false);
  isSaving = signal(false);
  isLoadingChats = signal(false);
  showChatHistory = signal(false);
  hasSearched = signal(false);

  ngOnInit(): void {
    this.initEditForm();
  }

  initEditForm(): void {
    this.editForm = this.fb.group({
      fullName: ['', [Validators.required, Validators.minLength(2)]],
      emailAddress: ['', [Validators.email]],
      contactNo: [''],
    });
  }

  searchCustomer(): void {
    const query = this.searchQuery.trim();
    if (!query) return;

    this.isSearching.set(true);
    this.hasSearched.set(true);
    this.selectedCustomer.set(null);
    this.previousChats.set([]);
    this.showChatHistory.set(false);
    this.isEditing.set(false);

    this.customerService.getClientInfo(query).subscribe({
      next: (response) => {
        this.isSearching.set(false);
        if (response.isSuccess && response.result) {
          this.selectedCustomer.set(response.result);
        } else {
          this.selectedCustomer.set(null);
        }
      },
      error: () => {
        this.isSearching.set(false);
        this.snackBar.open('Failed to search customers', 'Close', { duration: 3000 });
      },
    });
  }

  showEditForm(): void {
    const customer = this.selectedCustomer();
    if (!customer) return;

    this.editForm.patchValue({
      fullName: customer.fullName || '',
      emailAddress: customer.emailAddress || '',
      contactNo: customer.contactNo || '',
    });
    this.isEditing.set(true);
  }

  cancelEdit(): void {
    this.isEditing.set(false);
    this.editForm.reset();
  }

  saveCustomer(): void {
    if (this.editForm.invalid) {
      this.editForm.markAllAsTouched();
      return;
    }

    const customer = this.selectedCustomer();
    if (!customer) return;

    this.isSaving.set(true);
    const formData = this.editForm.value;

    const updatedCustomer: CustomerVM = {
      ...customer,
      fullName: formData.fullName,
      emailAddress: formData.emailAddress || '',
      contactNo: formData.contactNo || '',
    };

    this.customerService.updateClientInfo(updatedCustomer).subscribe({
      next: (response) => {
        this.isSaving.set(false);
        if (response.isSuccess) {
          this.snackBar.open('Customer updated successfully', 'Close', { duration: 3000 });
          this.selectedCustomer.set(response.result || updatedCustomer);
          this.isEditing.set(false);
        } else {
          this.snackBar.open(response.message || 'Failed to update customer', 'Close', { duration: 3000 });
        }
      },
      error: () => {
        this.isSaving.set(false);
        this.snackBar.open('Failed to update customer', 'Close', { duration: 3000 });
      },
    });
  }

  loadPreviousChats(): void {
    const customer = this.selectedCustomer();
    if (!customer) return;

    this.showChatHistory.set(true);
    this.isLoadingChats.set(true);

    this.customerService.getPreviousChat(customer.id).subscribe({
      next: (response) => {
        this.isLoadingChats.set(false);
        if (response.isSuccess && response.result) {
          this.previousChats.set(response.result);
        } else {
          this.previousChats.set([]);
        }
      },
      error: () => {
        this.isLoadingChats.set(false);
        this.snackBar.open('Failed to load chat history', 'Close', { duration: 3000 });
        this.previousChats.set([]);
      },
    });
  }
}
