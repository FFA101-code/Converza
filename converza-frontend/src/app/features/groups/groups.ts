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
import { MatChipsModule } from '@angular/material/chips';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatCardModule } from '@angular/material/card';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatExpansionModule } from '@angular/material/expansion';
import { MatListModule } from '@angular/material/list';
import { forkJoin } from 'rxjs';
import { UserService } from '../../core/services/user.service';
import { UserGroupVM, GroupAgentsVM } from '../../core/models';

export interface Group {
  uid: string;
  name: string;
  description: string;
  status: 'active' | 'inactive';
  members: GroupMember[];
}

export interface GroupMember {
  uid: string;
  name: string;
  email: string;
  role: string;
}

@Component({
  selector: 'app-groups',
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
    MatChipsModule,
    MatSnackBarModule,
    MatTooltipModule,
    MatCardModule,
    MatToolbarModule,
    MatExpansionModule,
    MatListModule,
  ],
  templateUrl: './groups.html',
  styleUrl: './groups.scss',
})
export class Groups implements OnInit {
  private fb = inject(FormBuilder);
  private snackBar = inject(MatSnackBar);
  private userService = inject(UserService);

  displayedColumns: string[] = ['name', 'description', 'status', 'members', 'actions'];
  dataSource = new MatTableDataSource<Group>();
  isFormVisible = signal(false);
  isLoading = signal(false);
  editingGroup = signal<Group | null>(null);
  expandedGroupUid = signal<string | null>(null);
  groupForm!: FormGroup;

  @ViewChild(MatPaginator) paginator!: MatPaginator;
  @ViewChild(MatSort) sort!: MatSort;

  ngOnInit(): void {
    this.initForm();
    this.loadGroups();
  }

  ngAfterViewInit(): void {
    this.dataSource.paginator = this.paginator;
    this.dataSource.sort = this.sort;
  }

  initForm(): void {
    this.groupForm = this.fb.group({
      name: ['', [Validators.required, Validators.minLength(2)]],
      description: [''],
      status: ['active', [Validators.required]],
    });
  }

  loadGroups(): void {
    this.isLoading.set(true);

    this.userService.getAllGroups().subscribe({
      next: (res) => {
        if (res.isSuccess && res.result) {
          const groupVMs = res.result;

          if (groupVMs.length === 0) {
            this.dataSource.data = [];
            this.isLoading.set(false);
            return;
          }

          const agentRequests = groupVMs.map(g =>
            this.userService.getAgentsByGroup(g.groupId)
          );

          forkJoin(agentRequests).subscribe({
            next: (agentResults) => {
              const groups: Group[] = groupVMs.map((g, index) => {
                const agentsRes = agentResults[index];
                const agents: GroupAgentsVM[] =
                  agentsRes.isSuccess && agentsRes.result ? agentsRes.result : [];

                return {
                  uid: g.groupId.toString(),
                  name: g.groupName,
                  description: g.description || '',
                  status: g.isActive ? 'active' : 'inactive',
                  members: agents.map(a => ({
                    uid: a.agentId.toString(),
                    name: `${a.firstName} ${a.lastName}`.trim(),
                    email: '',
                    role: 'Agent',
                  })),
                };
              });

              this.dataSource.data = groups;
              this.isLoading.set(false);
            },
            error: () => {
              this.dataSource.data = groupVMs.map(g => ({
                uid: g.groupId.toString(),
                name: g.groupName,
                description: g.description || '',
                status: g.isActive ? 'active' : 'inactive',
                members: [],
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
        this.snackBar.open('Failed to load groups', 'Close', { duration: 3000 });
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
    this.editingGroup.set(null);
    this.groupForm.reset({ status: 'active' });
    this.isFormVisible.set(true);
  }

  showEditForm(group: Group): void {
    this.editingGroup.set(group);
    this.groupForm.patchValue(group);
    this.isFormVisible.set(true);
  }

  cancelForm(): void {
    this.isFormVisible.set(false);
    this.editingGroup.set(null);
    this.groupForm.reset();
  }

  saveGroup(): void {
    if (this.groupForm.invalid) {
      this.groupForm.markAllAsTouched();
      return;
    }

    const formData = this.groupForm.value;
    const editing = this.editingGroup();

    this.isLoading.set(true);

    if (editing) {
      const updatePayload: UserGroupVM = {
        groupId: parseInt(editing.uid, 10),
        groupName: formData.name,
        description: formData.description || '',
        isActive: formData.status === 'active',
        createdBy: null,
        createdDate: null,
        updateBy: null,
        updateDate: null,
      };

      this.userService.updateGroup(updatePayload).subscribe({
        next: (res) => {
          this.isLoading.set(false);
          if (res.isSuccess) {
            this.snackBar.open('Group updated successfully', 'Close', { duration: 3000 });
            this.cancelForm();
            this.loadGroups();
          } else {
            this.snackBar.open(res.message || 'Failed to update group', 'Close', { duration: 3000 });
          }
        },
        error: () => {
          this.isLoading.set(false);
          this.snackBar.open('Failed to update group', 'Close', { duration: 3000 });
        },
      });
    } else {
      const savePayload: UserGroupVM = {
        groupId: 0,
        groupName: formData.name,
        description: formData.description || '',
        isActive: formData.status === 'active',
        createdBy: null,
        createdDate: null,
        updateBy: null,
        updateDate: null,
      };

      this.userService.saveGroup(savePayload).subscribe({
        next: (res) => {
          this.isLoading.set(false);
          if (res.isSuccess) {
            this.snackBar.open('Group added successfully', 'Close', { duration: 3000 });
            this.cancelForm();
            this.loadGroups();
          } else {
            this.snackBar.open(res.message || 'Failed to add group', 'Close', { duration: 3000 });
          }
        },
        error: () => {
          this.isLoading.set(false);
          this.snackBar.open('Failed to add group', 'Close', { duration: 3000 });
        },
      });
    }
  }

  deleteGroup(group: Group): void {
    if (confirm(`Are you sure you want to delete "${group.name}"?`)) {
      this.isLoading.set(true);

      this.userService.deleteGroup(parseInt(group.uid, 10)).subscribe({
        next: (res) => {
          this.isLoading.set(false);
          if (res.isSuccess) {
            this.snackBar.open('Group deleted successfully', 'Close', { duration: 3000 });
            this.loadGroups();
          } else {
            this.snackBar.open(res.message || 'Failed to delete group', 'Close', { duration: 3000 });
          }
        },
        error: () => {
          this.isLoading.set(false);
          this.snackBar.open('Failed to delete group', 'Close', { duration: 3000 });
        },
      });
    }
  }

  toggleMembers(groupUid: string): void {
    this.expandedGroupUid.set(this.expandedGroupUid() === groupUid ? null : groupUid);
  }
}
