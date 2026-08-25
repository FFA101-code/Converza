import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  AgentRolePermissions,
  ApiResponse,
  BusinessVM,
  ChannelGroupVM,
  FbPageVM,
  FcmConfigurationVM,
  OrganizationVM,
  PermissionsVM,
  TopicsVM,
  UserRoleVM,
  ValidBusinessHourVM,
} from '../models';

@Injectable({ providedIn: 'root' })
export class SettingsService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = environment.apiUrl;

  // ================================================================
  // Roles  (api/role/...)
  // ================================================================

  getAllRoles(isActive = true): Observable<ApiResponse<UserRoleVM[]>> {
    const params = new HttpParams().set('isActive', isActive);
    return this.http.get<ApiResponse<UserRoleVM[]>>(
      `${this.apiUrl}/role/getallrole`,
      { params }
    );
  }

  saveRole(role: UserRoleVM): Observable<ApiResponse<UserRoleVM[]>> {
    return this.http.post<ApiResponse<UserRoleVM[]>>(
      `${this.apiUrl}/role/saveuserrole`,
      role
    );
  }

  updateRole(role: UserRoleVM): Observable<ApiResponse<UserRoleVM>> {
    return this.http.put<ApiResponse<UserRoleVM>>(
      `${this.apiUrl}/role/updaterole`,
      role
    );
  }

  deleteRole(roleId: number): Observable<ApiResponse<UserRoleVM>> {
    const params = new HttpParams().set('OrganizationId', roleId);
    return this.http.delete<ApiResponse<UserRoleVM>>(
      `${this.apiUrl}/role/deleterolebyid`,
      { params }
    );
  }

  // ================================================================
  // Permissions  (api/permission/...)
  // ================================================================

  getActionsByRoleId(
    roleId: number
  ): Observable<ApiResponse<PermissionsVM>> {
    const params = new HttpParams().set('RoleId', roleId);
    return this.http.get<ApiResponse<PermissionsVM>>(
      `${this.apiUrl}/permission/getactionsbyroleId`,
      { params }
    );
  }

  getAllActions(): Observable<ApiResponse<PermissionsVM>> {
    return this.http.get<ApiResponse<PermissionsVM>>(
      `${this.apiUrl}/permission/getallactions`
    );
  }

  saveRoleActionMapping(
    model: PermissionsVM
  ): Observable<ApiResponse<PermissionsVM>> {
    return this.http.post<ApiResponse<PermissionsVM>>(
      `${this.apiUrl}/permission/saveroleactionmapping`,
      model
    );
  }

  getRoleActionsPermissionsByUserId(
    userId: number
  ): Observable<ApiResponse<AgentRolePermissions[]>> {
    const params = new HttpParams().set('UserId', userId);
    return this.http.get<ApiResponse<AgentRolePermissions[]>>(
      `${this.apiUrl}/permission/getroleactionspermissionsbyuserid`,
      { params }
    );
  }

  // ================================================================
  // Channels  (api/channel/...)
  // ================================================================

  getChannels(): Observable<ApiResponse<ChannelGroupVM[]>> {
    return this.http.get<ApiResponse<ChannelGroupVM[]>>(
      `${this.apiUrl}/channel/getchannels`
    );
  }

  saveChannel(
    channel: ChannelGroupVM
  ): Observable<ApiResponse<ChannelGroupVM[]>> {
    return this.http.post<ApiResponse<ChannelGroupVM[]>>(
      `${this.apiUrl}/channel/savechannel`,
      channel
    );
  }

  updateChannel(
    channel: ChannelGroupVM
  ): Observable<ApiResponse<ChannelGroupVM>> {
    return this.http.put<ApiResponse<ChannelGroupVM>>(
      `${this.apiUrl}/channel/updatechannel`,
      channel
    );
  }

  // ================================================================
  // Facebook  (api/facebook/...)
  // ================================================================

  facebookAuth(model: FbPageVM): Observable<unknown> {
    return this.http.post(
      `${this.apiUrl}/facebook/facebookauth`,
      model
    );
  }

  getAllPages(): Observable<ApiResponse<FbPageVM[]>> {
    return this.http.get<ApiResponse<FbPageVM[]>>(
      `${this.apiUrl}/facebook/getallpages`
    );
  }

  updateFacebookPageStatus(
    id: number,
    isActive: boolean
  ): Observable<ApiResponse<FbPageVM>> {
    const params = new HttpParams()
      .set('Id', id)
      .set('IsActive', isActive);
    return this.http.put<ApiResponse<FbPageVM>>(
      `${this.apiUrl}/facebook/updatefacebookpagestatus`,
      null,
      { params }
    );
  }

  deleteFacebookPage(id: number): Observable<ApiResponse<FbPageVM>> {
    const params = new HttpParams().set('Id', id);
    return this.http.delete<ApiResponse<FbPageVM>>(
      `${this.apiUrl}/facebook/delete`,
      { params }
    );
  }

  // ================================================================
  // Topics  (api/topic/...)
  // ================================================================

  getAllTopics(): Observable<ApiResponse<TopicsVM[]>> {
    return this.http.get<ApiResponse<TopicsVM[]>>(
      `${this.apiUrl}/topic/getalltopics`
    );
  }

  addTopic(topic: TopicsVM): Observable<ApiResponse<TopicsVM>> {
    return this.http.post<ApiResponse<TopicsVM>>(
      `${this.apiUrl}/topic/addtopic`,
      topic
    );
  }

  updateTopic(topic: TopicsVM): Observable<ApiResponse<TopicsVM>> {
    return this.http.put<ApiResponse<TopicsVM>>(
      `${this.apiUrl}/topic/updatetopic`,
      topic
    );
  }

  updateTopicStatus(
    topicId: number,
    isActive: boolean
  ): Observable<ApiResponse<TopicsVM>> {
    const params = new HttpParams()
      .set('topicId', topicId)
      .set('IsActive', isActive);
    return this.http.put<ApiResponse<TopicsVM>>(
      `${this.apiUrl}/topic/updatetopicstatus`,
      null,
      { params }
    );
  }

  // ================================================================
  // Business Hours  (api/businesshours/...)
  // ================================================================

  getAllBusinessHours(): Observable<ApiResponse<BusinessVM[]>> {
    return this.http.get<ApiResponse<BusinessVM[]>>(
      `${this.apiUrl}/businesshours/getallbusinesshours`
    );
  }

  addBusinessHours(
    model: BusinessVM
  ): Observable<ApiResponse<BusinessVM>> {
    return this.http.post<ApiResponse<BusinessVM>>(
      `${this.apiUrl}/businesshours/addbusinesshours`,
      model
    );
  }

  updateBusinessHours(
    model: BusinessVM
  ): Observable<ApiResponse<BusinessVM>> {
    return this.http.put<ApiResponse<BusinessVM>>(
      `${this.apiUrl}/businesshours/updatebusinesshours`,
      model
    );
  }

  updateBusinessHourStatus(
    businessId: number,
    isActive: boolean
  ): Observable<ApiResponse<BusinessVM>> {
    const params = new HttpParams()
      .set('BusinessId', businessId)
      .set('Is_Active', isActive);
    return this.http.put<ApiResponse<BusinessVM>>(
      `${this.apiUrl}/businesshours/updatebusinesshourstatus`,
      null,
      { params }
    );
  }

  isValidBusinessHour(
    utcTimeDate: string,
    dayIndex: number
  ): Observable<ApiResponse<ValidBusinessHourVM>> {
    const params = new HttpParams()
      .set('utcTimeDate', utcTimeDate)
      .set('dayIndex', dayIndex);
    return this.http.get<ApiResponse<ValidBusinessHourVM>>(
      `${this.apiUrl}/businesshours/isvalidbusinesshour`,
      { params }
    );
  }

  // ================================================================
  // Organization  (api/organization/...)
  // ================================================================

  getOrganization(): Observable<ApiResponse<OrganizationVM>> {
    return this.http.get<ApiResponse<OrganizationVM>>(
      `${this.apiUrl}/organization/getorganization`
    );
  }

  updateOrganization(
    model: OrganizationVM
  ): Observable<ApiResponse<OrganizationVM>> {
    return this.http.put<ApiResponse<OrganizationVM>>(
      `${this.apiUrl}/organization/updateorganization`,
      model
    );
  }

  // ================================================================
  // FCM Configuration  (api/fcmconfiguration/...)
  // ================================================================

  getAllFcmConfigurations(): Observable<ApiResponse<FcmConfigurationVM[]>> {
    return this.http.get<ApiResponse<FcmConfigurationVM[]>>(
      `${this.apiUrl}/fcmconfiguration/getallfcmconfigurations`
    );
  }

  addFcmConfiguration(
    model: FcmConfigurationVM
  ): Observable<ApiResponse<FcmConfigurationVM>> {
    return this.http.post<ApiResponse<FcmConfigurationVM>>(
      `${this.apiUrl}/fcmconfiguration/addfcmconfiguration`,
      model
    );
  }

  updateFcmConfiguration(
    model: FcmConfigurationVM
  ): Observable<ApiResponse<FcmConfigurationVM>> {
    return this.http.put<ApiResponse<FcmConfigurationVM>>(
      `${this.apiUrl}/fcmconfiguration/updatefcmconfiguration`,
      model
    );
  }
}
