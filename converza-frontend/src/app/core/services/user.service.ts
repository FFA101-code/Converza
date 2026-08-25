import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  ApiResponse,
  ChangePasswordVM,
  GroupAgentsVM,
  GroupUserMappingVM,
  UserGroupVM,
  UserMasterVM,
  UserRoleMappingVM,
  UsersGroupVM,
} from '../models';

@Injectable({ providedIn: 'root' })
export class UserService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiUrl}/usermanagement`;

  // ------------------------------------------------------------------
  // Users (GroupUserMapping based - primary user CRUD)
  // ------------------------------------------------------------------

  getAllUsers(): Observable<ApiResponse<GroupUserMappingVM[]>> {
    return this.http.get<ApiResponse<GroupUserMappingVM[]>>(
      `${this.baseUrl}/getallusers`
    );
  }

  saveUserGroupMapping(
    model: GroupUserMappingVM
  ): Observable<ApiResponse<GroupUserMappingVM>> {
    return this.http.post<ApiResponse<GroupUserMappingVM>>(
      `${this.baseUrl}/saveusers`,
      model
    );
  }

  updateUserGroupMapping(
    model: GroupUserMappingVM
  ): Observable<ApiResponse<GroupUserMappingVM>> {
    return this.http.put<ApiResponse<GroupUserMappingVM>>(
      `${this.baseUrl}/updateusers`,
      model
    );
  }

  // ------------------------------------------------------------------
  // Users (UserMaster based - legacy CRUD)
  // ------------------------------------------------------------------

  getUserById(userId: number): Observable<ApiResponse<UserMasterVM>> {
    const params = new HttpParams().set('UserId', userId);
    return this.http.get<ApiResponse<UserMasterVM>>(
      `${this.baseUrl}/getuserbyid`,
      { params }
    );
  }

  saveUser(user: UserMasterVM): Observable<ApiResponse<UserMasterVM>> {
    return this.http.post<ApiResponse<UserMasterVM>>(
      `${this.baseUrl}/saveuser`,
      user
    );
  }

  updateUser(user: UserMasterVM): Observable<ApiResponse<UserMasterVM>> {
    return this.http.put<ApiResponse<UserMasterVM>>(
      `${this.baseUrl}/updateuser`,
      user
    );
  }

  deleteUser(userId: number): Observable<ApiResponse<UserMasterVM>> {
    const params = new HttpParams().set('userId', userId);
    return this.http.delete<ApiResponse<UserMasterVM>>(
      `${this.baseUrl}/deleteuserbyid`,
      { params }
    );
  }

  getAllUser(isActive = true): Observable<ApiResponse<UserMasterVM[]>> {
    const params = new HttpParams().set('isActive', isActive);
    return this.http.get<ApiResponse<UserMasterVM[]>>(
      `${this.baseUrl}/getalluser`,
      { params }
    );
  }

  // ------------------------------------------------------------------
  // Change Password
  // ------------------------------------------------------------------

  changePassword(model: ChangePasswordVM): Observable<ApiResponse<string>> {
    return this.http.post<ApiResponse<string>>(
      `${this.baseUrl}/changepassword`,
      model
    );
  }

  // ------------------------------------------------------------------
  // Groups
  // ------------------------------------------------------------------

  getAllGroups(isActive = true): Observable<ApiResponse<UserGroupVM[]>> {
    const params = new HttpParams().set('isActive', isActive);
    return this.http.get<ApiResponse<UserGroupVM[]>>(
      `${this.baseUrl}/getallgroups`,
      { params }
    );
  }

  getGroupByUser(userId: number): Observable<ApiResponse<UsersGroupVM>> {
    const params = new HttpParams().set('userId', userId);
    return this.http.get<ApiResponse<UsersGroupVM>>(
      `${this.baseUrl}/getgroupbyuser`,
      { params }
    );
  }

  saveGroup(group: UserGroupVM): Observable<ApiResponse<UserGroupVM>> {
    return this.http.post<ApiResponse<UserGroupVM>>(
      `${this.baseUrl}/savegroup`,
      group
    );
  }

  updateGroup(group: UserGroupVM): Observable<ApiResponse<UserGroupVM>> {
    return this.http.put<ApiResponse<UserGroupVM>>(
      `${this.baseUrl}/updategroup`,
      group
    );
  }

  deleteGroup(groupId: number): Observable<ApiResponse<UserGroupVM>> {
    const params = new HttpParams().set('UserGroupId', groupId);
    return this.http.delete<ApiResponse<UserGroupVM>>(
      `${this.baseUrl}/deletegroupbyid`,
      { params }
    );
  }

  // ------------------------------------------------------------------
  // Agents by Group
  // ------------------------------------------------------------------

  getAgentsByGroup(
    groupId: number
  ): Observable<ApiResponse<GroupAgentsVM[]>> {
    const params = new HttpParams().set('groupId', groupId);
    return this.http.get<ApiResponse<GroupAgentsVM[]>>(
      `${this.baseUrl}/getagentsbygroupid`,
      { params }
    );
  }

  getFilteredAgents(
    groupId: number,
    userId: number
  ): Observable<ApiResponse<GroupAgentsVM[]>> {
    const params = new HttpParams()
      .set('groupId', groupId)
      .set('userId', userId);
    return this.http.get<ApiResponse<GroupAgentsVM[]>>(
      `${this.baseUrl}/getfilteredagents`,
      { params }
    );
  }

  // ------------------------------------------------------------------
  // User Role Mapping
  // ------------------------------------------------------------------

  getUserRolesByUserId(
    userId: number
  ): Observable<ApiResponse<UserRoleMappingVM[]>> {
    const params = new HttpParams().set('userId', userId);
    return this.http.get<ApiResponse<UserRoleMappingVM[]>>(
      `${this.baseUrl}/getuserrolebyuserid`,
      { params }
    );
  }

  saveUserRoleMapping(
    model: UserRoleMappingVM[]
  ): Observable<ApiResponse<UserRoleMappingVM>> {
    return this.http.post<ApiResponse<UserRoleMappingVM>>(
      `${this.baseUrl}/saveuserrolemapping`,
      model
    );
  }
}
