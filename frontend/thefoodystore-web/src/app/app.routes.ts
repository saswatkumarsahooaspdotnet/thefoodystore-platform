import { Routes } from '@angular/router';
import { authGuard } from './core/guards/auth.guard';
import { roleGuard } from './core/guards/role.guard';

export const routes: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./features/restaurants/restaurants-page').then((m) => m.RestaurantsPage),
  },
  {
    path: 'restaurants/:slug',
    loadComponent: () =>
      import('./features/restaurants/restaurant-detail-page').then((m) => m.RestaurantDetailPage),
  },
  {
    path: 'cart',
    canActivate: [authGuard],
    loadComponent: () =>
      import('./features/orders/cart-page').then((m) => m.CartPage),
  },
  {
    path: 'orders',
    canActivate: [authGuard],
    loadComponent: () =>
      import('./features/orders/orders-page').then((m) => m.OrdersPage),
  },
  {
    path: 'login',
    loadComponent: () =>
      import('./features/auth/login-page').then((m) => m.LoginPage),
  },
  {
    path: 'register',
    loadComponent: () =>
      import('./features/auth/register-page').then((m) => m.RegisterPage),
  },
  {
    path: 'verify-email',
    loadComponent: () =>
      import('./features/auth/verify-email-page').then((m) => m.VerifyEmailPage),
  },
  {
    path: 'account',
    canActivate: [authGuard],
    loadComponent: () =>
      import('./features/auth/account-page').then((m) => m.AccountPage),
  },
  {
    path: 'partner/restaurant',
    canActivate: [roleGuard('RestaurantAdmin')],
    loadComponent: () =>
      import('./features/partner/partner-restaurant-page').then((m) => m.PartnerRestaurantPage),
  },
  { path: '**', redirectTo: '' },
];