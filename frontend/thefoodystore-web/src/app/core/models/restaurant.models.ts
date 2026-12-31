export interface RestaurantSummary{
    id: number;
    name: string;
    slug: string;
    description: string;
    cuisineName: string;
    city: string;
    minimumOrderAmount: number;
    isOpen: boolean;
}

export interface PagedResult<T>{
    items: T[];
    page: number;
    pageSize: number;
    totalCount: number;
}
export interface Cuisine {
  id: number;
  name: string;
  slug: string;
}

export interface RestaurantDetail {
  id: number;
  name: string;
  slug: string;
  description: string;
  cuisineId: number;
  cuisineName: string;
  city: string;
  minimumOrderAmount: number;
  isOpen: boolean;
}

export interface SaveRestaurantRequest {
  name: string;
  description: string;
  cuisineId: number;
  city: string;
  minimumOrderAmount: number;
  isOpen?: boolean;
}