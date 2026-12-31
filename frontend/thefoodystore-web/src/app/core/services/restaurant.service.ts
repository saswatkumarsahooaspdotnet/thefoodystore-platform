import { HttpClient, HttpParams } from "@angular/common/http";
import { inject, Injectable } from "@angular/core";
import { environment } from "../../../environments/environment";
import { Cuisine, PagedResult, RestaurantDetail, RestaurantSummary, SaveRestaurantRequest } from "../models/restaurant.models";
import { Observable } from "rxjs/internal/Observable";

@Injectable({ providedIn: 'root' })
export class RestaurantService {
    private readonly http = inject(HttpClient);
    private readonly baseUrl = `${environment.apiBaseUrl}/restaurants`;

    getRestaurants(search?: string, page = 1, pageSize = 12): Observable<PagedResult<RestaurantSummary>> {
        let params = new HttpParams().set('page', page).set('pageSize', pageSize);

        if (search && search?.trim().length > 0) {
            params = params.set('search', search.trim());
        }

        return this.http.get<PagedResult<RestaurantSummary>>(this.baseUrl, { params });
    }
    getCuisines(): Observable<Cuisine[]> {
        return this.http.get<Cuisine[]>(`${environment.apiBaseUrl}/cuisines`);
    }

    getBySlug(slug: string): Observable<RestaurantDetail> {
        return this.http.get<RestaurantDetail>(`${this.baseUrl}/${slug}`);
    }

    getMine(): Observable<RestaurantDetail[]> {
        return this.http.get<RestaurantDetail[]>(`${this.baseUrl}/mine`);
    }

    create(payload: SaveRestaurantRequest): Observable<RestaurantDetail> {
        return this.http.post<RestaurantDetail>(this.baseUrl, payload);
    }

    update(id: number, payload: SaveRestaurantRequest): Observable<RestaurantDetail> {
        return this.http.put<RestaurantDetail>(`${this.baseUrl}/${id}`, payload);
    }
}