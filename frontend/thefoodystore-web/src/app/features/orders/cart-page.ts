import { CurrencyPipe } from '@angular/common';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { Address } from '../../core/models/address.models';
import { AddressService } from '../../core/services/address.service';
import { CartService } from '../../core/services/cart.service';
import { OrderService } from '../../core/services/order.service';

@Component({
  selector: 'app-cart-page',
  standalone: true,
  imports: [CurrencyPipe, FormsModule, RouterLink],
  template: `
    <section class="auth-card">
      <h1>Your Cart</h1>
      @if (cart.itemCount() === 0) {
        <p class="subtitle">Your cart is empty. <a routerLink="/">Browse restaurants</a></p>
      } @else {
        <p class="subtitle">Ordering from <strong>{{ cart.restaurantName() }}</strong></p>

        @if (error()) { <div class="alert" role="alert">{{ error() }}</div> }

        <div class="cart-items">
          @for (item of cart.items(); track item.menuItemId) {
            <div class="cart-row">
              <div>
                <strong>{{ item.name }}</strong>
                <div class="subtitle">{{ item.unitPrice | currency:'INR':'symbol':'1.0-0' }} each</div>
              </div>
              <div class="qty-controls">
                <button type="button" (click)="cart.updateQuantity(item.menuItemId, -1)">-</button>
                <span>{{ item.quantity }}</span>
                <button type="button" (click)="cart.updateQuantity(item.menuItemId, 1)">+</button>
              </div>
            </div>
          }
        </div>

        <p><strong>Subtotal:</strong> {{ cart.subtotal() | currency:'INR':'symbol':'1.0-0' }} <span class="subtitle">(Delivery &amp; 5% tax calculated by server)</span></p>

        @if (addresses().length === 0) {
          <p class="alert">Please <a routerLink="/account">save a delivery address</a> before placing an order.</p>
        } @else {
          <label for="addr-select">Delivery Address</label>
          <select id="addr-select" [(ngModel)]="selectedAddressId">
            @for (a of addresses(); track a.id) {
              <option [ngValue]="a.id">{{ a.label }} - {{ a.line1 }}, {{ a.city }}</option>
            }
          </select>

          <button type="button" class="place-btn" (click)="placeOrder()" [disabled]="placing()">
            {{ placing() ? 'Placing Order...' : 'Place Order' }}
          </button>
        }
      }
    </section>
  `,
  styleUrl: '../auth/auth-form.scss',
  styles: [`
    .cart-items { display: flex; flex-direction: column; gap: 0.75rem; margin-bottom: 1rem; }
    .cart-row { display: flex; justify-content: space-between; align-items: center; padding-bottom: 0.5rem; border-bottom: 1px solid var(--border); }
    .qty-controls { display: flex; align-items: center; gap: 0.5rem; }
    .qty-controls button { min-height: 36px; min-width: 36px; border: 1px solid var(--border); border-radius: 8px; background: var(--surface); cursor: pointer; }
    select { width: 100%; min-height: 44px; margin: 0.4rem 0 1rem; padding: 0 0.75rem; border: 1px solid var(--border); border-radius: 10px; }
    .place-btn { width: 100%; min-height: 44px; border: none; border-radius: 10px; background: var(--accent); color: #fff; font-weight: 700; cursor: pointer; }
  `],
})
export class CartPage implements OnInit {
  readonly cart = inject(CartService);
  private readonly addressService = inject(AddressService);
  private readonly orderService = inject(OrderService);
  private readonly router = inject(Router);

  readonly addresses = signal<Address[]>([]);
  readonly placing = signal(false);
  readonly error = signal<string | null>(null);
  selectedAddressId = 0;

  ngOnInit(): void {
    this.addressService.getMine().subscribe({
      next: (list) => {
        this.addresses.set(list);
        const def = list.find((a) => a.isDefault) ?? list[0];
        if (def) this.selectedAddressId = def.id;
      },
    });
  }

  placeOrder(): void {
    const restaurantId = this.cart.restaurantId();
    if (!restaurantId || !this.selectedAddressId) return;

    this.placing.set(true);
    this.error.set(null);

    this.orderService.placeOrder({
      restaurantId,
      addressId: this.selectedAddressId,
      idempotencyKey: crypto.randomUUID(),
      items: this.cart.items().map((i) => ({ menuItemId: i.menuItemId, quantity: i.quantity })),
    }).subscribe({
      next: () => {
        this.cart.clear();
        this.placing.set(false);
        this.router.navigateByUrl('/orders');
      },
      error: (err) => {
        this.error.set(err?.error?.title ?? 'Could not place order.');
        this.placing.set(false);
      },
    });
  }
}