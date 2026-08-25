import { Component, inject, signal, OnInit, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule, ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { MatTableModule, MatTableDataSource } from '@angular/material/table';
import { MatPaginator, MatPaginatorModule } from '@angular/material/paginator';
import { MatSort, MatSortModule } from '@angular/material/sort';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatDialogModule, MatDialog } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatChipsModule } from '@angular/material/chips';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatCardModule } from '@angular/material/card';
import { MatToolbarModule } from '@angular/material/toolbar';
import { forkJoin } from 'rxjs';
import { UserService } from '../../core/services/user.service';
import { SettingsService } from '../../core/services/settings.service';
import { UserMasterVM, UserRoleVM } from '../../core/models';

export interface User {
  uid: string;
  name: string;
  email: string;
  contact: string;
  role: string;
  status: 'active' | 'inactive';
}

@Component({
  selector: 'app-users',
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
    MatDialogModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatChipsModule,
    MatSnackBarModule,
    MatTooltipModule,
    MatCardModule,
    MatToolbarModule,
  ],
  templateUrl: './users.html',
  styleUrl: './users.scss',
})
export class Users implements OnInit {
  private fb = inject(FormBuilder);
  private snackBar = inject(MatSnackBar);
  private userService = inject(UserService);
  private settingsService = inject(SettingsService);

  displayedColumns: string[] = ['name', 'email', 'contact', 'role', 'status', 'actions'];
  dataSource = new MatTableDataSource<User>();
  isFormVisible = signal(false);
  isLoading = signal(false);
  editingUser = signal<User | null>(null);
  userForm!: FormGroup;

  roles: string[] = [];
  private rolesMap: UserRoleVM[] = [];
  private usersRaw: UserMasterVM[] = [];

  @ViewChild(MatPaginator) paginator!: MatPaginator;
  @ViewChild(MatSort) sort!: MatSort;

  ngOnInit(): void {
    this.initForm();
    this.loadUsers();
  }

  ngAfterViewInit(): void {
    this.dataSource.paginator = this.paginator;
    this.dataSource.sort = this.sort;
  }

  initForm(): void {
    this.userForm = this.fb.group({
      name: ['', [Validators.required, Validators.minLength(2)]],
      email: ['', [Validators.required, Validators.email]],
      contact: ['', [Validators.required]],
      role: ['', [Validators.required]],
      status: ['active', [Validators.required]],
    });
  }

  loadUsers(): void {
    this.isLoading.set(true);

    forkJoin({
      users: this.userService.getAllUser(),
      roles: this.settingsService.getAllRoles(),
    }).subscribe({
      next: ({ users: usersRes, roles: rolesRes }) => {
        if (rolesRes.isSuccess && rolesRes.result) {
          this.rolesMap = rolesRes.result;
          this.roles = this.rolesMap.map(r => r.role);
        }

        if (usersRes.isSuccess && usersRes.result) {
          this.usersRaw = usersRes.result;
          this.dataSource.data = this.usersRaw.map(u => this.mapUserMasterToUser(u));
        }

        this.isLoading.set(false);
      },
      error: () => {
        this.isLoading.set(false);
        this.snackBar.open('Failed to load users', 'Close', { duration: 3000 });
      },
    });
  }

  private mapUserMasterToUser(u: UserMasterVM): User {
    return {
      uid: u.userId.toString(),
      name: `${u.firstName} ${u.lastName}`.trim(),
      email: u.contactEmail,
      contact: u.contactNo,
      role: this.roles.length > 0 ? this.roles[0] : '',
      status: u.isActive ? 'active' : 'inactive',
    };
  }

  applyFilter(event: Event): void {
    const filterValue = (event.target as HTMLInputElement).value;
    this.dataSource.filter = filterValue.trim().toLowerCase();

    if (this.dataSource.paginator) {
      this.dataSource.paginator.firstPage();
    }
  }

  showAddForm(): void {
    this.editingUser.set(null);
    this.userForm.reset({ status: 'active' });
    this.isFormVisible.set(true);
  }

  showEditForm(user: User): void {
    this.editingUser.set(user);
    this.userForm.patchValue(user);
    this.isFormVisible.set(true);
  }

  cancelForm(): void {
    this.isFormVisible.set(false);
    this.editingUser.set(null);
    this.userForm.reset();
  }

  saveUser(): void {
    if (this.userForm.invalid) {
      this.userForm.markAllAsTouched();
      return;
    }

    const formData = this.userForm.value;
    const editing = this.editingUser();
    const nameParts = (formData.name as string).trim().split(/\s+/);
    const firstName = nameParts[0] || '';
    const lastName = nameParts.slice(1).join(' ') || '';

    this.isLoading.set(true);

    if (editing) {
      const originalRaw = this.usersRaw.find(u => u.userId.toString() === editing.uid);

      const updatePayload: UserMasterVM = {
        userId: parseInt(editing.uid, 10),
        firstName,
        lastName,
        userName: originalRaw?.userName || formData.email,
        password: originalRaw?.password || '',
        contactNo: formData.contact,
        contactEmail: formData.email,
        isActive: formData.status === 'active',
        userPhoto: originalRaw?.userPhoto || '',
        isSuperAdmin: originalRaw?.isSuperAdmin || false,
        isPasswordReset: originalRaw?.isPasswordReset || false,
        lastLoginDate: originalRaw?.lastLoginDate || null,
        userBlocked: originalRaw?.userBlocked || null,
        bolckedDate: originalRaw?.bolckedDate || null,
        isFirstLogin: originalRaw?.isFirstLogin || null,
        passwordExpiryDate: originalRaw?.passwordExpiryDate || null,
        loginAttemptCount: originalRaw?.loginAttemptCount || null,
        createdBy: originalRaw?.createdBy || null,
        createdDate: originalRaw?.createdDate || null,
        updatedBy: originalRaw?.updatedBy || null,
        updatedDate: originalRaw?.updatedDate || null,
      };

      this.userService.updateUser(updatePayload).subscribe({
        next: (res) => {
          this.isLoading.set(false);
          if (res.isSuccess) {
            this.snackBar.open('User updated successfully', 'Close', { duration: 3000 });
            this.cancelForm();
            this.loadUsers();
          } else {
            this.snackBar.open(res.message || 'Failed to update user', 'Close', { duration: 3000 });
          }
        },
        error: () => {
          this.isLoading.set(false);
          this.snackBar.open('Failed to update user', 'Close', { duration: 3000 });
        },
      });
    } else {
      const savePayload: UserMasterVM = {
        userId: 0,
        firstName,
        lastName,
        userName: formData.email,
        password: '',
        contactNo: formData.contact,
        contactEmail: formData.email,
        isActive: formData.status === 'active',
        userPhoto: '',
        isSuperAdmin: false,
        isPasswordReset: true,
        lastLoginDate: null,
        userBlocked: null,
        bolckedDate: null,
        isFirstLogin: null,
        passwordExpiryDate: null,
        loginAttemptCount: null,
        createdBy: null,
        createdDate: null,
        updatedBy: null,
        updatedDate: null,
      };

      this.userService.saveUser(savePayload).subscribe({
        next: (res) => {
          this.isLoading.set(false);
          if (res.isSuccess) {
            this.snackBar.open('User added successfully', 'Close', { duration: 3000 });
            this.cancelForm();
            this.loadUsers();
          } else {
            this.snackBar.open(res.message || 'Failed to add user', 'Close', { duration: 3000 });
          }
        },
        error: () => {
          this.isLoading.set(false);
          this.snackBar.open('Failed to add user', 'Close', { duration: 3000 });
        },
      });
    }
  }

  deleteUser(user: User): void {
    if (confirm(`Are you sure you want to delete "${user.name}"?`)) {
      this.isLoading.set(true);

      this.userService.deleteUser(parseInt(user.uid, 10)).subscribe({
        next: (res) => {
          this.isLoading.set(false);
          if (res.isSuccess) {
            this.snackBar.open('User deleted successfully', 'Close', { duration: 3000 });
            this.loadUsers();
          } else {
            this.snackBar.open(res.message || 'Failed to delete user', 'Close', { duration: 3000 });
          }
        },
        error: () => {
          this.isLoading.set(false);
          this.snackBar.open('Failed to delete user', 'Close', { duration: 3000 });
        },
      });
    }
  }
}
