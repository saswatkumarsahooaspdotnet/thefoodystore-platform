import { CurrencyPipe } from '@angular/common';
import { Component, OnInit, inject, signal } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { MenuCategory, MenuItem } from '../../core/models/menu.models';
import { RestaurantDetail } from '../../core/models/restaurant.models';
import { CartService } from '../../core/services/cart.service';
import { MenuService } from '../../core/services/menu.service';
import { RestaurantService } from '../../core/services/restaurant.service';

@Component({
  selector: 'app-restaurant-detail-page',
  standalone: true,
  imports: [CurrencyPipe, RouterLink],
  template: `
    <a routerLink="/" class="back-link">&larr; Back to restaurants</a>
    @if (loading()) {
      <div class="state-box">Loading restaurant...</div>
    } @else if (error()) {
      <div class="state-box error">{{ error() }}</div>
    } @else if (restaurant()) {
      <section class="detail-card">
        <div class="meta">
          <span class="cuisine">{{ restaurant()!.cuisineName }}</span>
          <span class="status" [class.open]="restaurant()!.isOpen">
            {{ restaurant()!.isOpen ? 'Open now' : 'Closed' }}
          </span>
        </div>
        <h1>{{ restaurant()!.name }}</h1>
        <p>{{ restaurant()!.description }}</p>
        <p class="info">
          <strong>City:</strong> {{ restaurant()!.city }} &middot;
          <strong>Min order:</strong> {{ restaurant()!.minimumOrderAmount | currency:'INR':'symbol':'1.0-0' }}
        </p>
      </section>

      <section class="menu-section">
        <h2>Menu</h2>
        @if (menu().length === 0) {
          <div class="state-box">No menu items published yet.</div>
        } @else {
          @for (cat of menu(); track cat.id) {
            <div class="category-block">
              <h3>{{ cat.name }}</h3>
              @if (cat.items.length === 0) {
                <p class="empty-cat">No items in this category yet.</p>
              } @else {
                <div class="item-list">
                  @for (item of cat.items; track item.id) {
                    <article class="menu-item" [class.unavailable]="!item.isAvailable">
                      <div>
                        <div class="item-title">
                          <span class="diet-badge" [class.veg]="item.isVegetarian">
                            {{ item.isVegetarian ? 'VEG' : 'NON-VEG' }}
                          </span>
                          <strong>{{ item.name }}</strong>
                          @if (!item.isAvailable) {
                            <span class="oos-badge">Out of stock</span>
                          }
                        </div>
                        <p class="item-desc">{{ item.description }}</p>
                      </div>
                      <div class="item-actions">
                        <span class="item-price">{{ item.price | currency:'INR':'symbol':'1.0-0' }}</span>
                        @if (item.isAvailable && restaurant()!.isOpen) {
                          @if (cart.getQuantity(item.id) === 0) {
                            <button type="button" class="add-btn" (click)="add(item)">Add</button>
                          } @else {
                            <div class="qty-box">
                              <button type="button" (click)="cart.updateQuantity(item.id, -1)">-</button>
                              <span>{{ cart.getQuantity(item.id) }}</span>
                              <button type="button" (click)="add(item)">+</button>
                            </div>
                          }
                        }
                      </div>
                    </article>
                  }
                </div>
              }
            </div>
          }
        }
      </section>

      @if (cart.itemCount() > 0) {
        <div class="cart-bar">
          <span>{{ cart.itemCount() }} item(s) &middot; {{ cart.subtotal() | currency:'INR':'symbol':'1.0-0' }}</span>
          <a routerLink="/cart" class="checkout-link">View Cart &rarr;</a>
        </div>
      }
    }
  `,
  styles: [`
    .back-link { display: inline-block; margin-bottom: 1rem; color: var(--accent); text-decoration: none; font-weight: 600; }
    .detail-card { background: var(--surface); border: 1px solid var(--border); border-radius: 14px; padding: 1.5rem; margin-bottom: 1.5rem; }
    .meta { display: flex; justify-content: space-between; margin-bottom: 0.5rem; font-size: 0.9rem; }
    .cuisine { color: var(--accent); font-weight: 600; }
    .status { padding: 0.2rem 0.6rem; border-radius: 999px; background: #f1f5f9; }
    .status.open { background: #dcfce7; color: #166534; }
    .menu-section h2 { margin: 0 0 1rem; }
    .category-block { margin-bottom: 1.5rem; }
    .category-block h3 { margin: 0 0 0.75rem; font-size: 1.1rem; }
    .item-list { display: flex; flex-direction: column; gap: 0.75rem; }
    .menu-item { display: flex; justify-content: space-between; align-items: center; gap: 1rem; background: var(--surface); border: 1px solid var(--border); border-radius: 12px; padding: 1rem; }
    .menu-item.unavailable { opacity: 0.65; }
    .item-title { display: flex; align-items: center; gap: 0.5rem; flex-wrap: wrap; }
    .diet-badge { font-size: 0.7rem; font-weight: 700; padding: 0.15rem 0.45rem; border-radius: 4px; background: #fee2e2; color: #991b1b; }
    .diet-badge.veg { background: #dcfce7; color: #166534; }
    .oos-badge { font-size: 0.75rem; padding: 0.15rem 0.5rem; border-radius: 999px; background: #f1f5f9; color: #475569; }
    .item-desc { margin: 0.35rem 0 0; color: var(--text-muted); font-size: 0.9rem; }
    .item-actions { display: flex; align-items: center; gap: 0.75rem; }
    .item-price { font-weight: 700; white-space: nowrap; }
    .add-btn, .qty-box button { min-height: 36px; min-width: 36px; padding: 0 0.85rem; border: 1px solid var(--accent); border-radius: 8px; background: var(--surface); color: var(--accent); font-weight: 700; cursor: pointer; }
    .qty-box { display: flex; align-items: center; gap: 0.5rem; }
    .cart-bar { margin-top: 1.5rem; padding: 1rem 1.25rem; border-radius: 12px; background: var(--accent); color: #fff; display: flex; justify-content: space-between; align-items: center; font-weight: 600; }
    .checkout-link { color: #fff; text-decoration: none; border: 1px solid rgba(255,255,255,0.5); padding: 0.4rem 0.85rem; border-radius: 8px; }
    .empty-cat, .state-box { color: var(--text-muted); }
  `],
})
export class RestaurantDetailPage implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly restaurantService = inject(RestaurantService);
  private readonly menuService = inject(MenuService);
  readonly cart = inject(CartService);

  readonly restaurant = signal<RestaurantDetail | null>(null);
  readonly menu = signal<MenuCategory[]>([]);
  readonly loading = signal(true);
  readonly error = signal<string | null>(null);

  ngOnInit(): void {
    const slug = this.route.snapshot.paramMap.get('slug') ?? '';
    this.restaurantService.getBySlug(slug).subscribe({
      next: (r) => {
        this.restaurant.set(r);
        this.loading.set(false);
        this.menuService.getMenu(r.id).subscribe({
          next: (categories) => this.menu.set(categories),
        });
      },
      error: () => {
        this.error.set('Restaurant not found.');
        this.loading.set(false);
      },
    });
  }

  add(item: MenuItem): void {
    const r = this.restaurant();
    if (!r) return;
    this.cart.addItem(r.id, r.name, item);
  }
}