import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Address, CreateAddressRequest } from '../models/address.models';

@Injectable({ providedIn: 'root' })
export class AddressService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiBaseUrl}/addresses`;

  getMine(): Observable<Address[]> {
    return this.http.get<Address[]>(this.baseUrl);
  }

  create(payload: CreateAddressRequest): Observable<Address> {
    return this.http.post<Address>(this.baseUrl, payload);
  }

  setDefault(id: number): Observable<void> {
    return this.http.patch<void>(`${this.baseUrl}/${id}/default`, {});
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}