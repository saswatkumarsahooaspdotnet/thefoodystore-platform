export interface MenuItem{
    id: number;
    menuCategoryId: number;
    name: string;
    description: string;
    price: number;
    isVegetarian: boolean;
    isAvailable: boolean;
}

export interface MenuCategory{
    id: number;
    name: string;
    displayOrder: number;
    items: MenuItem[];
}

export interface CreateMenuCategoryRequest{
    name: string;
    displayOrder: number;
}

export interface CreateMenuItemRequest{
    menuCategoryId: number;
    name: string;
    description: string;
    price: number;
    isVegetarian: boolean;
}