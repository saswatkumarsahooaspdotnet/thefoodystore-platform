import { Routes } from '@angular/router';

export const routes: Routes = [
    {
        path: '',
        loadComponent: () => 
        import('./features/restaurants/restaurants-page').then(m => m.RestaurantsPage),
    },
    {path: '**', redirectTo: ''},
];
