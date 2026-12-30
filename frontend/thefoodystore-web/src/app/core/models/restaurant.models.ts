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