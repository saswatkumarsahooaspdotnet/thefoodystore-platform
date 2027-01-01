import { Injectable, computed, signal } from '@angular/core';
import { MenuItem } from '../models/menu.models';
import { CartItem } from '../models/order.models';

interface CartState {
  restaurantId: number | null;
  restaurantName: string;
  items: CartItem[];
}

const CART_KEY = 'fs_cart';

@Injectable({ providedIn: 'root' })
export class CartService {
  private readonly _state = signal<CartState>(this.loadCart());

  readonly restaurantId = computed(() => this._state().restaurantId);
  readonly restaurantName = computed(() => this._state().restaurantName);
  readonly items = computed(() => this._state().items);
  readonly itemCount = computed(() => this._state().items.reduce((sum, i) => sum + i.quantity, 0));
  readonly subtotal = computed(() => this._state().items.reduce((sum, i) => sum + i.unitPrice * i.quantity, 0));

  addItem(restaurantId: number, restaurantName: string, menuItem: MenuItem): void {
    const current = this._state();
    let items = current.restaurantId === restaurantId ? [...current.items] : [];

    const existing = items.find((i) => i.menuItemId === menuItem.id);
    if (existing) {
      items = items.map((i) =>
        i.menuItemId === menuItem.id ? { ...i, quantity: i.quantity + 1 } : i
      );
    } else {
      items.push({
        menuItemId: menuItem.id,
        name: menuItem.name,
        unitPrice: menuItem.price,
        quantity: 1,
      });
    }

    this.save({ restaurantId, restaurantName, items });
  }

  updateQuantity(menuItemId: number, delta: number): void {
    const current = this._state();
    const items = current.items
      .map((i) => (i.menuItemId === menuItemId ? { ...i, quantity: i.quantity + delta } : i))
      .filter((i) => i.quantity > 0);

    this.save(
      items.length === 0
        ? { restaurantId: null, restaurantName: '', items: [] }
        : { ...current, items }
    );
  }

  getQuantity(menuItemId: number): number {
    return this._state().items.find((i) => i.menuItemId === menuItemId)?.quantity ?? 0;
  }

  clear(): void {
    this.save({ restaurantId: null, restaurantName: '', items: [] });
  }

  private save(state: CartState): void {
    localStorage.setItem(CART_KEY, JSON.stringify(state));
    this._state.set(state);
  }

  private loadCart(): CartState {
    try {
      const raw = localStorage.getItem(CART_KEY);
      return raw ? (JSON.parse(raw) as CartState) : { restaurantId: null, restaurantName: '', items: [] };
    } catch {
      return { restaurantId: null, restaurantName: '', items: [] };
    }
  }
}