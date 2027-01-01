import { CurrencyPipe, DatePipe } from '@angular/common';
import { Component, OnInit, inject, signal } from '@angular/core';
import { Order } from '../../core/models/order.models';
import { OrderService } from '../../core/services/order.service';

@Component({
  selector: 'app-orders-page',
  standalone: true,
  imports: [CurrencyPipe, DatePipe],
  template: `
    <h1>My Orders</h1>
    @if (loading()) {
      <div class="state-box">Loading orders...</div>
    } @else if (orders().length === 0) {
      <div class="state-box">You haven't placed any orders yet.</div>
    } @else {
      <div class="orders-list">
        @for (o of orders(); track o.id) {
          <article class="order-card">
            <div class="order-head">
              <strong>{{ o.restaurantName }}</strong>
              <span class="status-pill">{{ o.status }}</span>
            </div>
            <p class="meta">{{ o.createdAtUtc | date:'medium' }} &middot; {{ o.deliveryAddress }}</p>
            <ul>
              @for (item of o.items; track item.menuItemId) {
                <li>{{ item.quantity }}x {{ item.itemName }} ({{ item.lineTotal | currency:'INR':'symbol':'1.0-0' }})</li>
              }
            </ul>
            <div class="totals">
              Subtotal: {{ o.subtotalAmount | currency:'INR':'symbol':'1.0-0' }} &middot;
              Delivery: {{ o.deliveryFee | currency:'INR':'symbol':'1.0-0' }} &middot;
              Tax: {{ o.taxAmount | currency:'INR':'symbol':'1.0-0' }} &middot;
              <strong>Total: {{ o.totalAmount | currency:'INR':'symbol':'1.0-0' }}</strong>
            </div>
          </article>
        }
      </div>
    }
  `,
  styles: [`
    .orders-list { display: flex; flex-direction: column; gap: 1rem; }
    .order-card { background: var(--surface); border: 1px solid var(--border); border-radius: 14px; padding: 1.25rem; }
    .order-head { display: flex; justify-content: space-between; align-items: center; }
    .status-pill { padding: 0.2rem 0.65rem; border-radius: 999px; background: #dcfce7; color: #166534; font-size: 0.8rem; font-weight: 600; }
    .meta { color: var(--text-muted); font-size: 0.88rem; }
    .totals { margin-top: 0.75rem; padding-top: 0.75rem; border-top: 1px solid var(--border); font-size: 0.92rem; }
  `],
})
export class OrdersPage implements OnInit {
  private readonly orderService = inject(OrderService);
  readonly orders = signal<Order[]>([]);
  readonly loading = signal(true);

  ngOnInit(): void {
    this.orderService.getMyOrders().subscribe({
      next: (list) => {
        this.orders.set(list);
        this.loading.set(false);
      },
      error: () => this.loading.set(false),
    });
  }
}