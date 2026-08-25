import { Component, inject, signal, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule, ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatCardModule } from '@angular/material/card';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatDividerModule } from '@angular/material/divider';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { SettingsService } from '../../core/services/settings.service';
import { OrganizationVM } from '../../core/models';

export interface OrganizationSettings {
  name: string;
  email: string;
  phone: string;
  address: string;
  timezone: string;
  primaryColor: string;
  logoUrl: string;
  chatResolvedMessage: string;
}

@Component({
  selector: 'app-organization',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    ReactiveFormsModule,
    MatButtonModule,
    MatIconModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatSnackBarModule,
    MatCardModule,
    MatToolbarModule,
    MatDividerModule,
    MatProgressSpinnerModule,
  ],
  templateUrl: './organization.html',
  styleUrl: './organization.scss',
})
export class Organization implements OnInit {
  private fb = inject(FormBuilder);
  private snackBar = inject(MatSnackBar);
  private settingsService = inject(SettingsService);

  orgForm!: FormGroup;
  isSaving = signal(false);
  isLoading = signal(false);
  logoPreview = signal<string | null>(null);

  private orgId = 0;

  timezones = [
    'UTC',
    'America/New_York',
    'America/Chicago',
    'America/Denver',
    'America/Los_Angeles',
    'Europe/London',
    'Europe/Paris',
    'Europe/Berlin',
    'Asia/Tokyo',
    'Asia/Shanghai',
    'Asia/Dubai',
    'Asia/Karachi',
    'Asia/Kolkata',
    'Australia/Sydney',
    'Pacific/Auckland',
  ];

  ngOnInit(): void {
    this.initForm();
    this.loadOrganization();
  }

  initForm(): void {
    this.orgForm = this.fb.group({
      name: ['', [Validators.required, Validators.minLength(2)]],
      email: ['', [Validators.required, Validators.email]],
      phone: [''],
      address: [''],
      timezone: ['UTC', [Validators.required]],
      primaryColor: ['#1976d2'],
      logoUrl: [''],
      chatResolvedMessage: ['This conversation has been resolved. Thank you for contacting us.'],
    });
  }

  loadOrganization(): void {
    this.isLoading.set(true);
    this.settingsService.getOrganization().subscribe({
      next: (response) => {
        if (response.isSuccess && response.result) {
          const org = response.result;
          this.orgId = org.id;
          this.orgForm.patchValue({
            name: org.orgName || '',
            email: org.email || '',
            phone: org.phone || '',
            address: org.address || '',
            timezone: org.timezone || 'UTC',
            primaryColor: org.orgcolor || '#1976d2',
            logoUrl: org.logo || '',
            chatResolvedMessage: org.chatResolvedMessage || '',
          });
          if (org.logo) {
            this.logoPreview.set(org.logo);
          }
        }
        this.isLoading.set(false);
      },
      error: () => {
        this.snackBar.open('Failed to load organization settings', 'Close', { duration: 3000 });
        this.isLoading.set(false);
      },
    });
  }

  onLogoSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (input.files && input.files.length > 0) {
      const file = input.files[0];

      if (!file.type.startsWith('image/')) {
        this.snackBar.open('Please select an image file', 'Close', { duration: 3000 });
        return;
      }

      if (file.size > 2 * 1024 * 1024) {
        this.snackBar.open('Logo file must be less than 2MB', 'Close', { duration: 3000 });
        return;
      }

      const reader = new FileReader();
      reader.onload = () => {
        this.logoPreview.set(reader.result as string);
      };
      reader.readAsDataURL(file);
    }
  }

  removeLogo(): void {
    this.logoPreview.set(null);
    this.orgForm.patchValue({ logoUrl: '' });
  }

  save(): void {
    if (this.orgForm.invalid) {
      this.orgForm.markAllAsTouched();
      return;
    }

    this.isSaving.set(true);
    const formData = this.orgForm.value;

    const model: OrganizationVM = {
      id: this.orgId,
      orgName: formData.name,
      email: formData.email,
      phone: formData.phone || '',
      address: formData.address || '',
      displayname: formData.name,
      timezone: formData.timezone,
      orgcolor: formData.primaryColor,
      logo: formData.logoUrl || '',
      chatResolvedMessage: formData.chatResolvedMessage || '',
      errorCode: 0,
    };

    this.settingsService.updateOrganization(model).subscribe({
      next: (response) => {
        this.isSaving.set(false);
        if (response.isSuccess) {
          this.snackBar.open('Organization settings saved successfully', 'Close', { duration: 3000 });
          if (response.result) {
            this.orgId = response.result.id;
          }
        } else {
          this.snackBar.open(response.message || 'Failed to save settings', 'Close', { duration: 3000 });
        }
      },
      error: () => {
        this.isSaving.set(false);
        this.snackBar.open('Failed to save organization settings', 'Close', { duration: 3000 });
      },
    });
  }
}
