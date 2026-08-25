import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  ApiResponse,
  ConversationsCountVM,
  ConversationVM,
  MessageViewModel,
  PagedResponse,
  PaginationFilter,
  UploadDocumentsVM,
} from '../models';

@Injectable({ providedIn: 'root' })
export class ChatService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiUrl}/chat`;

  // ------------------------------------------------------------------
  // Conversations
  // ------------------------------------------------------------------

  getConversations(
    filter: PaginationFilter
  ): Observable<PagedResponse<MessageViewModel[]>> {
    const params = this.buildPaginationParams(filter);
    return this.http.get<PagedResponse<MessageViewModel[]>>(
      `${this.baseUrl}/getconversations`,
      { params }
    );
  }

  getConversationsByUid(
    conversationUId: string,
    pageNumber: number,
    pageSize: number,
    agentId?: number
  ): Observable<PagedResponse<ConversationVM[]>> {
    let params = new HttpParams()
      .set('conversationUId', conversationUId)
      .set('pageNumber', pageNumber)
      .set('pageSize', pageSize);

    if (agentId !== undefined && agentId !== null) {
      params = params.set('agentId', agentId);
    }

    return this.http.get<PagedResponse<ConversationVM[]>>(
      `${this.baseUrl}/getconversationsbyuid`,
      { params }
    );
  }

  getConversationsCount(
    userId: number,
    isAdmin: boolean
  ): Observable<ApiResponse<ConversationsCountVM[]>> {
    const params = new HttpParams()
      .set('userId', userId)
      .set('isAdmin', isAdmin);
    return this.http.get<ApiResponse<ConversationsCountVM[]>>(
      `${this.baseUrl}/getconversationscount`,
      { params }
    );
  }

  updateConversationStatus(
    conversationUId: string,
    status: number
  ): Observable<ApiResponse<ConversationVM>> {
    const params = new HttpParams()
      .set('conversationUId', conversationUId)
      .set('status', status);
    return this.http.put<ApiResponse<ConversationVM>>(
      `${this.baseUrl}/updateconversationstatus`,
      null,
      { params }
    );
  }

  // ------------------------------------------------------------------
  // File operations
  // ------------------------------------------------------------------

  uploadFiles(
    conversationUId: string,
    files: File[]
  ): Observable<ApiResponse<UploadDocumentsVM[]>> {
    const formData = new FormData();
    files.forEach((file) => formData.append('files', file, file.name));

    const params = new HttpParams().set('conversationUId', conversationUId);

    return this.http.post<ApiResponse<UploadDocumentsVM[]>>(
      `${this.baseUrl}/uploadfiles`,
      formData,
      { params }
    );
  }

  downloadFile(fileName: string): Observable<ApiResponse<string>> {
    const params = new HttpParams().set('fileName', fileName);
    return this.http.get<ApiResponse<string>>(
      `${this.baseUrl}/downloadfile`,
      { params }
    );
  }

  // ------------------------------------------------------------------
  // Helpers
  // ------------------------------------------------------------------

  private buildPaginationParams(filter: PaginationFilter): HttpParams {
    let params = new HttpParams()
      .set('pageNumber', filter.pageNumber)
      .set('pageSize', filter.pageSize);

    if (filter.agentId !== undefined && filter.agentId !== null) {
      params = params.set('agentId', filter.agentId);
    }
    if (filter.isAdmin !== undefined && filter.isAdmin !== null) {
      params = params.set('isAdmin', filter.isAdmin);
    }
    if (filter.status !== undefined && filter.status !== null) {
      params = params.set('status', filter.status);
    }
    if (filter.conversationUId) {
      params = params.set('conversationUId', filter.conversationUId);
    }

    return params;
  }
}
