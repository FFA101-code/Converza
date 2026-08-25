import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  ApiResponse,
  DashboardSummaryVM,
  AgentPerformanceVM,
  ConversationTrendVM,
  TagReportVM,
  ChannelReportVM,
  HourlyVolumeVM,
  KnowledgeBaseCategoryVM,
  KnowledgeBaseArticleVM,
  SlaPolicyVM,
  SlaBreachLogVM,
  SlaSummaryVM,
  SubscriptionPlanVM,
  OrganizationSubscriptionVM,
  BillingHistoryVM,
  UsageSummaryVM,
  SubscribeRequestVM,
  AuditLogVM,
  AuditLogFilterVM,
  CannedResponseVM,
  CannedResponseCategoryVM,
  ConversationTagVM,
  ConversationTagMappingVM,
  CsatSummaryVM,
  CsatSurveyVM,
  AutoAssignmentConfigVM,
  TransferHistoryVM,
} from '../models';

@Injectable({ providedIn: 'root' })
export class ApiService {
  private readonly http = inject(HttpClient);
  private readonly url = environment.apiUrl;

  // ================================================================
  // Analytics
  // ================================================================

  getDashboardSummary(): Observable<ApiResponse<DashboardSummaryVM>> {
    return this.http.get<ApiResponse<DashboardSummaryVM>>(`${this.url}/analytics/getdashboardsummary`);
  }

  getAgentPerformance(): Observable<ApiResponse<AgentPerformanceVM[]>> {
    return this.http.get<ApiResponse<AgentPerformanceVM[]>>(`${this.url}/analytics/getagentperformance`);
  }

  getConversationTrends(days = 30): Observable<ApiResponse<ConversationTrendVM[]>> {
    return this.http.get<ApiResponse<ConversationTrendVM[]>>(`${this.url}/analytics/getconversationtrends`, {
      params: new HttpParams().set('days', days),
    });
  }

  getTagReport(): Observable<ApiResponse<TagReportVM[]>> {
    return this.http.get<ApiResponse<TagReportVM[]>>(`${this.url}/analytics/gettagreport`);
  }

  getChannelReport(): Observable<ApiResponse<ChannelReportVM[]>> {
    return this.http.get<ApiResponse<ChannelReportVM[]>>(`${this.url}/analytics/getchannelreport`);
  }

  getPeakHours(): Observable<ApiResponse<HourlyVolumeVM[]>> {
    return this.http.get<ApiResponse<HourlyVolumeVM[]>>(`${this.url}/analytics/getpeakhours`);
  }

  // ================================================================
  // Knowledge Base
  // ================================================================

  getKbCategories(): Observable<ApiResponse<KnowledgeBaseCategoryVM[]>> {
    return this.http.get<ApiResponse<KnowledgeBaseCategoryVM[]>>(`${this.url}/knowledgebase/getcategories`);
  }

  saveKbCategory(model: Partial<KnowledgeBaseCategoryVM>): Observable<ApiResponse<KnowledgeBaseCategoryVM>> {
    return this.http.post<ApiResponse<KnowledgeBaseCategoryVM>>(`${this.url}/knowledgebase/savecategory`, model);
  }

  deleteKbCategory(id: number): Observable<ApiResponse<string>> {
    return this.http.delete<ApiResponse<string>>(`${this.url}/knowledgebase/deletecategory`, {
      params: new HttpParams().set('id', id),
    });
  }

  getKbArticles(categoryId?: number): Observable<ApiResponse<KnowledgeBaseArticleVM[]>> {
    let params = new HttpParams();
    if (categoryId) params = params.set('categoryId', categoryId);
    return this.http.get<ApiResponse<KnowledgeBaseArticleVM[]>>(`${this.url}/knowledgebase/getarticles`, { params });
  }

  getKbArticle(id: number): Observable<ApiResponse<KnowledgeBaseArticleVM>> {
    return this.http.get<ApiResponse<KnowledgeBaseArticleVM>>(`${this.url}/knowledgebase/getarticle`, {
      params: new HttpParams().set('id', id),
    });
  }

  saveKbArticle(model: Partial<KnowledgeBaseArticleVM>): Observable<ApiResponse<KnowledgeBaseArticleVM>> {
    return this.http.post<ApiResponse<KnowledgeBaseArticleVM>>(`${this.url}/knowledgebase/savearticle`, model);
  }

  deleteKbArticle(id: number): Observable<ApiResponse<string>> {
    return this.http.delete<ApiResponse<string>>(`${this.url}/knowledgebase/deletearticle`, {
      params: new HttpParams().set('id', id),
    });
  }

  // ================================================================
  // SLA
  // ================================================================

  getSlaPolicies(): Observable<ApiResponse<SlaPolicyVM[]>> {
    return this.http.get<ApiResponse<SlaPolicyVM[]>>(`${this.url}/sla/getpolicies`);
  }

  saveSlaPolicy(model: Partial<SlaPolicyVM>): Observable<ApiResponse<SlaPolicyVM>> {
    return this.http.post<ApiResponse<SlaPolicyVM>>(`${this.url}/sla/savepolicy`, model);
  }

  deleteSlaPolicy(id: number): Observable<ApiResponse<string>> {
    return this.http.delete<ApiResponse<string>>(`${this.url}/sla/deletepolicy`, {
      params: new HttpParams().set('id', id),
    });
  }

  getSlaBreaches(pageNo = 1, pageSize = 50): Observable<ApiResponse<SlaBreachLogVM[]>> {
    return this.http.get<ApiResponse<SlaBreachLogVM[]>>(`${this.url}/sla/getbreaches`, {
      params: new HttpParams().set('pageNo', pageNo).set('pageSize', pageSize),
    });
  }

  getSlaSummary(): Observable<ApiResponse<SlaSummaryVM>> {
    return this.http.get<ApiResponse<SlaSummaryVM>>(`${this.url}/sla/getsummary`);
  }

  // ================================================================
  // Billing
  // ================================================================

  getPlans(): Observable<ApiResponse<SubscriptionPlanVM[]>> {
    return this.http.get<ApiResponse<SubscriptionPlanVM[]>>(`${this.url}/billing/getplans`);
  }

  getSubscription(): Observable<ApiResponse<OrganizationSubscriptionVM>> {
    return this.http.get<ApiResponse<OrganizationSubscriptionVM>>(`${this.url}/billing/getsubscription`);
  }

  subscribe(model: SubscribeRequestVM): Observable<ApiResponse<OrganizationSubscriptionVM>> {
    return this.http.post<ApiResponse<OrganizationSubscriptionVM>>(`${this.url}/billing/subscribe`, model);
  }

  startTrial(planId: number): Observable<ApiResponse<string>> {
    return this.http.post<ApiResponse<string>>(`${this.url}/billing/starttrial`, null, {
      params: new HttpParams().set('planId', planId),
    });
  }

  cancelSubscription(): Observable<ApiResponse<string>> {
    return this.http.post<ApiResponse<string>>(`${this.url}/billing/cancelsubscription`, null);
  }

  getBillingHistory(): Observable<ApiResponse<BillingHistoryVM[]>> {
    return this.http.get<ApiResponse<BillingHistoryVM[]>>(`${this.url}/billing/getbillinghistory`);
  }

  getUsage(): Observable<ApiResponse<UsageSummaryVM>> {
    return this.http.get<ApiResponse<UsageSummaryVM>>(`${this.url}/billing/getusage`);
  }

  // ================================================================
  // Audit Log
  // ================================================================

  getAuditLogs(filter: AuditLogFilterVM): Observable<ApiResponse<AuditLogVM[]>> {
    return this.http.post<ApiResponse<AuditLogVM[]>>(`${this.url}/auditlog/getlogs`, filter);
  }

  getAuditActionTypes(): Observable<ApiResponse<string[]>> {
    return this.http.get<ApiResponse<string[]>>(`${this.url}/auditlog/getactiontypes`);
  }

  getAuditEntityTypes(): Observable<ApiResponse<string[]>> {
    return this.http.get<ApiResponse<string[]>>(`${this.url}/auditlog/getentitytypes`);
  }

  // ================================================================
  // Canned Responses
  // ================================================================

  getCannedResponses(): Observable<ApiResponse<CannedResponseVM[]>> {
    return this.http.get<ApiResponse<CannedResponseVM[]>>(`${this.url}/cannedresponse/getall`);
  }

  searchCannedResponses(query: string): Observable<ApiResponse<CannedResponseVM[]>> {
    return this.http.get<ApiResponse<CannedResponseVM[]>>(`${this.url}/cannedresponse/search`, {
      params: new HttpParams().set('query', query),
    });
  }

  saveCannedResponse(model: Partial<CannedResponseVM>): Observable<ApiResponse<CannedResponseVM>> {
    return this.http.post<ApiResponse<CannedResponseVM>>(`${this.url}/cannedresponse/save`, model);
  }

  deleteCannedResponse(id: number): Observable<ApiResponse<string>> {
    return this.http.delete<ApiResponse<string>>(`${this.url}/cannedresponse/delete`, {
      params: new HttpParams().set('id', id),
    });
  }

  getCannedCategories(): Observable<ApiResponse<CannedResponseCategoryVM[]>> {
    return this.http.get<ApiResponse<CannedResponseCategoryVM[]>>(`${this.url}/cannedresponse/getcategories`);
  }

  saveCannedCategory(model: Partial<CannedResponseCategoryVM>): Observable<ApiResponse<CannedResponseCategoryVM>> {
    return this.http.post<ApiResponse<CannedResponseCategoryVM>>(`${this.url}/cannedresponse/savecategory`, model);
  }

  // ================================================================
  // Conversation Tags
  // ================================================================

  getConversationTags(): Observable<ApiResponse<ConversationTagVM[]>> {
    return this.http.get<ApiResponse<ConversationTagVM[]>>(`${this.url}/conversationtag/getall`);
  }

  saveConversationTag(model: Partial<ConversationTagVM>): Observable<ApiResponse<ConversationTagVM>> {
    return this.http.post<ApiResponse<ConversationTagVM>>(`${this.url}/conversationtag/save`, model);
  }

  deleteConversationTag(id: number): Observable<ApiResponse<string>> {
    return this.http.delete<ApiResponse<string>>(`${this.url}/conversationtag/delete`, {
      params: new HttpParams().set('id', id),
    });
  }

  getTagsByConversation(conversationId: number): Observable<ApiResponse<ConversationTagVM[]>> {
    return this.http.get<ApiResponse<ConversationTagVM[]>>(`${this.url}/conversationtag/getbyconversation`, {
      params: new HttpParams().set('conversationId', conversationId),
    });
  }

  assignTag(model: ConversationTagMappingVM): Observable<ApiResponse<string>> {
    return this.http.post<ApiResponse<string>>(`${this.url}/conversationtag/assign`, model);
  }

  removeTag(conversationId: number, tagId: number): Observable<ApiResponse<string>> {
    return this.http.delete<ApiResponse<string>>(`${this.url}/conversationtag/remove`, {
      params: new HttpParams().set('conversationId', conversationId).set('tagId', tagId),
    });
  }

  // ================================================================
  // CSAT
  // ================================================================

  getCsatSummary(): Observable<ApiResponse<CsatSummaryVM>> {
    return this.http.get<ApiResponse<CsatSummaryVM>>(`${this.url}/csat/getsummary`);
  }

  getCsatByConversation(conversationId: number): Observable<ApiResponse<CsatSurveyVM>> {
    return this.http.get<ApiResponse<CsatSurveyVM>>(`${this.url}/csat/getbyconversation`, {
      params: new HttpParams().set('conversationId', conversationId),
    });
  }

  // ================================================================
  // Auto-Assignment
  // ================================================================

  getAutoAssignConfig(): Observable<ApiResponse<AutoAssignmentConfigVM>> {
    return this.http.get<ApiResponse<AutoAssignmentConfigVM>>(`${this.url}/autoassignment/getconfig`);
  }

  saveAutoAssignConfig(model: AutoAssignmentConfigVM): Observable<ApiResponse<AutoAssignmentConfigVM>> {
    return this.http.post<ApiResponse<AutoAssignmentConfigVM>>(`${this.url}/autoassignment/saveconfig`, model);
  }

  // ================================================================
  // Transfer
  // ================================================================

  getTransferHistory(conversationId: number): Observable<ApiResponse<TransferHistoryVM[]>> {
    return this.http.get<ApiResponse<TransferHistoryVM[]>>(`${this.url}/transfer/gethistory`, {
      params: new HttpParams().set('conversationId', conversationId),
    });
  }
}
