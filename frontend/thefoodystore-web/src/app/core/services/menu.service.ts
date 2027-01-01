import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  CreateMenuCategoryRequest,
  CreateMenuItemRequest,
  MenuCategory,
  MenuItem,
} from '../models/menu.models';

@Injectable({ providedIn: 'root' })
export class MenuService {
  private readonly http = inject(HttpClient);

  getMenu(restaurantId: number): Observable<MenuCategory[]> {
    return this.http.get<MenuCategory[]>(
      `${environment.apiBaseUrl}/restaurants/${restaurantId}/menu`
    );
  }

  createCategory(restaurantId: number, payload: CreateMenuCategoryRequest): Observable<MenuCategory> {
    return this.http.post<MenuCategory>(
      `${environment.apiBaseUrl}/restaurants/${restaurantId}/menu/categories`,
      payload
    );
  }

  createItem(restaurantId: number, payload: CreateMenuItemRequest): Observable<MenuItem> {
    return this.http.post<MenuItem>(
      `${environment.apiBaseUrl}/restaurants/${restaurantId}/menu/items`,
      payload
    );
  }

  setAvailability(restaurantId: number, itemId: number, isAvailable: boolean): Observable<void> {
    return this.http.patch<void>(
      `${environment.apiBaseUrl}/restaurants/${restaurantId}/menu/items/${itemId}/availability`,
      { isAvailable }
    );
  }
}