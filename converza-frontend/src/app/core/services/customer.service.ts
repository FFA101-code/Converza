import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  ApiResponse,
  ConversationVM,
  CustomerVM,
} from '../models';

@Injectable({ providedIn: 'root' })
export class CustomerService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiUrl}/clientprofile`;

  // ------------------------------------------------------------------
  // Client Info
  // ------------------------------------------------------------------

  getClientInfo(searchBy: string): Observable<ApiResponse<CustomerVM>> {
    const params = new HttpParams().set('searchBy', searchBy);
    return this.http.get<ApiResponse<CustomerVM>>(
      `${this.baseUrl}/getcientinfo`,
      { params }
    );
  }

  saveClientInfo(customer: CustomerVM): Observable<ApiResponse<CustomerVM>> {
    return this.http.post<ApiResponse<CustomerVM>>(
      `${this.baseUrl}/saveclientinfo`,
      customer
    );
  }

  updateClientInfo(customer: CustomerVM): Observable<ApiResponse<CustomerVM>> {
    return this.http.put<ApiResponse<CustomerVM>>(
      `${this.baseUrl}/updateclientinfo`,
      customer
    );
  }

  getCustomerById(id: number): Observable<ApiResponse<CustomerVM>> {
    const params = new HttpParams().set('Id', id);
    return this.http.get<ApiResponse<CustomerVM>>(
      `${this.baseUrl}/getcustomerbyid`,
      { params }
    );
  }

  // ------------------------------------------------------------------
  // Previous Chat
  // ------------------------------------------------------------------

  getPreviousChat(
    clientId: number
  ): Observable<ApiResponse<ConversationVM[]>> {
    const params = new HttpParams().set('clientId', clientId);
    return this.http.get<ApiResponse<ConversationVM[]>>(
      `${this.baseUrl}/getclientpreviouschat`,
      { params }
    );
  }
}
