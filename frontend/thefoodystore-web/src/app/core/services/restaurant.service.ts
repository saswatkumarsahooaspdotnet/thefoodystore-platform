import { HttpClient, HttpParams } from "@angular/common/http";
import { inject, Injectable } from "@angular/core";
import { environment } from "../../../environments/environment";
import { PagedResult, RestaurantSummary } from "../models/restaurant.models";
import { Observable } from "rxjs/internal/Observable";

@Injectable({providedIn: 'root'})
export class RestaurantService{
    private readonly http = inject(HttpClient);
    private readonly baseUrl = `${environment.apiBaseUrl}/restaurants`;

    getRestaurants(search?: string, page = 1, pageSize = 12): Observable<PagedResult<RestaurantSummary>>{
        let params = new HttpParams().set('page', page).set('pageSize', pageSize);

        if (search && search?.trim().length > 0) {
            params = params.set('search', search.trim());
        }

        return this.http.get<PagedResult<RestaurantSummary>>(this.baseUrl, { params });
    }
}