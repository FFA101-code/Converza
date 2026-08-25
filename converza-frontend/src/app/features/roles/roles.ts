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
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatCardModule } from '@angular/material/card';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatChipsModule } from '@angular/material/chips';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { forkJoin } from 'rxjs';
import { SettingsService } from '../../core/services/settings.service';
import { UserRoleVM, PermissionsVM, Permission as BackendPermission } from '../../core/models';

export interface Permission {
  actionId: number;
  label: string;
  category: string;
  enabled: boolean;
  childActions: { actionId: number; label: string; enabled: boolean }[];
}

export interface Role {
  roleId: number;
  name: string;
  description: string;
  permissions: Permission[];
}

@Component({
  selector: 'app-roles',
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
    MatCheckboxModule,
    MatSnackBarModule,
    MatTooltipModule,
    MatCardModule,
    MatToolbarModule,
    MatChipsModule,
    MatProgressSpinnerModule,
  ],
  templateUrl: './roles.html',
  styleUrl: './roles.scss',
})
export class Roles implements OnInit {
  private fb = inject(FormBuilder);
  private snackBar = inject(MatSnackBar);
  private settingsService = inject(SettingsService);

  displayedColumns: string[] = ['name', 'description', 'permissionsCount', 'actions'];
  dataSource = new MatTableDataSource<Role>();
  isFormVisible = signal(false);
  isLoading = signal(false);
  isSaving = signal(false);
  editingRole = signal<Role | null>(null);
  roleForm!: FormGroup;
  editPermissions = signal<Permission[]>([]);
  allActions = signal<BackendPermission[]>([]);

  permissionCategories: string[] = [];

  @ViewChild(MatPaginator) paginator!: MatPaginator;
  @ViewChild(MatSort) sort!: MatSort;

  ngOnInit(): void {
    this.initForm();
    this.loadRoles();
  }

  ngAfterViewInit(): void {
    this.dataSource.paginator = this.paginator;
    this.dataSource.sort = this.sort;
  }

  initForm(): void {
    this.roleForm = this.fb.group({
      name: ['', [Validators.required, Validators.minLength(2)]],
      description: [''],
    });
  }

  loadRoles(): void {
    this.isLoading.set(true);

    forkJoin({
      roles: this.settingsService.getAllRoles(),
      actions: this.settingsService.getAllActions(),
    }).subscribe({
      next: ({ roles, actions }) => {
        if (actions.isSuccess && actions.result) {
          this.allActions.set(actions.result.listPermissions || []);
          this.permissionCategories = (actions.result.listPermissions || []).map(p => p.name);
        }

        if (roles.isSuccess && roles.result) {
          const roleVMs = roles.result;

          if (roleVMs.length === 0) {
            this.dataSource.data = [];
            this.isLoading.set(false);
            return;
          }

          const permRequests = roleVMs.map(r =>
            this.settingsService.getActionsByRoleId(r.roleId)
          );

          forkJoin(permRequests).subscribe({
            next: (permResults) => {
              const mappedRoles: Role[] = roleVMs.map((r, i) => {
                const permRes = permResults[i];
                const rolePerms = permRes.isSuccess && permRes.result
                  ? this.mapBackendPermissions(permRes.result.listPermissions || [])
                  : this.mapBackendPermissions(this.allActions());

                return {
                  roleId: r.roleId,
                  name: r.role,
                  description: r.description || '',
                  permissions: rolePerms,
                };
              });

              this.dataSource.data = mappedRoles;
              this.isLoading.set(false);
            },
            error: () => {
              this.dataSource.data = roleVMs.map(r => ({
                roleId: r.roleId,
                name: r.role,
                description: r.description || '',
                permissions: [],
              }));
              this.isLoading.set(false);
            },
          });
        } else {
          this.dataSource.data = [];
          this.isLoading.set(false);
        }
      },
      error: () => {
        this.isLoading.set(false);
        this.snackBar.open('Failed to load roles', 'Close', { duration: 3000 });
      },
    });
  }

  private mapBackendPermissions(backendPerms: BackendPermission[]): Permission[] {
    return backendPerms.map(p => ({
      actionId: p.actionId,
      label: p.name,
      category: p.name,
      enabled: (p.accesslevelCode ?? 0) > 0,
      childActions: (p.childActions || []).map(c => ({
        actionId: c.actionId,
        label: c.name,
        enabled: (c.accesslevelCode ?? 0) > 0,
      })),
    }));
  }

  getEnabledPermissionsCount(role: Role): number {
    return role.permissions.filter(p => p.enabled).length;
  }

  getPermissionsByCategory(category: string): Permission[] {
    return this.editPermissions().filter(p => p.category === category);
  }

  showAddForm(): void {
    this.editingRole.set(null);
    this.roleForm.reset();
    this.editPermissions.set(this.mapBackendPermissions(this.allActions()));
    this.isFormVisible.set(true);
  }

  showEditForm(role: Role): void {
    this.editingRole.set(role);
    this.roleForm.patchValue({ name: role.name, description: role.description });
    this.editPermissions.set(role.permissions.map(p => ({
      ...p,
      childActions: p.childActions.map(c => ({ ...c })),
    })));
    this.isFormVisible.set(true);
  }

  cancelForm(): void {
    this.isFormVisible.set(false);
    this.editingRole.set(null);
    this.roleForm.reset();
    this.editPermissions.set([]);
  }

  togglePermission(actionId: number): void {
    this.editPermissions.update(perms =>
      perms.map(p => (p.actionId === actionId ? { ...p, enabled: !p.enabled } : p))
    );
  }

  toggleChildPermission(parentActionId: number, childActionId: number): void {
    this.editPermissions.update(perms =>
      perms.map(p => {
        if (p.actionId !== parentActionId) return p;
        return {
          ...p,
          childActions: p.childActions.map(c =>
            c.actionId === childActionId ? { ...c, enabled: !c.enabled } : c
          ),
        };
      })
    );
  }

  toggleCategoryPermissions(category: string, enabled: boolean): void {
    this.editPermissions.update(perms =>
      perms.map(p => (p.category === category ? { ...p, enabled } : p))
    );
  }

  isCategoryFullyEnabled(category: string): boolean {
    const catPerms = this.editPermissions().filter(p => p.category === category);
    return catPerms.length > 0 && catPerms.every(p => p.enabled);
  }

  isCategoryPartiallyEnabled(category: string): boolean {
    const catPerms = this.editPermissions().filter(p => p.category === category);
    const enabledCount = catPerms.filter(p => p.enabled).length;
    return enabledCount > 0 && enabledCount < catPerms.length;
  }

  saveRole(): void {
    if (this.roleForm.invalid) {
      this.roleForm.markAllAsTouched();
      return;
    }

    const formData = this.roleForm.value;
    const permissions = this.editPermissions();
    const editing = this.editingRole();
    this.isSaving.set(true);

    if (editing) {
      const roleVM: UserRoleVM = {
        roleId: editing.roleId,
        role: formData.name,
        description: formData.description || '',
        isActive: true,
        createdBy: null,
        createdDate: null,
        updatedBy: null,
        updatedDate: null,
      };

      this.settingsService.updateRole(roleVM).subscribe({
        next: (res) => {
          if (res.isSuccess) {
            this.savePermissionsMapping(editing.roleId, formData.name, formData.description || '', permissions);
          } else {
            this.isSaving.set(false);
            this.snackBar.open(res.message || 'Failed to update role', 'Close', { duration: 3000 });
          }
        },
        error: () => {
          this.isSaving.set(false);
          this.snackBar.open('Failed to update role', 'Close', { duration: 3000 });
        },
      });
    } else {
      const roleVM: UserRoleVM = {
        roleId: 0,
        role: formData.name,
        description: formData.description || '',
        isActive: true,
        createdBy: null,
        createdDate: null,
        updatedBy: null,
        updatedDate: null,
      };

      this.settingsService.saveRole(roleVM).subscribe({
        next: (res) => {
          if (res.isSuccess && res.result && res.result.length > 0) {
            const savedRole = res.result[res.result.length - 1];
            this.savePermissionsMapping(savedRole.roleId, savedRole.role, savedRole.description || '', permissions);
          } else if (res.isSuccess) {
            this.isSaving.set(false);
            this.snackBar.open('Role added successfully', 'Close', { duration: 3000 });
            this.cancelForm();
            this.loadRoles();
          } else {
            this.isSaving.set(false);
            this.snackBar.open(res.message || 'Failed to add role', 'Close', { duration: 3000 });
          }
        },
        error: () => {
          this.isSaving.set(false);
          this.snackBar.open('Failed to add role', 'Close', { duration: 3000 });
        },
      });
    }
  }

  private savePermissionsMapping(
    roleId: number,
    roleName: string,
    description: string,
    permissions: Permission[]
  ): void {
    const model: PermissionsVM = {
      roleId,
      role: roleName,
      description,
      listPermissions: permissions.map(p => ({
        actionId: p.actionId,
        name: p.label,
        description: '',
        accesslevelCode: p.enabled ? 1 : 0,
        childActions: p.childActions.map(c => ({
          parentId: p.actionId,
          actionId: c.actionId,
          name: c.label,
          description: '',
          accesslevelCode: c.enabled ? 1 : 0,
        })),
      })),
    };

    this.settingsService.saveRoleActionMapping(model).subscribe({
      next: (res) => {
        this.isSaving.set(false);
        if (res.isSuccess) {
          const action = this.editingRole() ? 'updated' : 'added';
          this.snackBar.open(`Role ${action} successfully`, 'Close', { duration: 3000 });
          this.cancelForm();
          this.loadRoles();
        } else {
          this.snackBar.open(res.message || 'Failed to save permissions', 'Close', { duration: 3000 });
        }
      },
      error: () => {
        this.isSaving.set(false);
        this.snackBar.open('Failed to save permissions', 'Close', { duration: 3000 });
      },
    });
  }

  deleteRole(role: Role): void {
    if (confirm(`Are you sure you want to delete "${role.name}"?`)) {
      this.isLoading.set(true);
      this.settingsService.deleteRole(role.roleId).subscribe({
        next: (res) => {
          this.isLoading.set(false);
          if (res.isSuccess) {
            this.snackBar.open('Role deleted successfully', 'Close', { duration: 3000 });
            this.loadRoles();
          } else {
            this.snackBar.open(res.message || 'Failed to delete role', 'Close', { duration: 3000 });
          }
        },
        error: () => {
          this.isLoading.set(false);
          this.snackBar.open('Failed to delete role', 'Close', { duration: 3000 });
        },
      });
    }
  }
}
