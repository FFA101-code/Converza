import { Component, inject, signal, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule, ReactiveFormsModule, FormBuilder, FormGroup, FormArray } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSlideToggleModule } from '@angular/material/slide-toggle';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatCardModule } from '@angular/material/card';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatDividerModule } from '@angular/material/divider';
import { MatSelectModule } from '@angular/material/select';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';

import { SettingsService } from '../../core/services/settings.service';
import { BusinessVM, BusinessDay, BusinessHour } from '../../core/models';

export interface DaySchedule {
  day: string;
  isEnabled: boolean;
  openTime: string;
  closeTime: string;
}

export interface BusinessHoursConfig {
  schedule: DaySchedule[];
  onlineMessage: string;
  offlineMessage: string;
  timezone: string;
}

const DAYS_OF_WEEK = ['Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday', 'Saturday', 'Sunday'];

const TIME_OPTIONS: string[] = [];

// Generate time options in 30-minute intervals
for (let h = 0; h < 24; h++) {
  for (let m = 0; m < 60; m += 30) {
    const hour = h.toString().padStart(2, '0');
    const minute = m.toString().padStart(2, '0');
    TIME_OPTIONS.push(`${hour}:${minute}`);
  }
}

function timeStringToMinutes(time: string): number {
  const [h, m] = time.split(':').map(Number);
  return h * 60 + m;
}

function minutesToTimeString(minutes: number): string {
  const h = Math.floor(minutes / 60) % 24;
  const m = minutes % 60;
  return `${h.toString().padStart(2, '0')}:${m.toString().padStart(2, '0')}`;
}

@Component({
  selector: 'app-business-hours',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    ReactiveFormsModule,
    MatButtonModule,
    MatIconModule,
    MatFormFieldModule,
    MatInputModule,
    MatSlideToggleModule,
    MatSnackBarModule,
    MatCardModule,
    MatToolbarModule,
    MatDividerModule,
    MatSelectModule,
    MatProgressSpinnerModule,
  ],
  templateUrl: './business-hours.html',
  styleUrl: './business-hours.scss',
})
export class BusinessHours implements OnInit {
  private fb = inject(FormBuilder);
  private snackBar = inject(MatSnackBar);
  private settingsService = inject(SettingsService);

  businessHoursForm!: FormGroup;
  timeOptions = TIME_OPTIONS;
  isSaving = signal(false);
  isLoading = signal(false);

  private existingBusinessId: number | null = null;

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
    this.loadBusinessHours();
  }

  initForm(): void {
    this.businessHoursForm = this.fb.group({
      schedule: this.fb.array(
        DAYS_OF_WEEK.map(day =>
          this.fb.group({
            day: [day],
            isEnabled: [day !== 'Saturday' && day !== 'Sunday'],
            openTime: ['09:00'],
            closeTime: ['17:00'],
          })
        )
      ),
      onlineMessage: ['We are currently online. How can we help you?'],
      offlineMessage: ['We are currently offline. Please leave a message and we will get back to you.'],
      timezone: ['UTC'],
    });
  }

  get scheduleControls(): FormArray {
    return this.businessHoursForm.get('schedule') as FormArray;
  }

  getDayGroup(index: number): FormGroup {
    return this.scheduleControls.at(index) as FormGroup;
  }

  loadBusinessHours(): void {
    this.isLoading.set(true);
    this.settingsService.getAllBusinessHours().subscribe({
      next: (response) => {
        if (response.isSuccess && response.result && response.result.length > 0) {
          const bh = response.result[0];
          this.existingBusinessId = bh.businessId;

          this.businessHoursForm.patchValue({
            onlineMessage: bh.onlineMessage || '',
            offlineMessage: bh.offlineMessage || '',
          });

          if (bh.businessDays && bh.businessDays.length > 0) {
            bh.businessDays.forEach((day: BusinessDay) => {
              if (day.day_index >= 0 && day.day_index < 7) {
                const group = this.getDayGroup(day.day_index);
                const hours: BusinessHour = day.businessHours?.[0] || { start_time: null, end_time: null };
                group.patchValue({
                  isEnabled: day.is_active,
                  openTime: hours.start_time != null ? minutesToTimeString(hours.start_time) : '09:00',
                  closeTime: hours.end_time != null ? minutesToTimeString(hours.end_time) : '17:00',
                });
              }
            });
          }
        }
        this.isLoading.set(false);
      },
      error: () => {
        this.snackBar.open('Failed to load business hours', 'Close', { duration: 3000 });
        this.isLoading.set(false);
      },
    });
  }

  save(): void {
    this.isSaving.set(true);
    const formData = this.businessHoursForm.value;

    const businessVM: BusinessVM = {
      businessId: this.existingBusinessId ?? 0,
      name: 'Business Hours',
      description: '',
      onlineMessage: formData.onlineMessage,
      offlineMessage: formData.offlineMessage,
      is_active: true,
      businessDays: formData.schedule.map((day: DaySchedule, index: number) => ({
        day_index: index,
        is_active: day.isEnabled,
        businessHours: [
          {
            start_time: day.isEnabled ? timeStringToMinutes(day.openTime) : null,
            end_time: day.isEnabled ? timeStringToMinutes(day.closeTime) : null,
          },
        ],
      })),
    };

    const request$ = this.existingBusinessId
      ? this.settingsService.updateBusinessHours(businessVM)
      : this.settingsService.addBusinessHours(businessVM);

    request$.subscribe({
      next: (response) => {
        this.isSaving.set(false);
        if (response.isSuccess) {
          this.snackBar.open('Business hours saved successfully', 'Close', { duration: 3000 });
          this.loadBusinessHours();
        } else {
          this.snackBar.open(response.message || 'Failed to save', 'Close', { duration: 3000 });
        }
      },
      error: () => {
        this.isSaving.set(false);
        this.snackBar.open('Failed to save business hours', 'Close', { duration: 3000 });
      },
    });
  }

  copyToAllDays(sourceIndex: number): void {
    const source = this.getDayGroup(sourceIndex);
    const openTime = source.get('openTime')?.value;
    const closeTime = source.get('closeTime')?.value;

    for (let i = 0; i < this.scheduleControls.length; i++) {
      if (i !== sourceIndex) {
        const group = this.getDayGroup(i);
        group.patchValue({ openTime, closeTime });
      }
    }
    this.snackBar.open('Times copied to all days', 'Close', { duration: 2000 });
  }
}
