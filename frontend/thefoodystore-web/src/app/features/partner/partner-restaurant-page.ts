import { CurrencyPipe } from '@angular/common';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MenuCategory } from '../../core/models/menu.models';
import { Cuisine, RestaurantDetail } from '../../core/models/restaurant.models';
import { MenuService } from '../../core/services/menu.service';
import { RestaurantService } from '../../core/services/restaurant.service';

@Component({
  selector: 'app-partner-restaurant-page',
  standalone: true,
  imports: [CurrencyPipe, ReactiveFormsModule],
  template: `
    <section class="auth-card">
      <h1>Partner Restaurant</h1>
      <p class="subtitle">{{ editingId() ? 'Update your restaurant profile & status.' : 'Create your restaurant listing.' }}</p>

      @if (message()) { <div class="ok-box">{{ message() }}</div> }

      <form [formGroup]="form" (ngSubmit)="save()">
        <label for="r-name">Restaurant Name</label>
        <input id="r-name" formControlName="name" />

        <label for="r-desc">Description</label>
        <input id="r-desc" formControlName="description" />

        <label for="r-cuisine">Cuisine</label>
        <select id="r-cuisine" formControlName="cuisineId">
          @for (c of cuisines(); track c.id) {
            <option [ngValue]="c.id">{{ c.name }}</option>
          }
        </select>

        <label for="r-city">City</label>
        <input id="r-city" formControlName="city" />

        <label for="r-min">Minimum Order Amount (INR)</label>
        <input id="r-min" type="number" formControlName="minimumOrderAmount" />

        @if (editingId()) {
          <label><input type="checkbox" formControlName="isOpen" /> Currently Open</label>
        }

        <button type="submit" [disabled]="saving()">{{ saving() ? 'Saving...' : 'Save Restaurant' }}</button>
      </form>
    </section>

    @if (editingId()) {
      <section class="auth-card">
        <h2>Menu Management</h2>

        <form [formGroup]="categoryForm" (ngSubmit)="addCategory()">
          <label for="cat-name">New Category Name</label>
          <input id="cat-name" formControlName="name" placeholder="e.g. Starters, Main Course" />
          <button type="submit">Add Category</button>
        </form>

        @if (menu().length > 0) {
          <form [formGroup]="itemForm" (ngSubmit)="addItem()" class="mt">
            <label for="item-cat">Category</label>
            <select id="item-cat" formControlName="menuCategoryId">
              @for (c of menu(); track c.id) {
                <option [ngValue]="c.id">{{ c.name }}</option>
              }
            </select>

            <label for="item-name">Dish Name</label>
            <input id="item-name" formControlName="name" />

            <label for="item-desc">Description</label>
            <input id="item-desc" formControlName="description" />

            <label for="item-price">Price (INR)</label>
            <input id="item-price" type="number" formControlName="price" />

            <label><input type="checkbox" formControlName="isVegetarian" /> Vegetarian</label>
            <button type="submit">Add Menu Item</button>
          </form>

          <div class="menu-list mt">
            @for (cat of menu(); track cat.id) {
              <h3>{{ cat.name }}</h3>
              @for (item of cat.items; track item.id) {
                <div class="menu-row">
                  <div>
                    <strong>{{ item.name }}</strong> &middot; {{ item.price | currency:'INR':'symbol':'1.0-0' }}
                    <div class="subtitle">{{ item.isAvailable ? 'Available' : 'Out of stock' }}</div>
                  </div>
                  <button type="button" (click)="toggleAvailability(item.id, !item.isAvailable)">
                    {{ item.isAvailable ? 'Mark Out of Stock' : 'Mark Available' }}
                  </button>
                </div>
              }
            }
          </div>
        }
      </section>
    }
  `,
  styleUrl: '../auth/auth-form.scss',
  styles: [`
    .ok-box { padding: 0.75rem; margin-bottom: 1rem; background: #dcfce7; color: #166534; border-radius: 10px; }
    .mt { margin-top: 1.5rem; }
    .menu-row { display: flex; justify-content: space-between; align-items: center; gap: 0.75rem; padding: 0.65rem 0; border-bottom: 1px solid var(--border); }
  `],
})
export class PartnerRestaurantPage implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly restaurantService = inject(RestaurantService);
  private readonly menuService = inject(MenuService);

  readonly cuisines = signal<Cuisine[]>([]);
  readonly editingId = signal<number | null>(null);
  readonly saving = signal(false);
  readonly message = signal<string | null>(null);
  readonly menu = signal<MenuCategory[]>([]);

  readonly form = this.fb.nonNullable.group({
    name: ['', [Validators.required]],
    description: [''],
    cuisineId: [1, [Validators.required]],
    city: ['', [Validators.required]],
    minimumOrderAmount: [100, [Validators.required, Validators.min(0)]],
    isOpen: [true],
  });

  readonly categoryForm = this.fb.nonNullable.group({
    name: ['', [Validators.required, Validators.maxLength(80)]],
    displayOrder: [1],
  });

  readonly itemForm = this.fb.nonNullable.group({
    menuCategoryId: [0, [Validators.required, Validators.min(1)]],
    name: ['', [Validators.required, Validators.maxLength(120)]],
    description: [''],
    price: [100, [Validators.required, Validators.min(1)]],
    isVegetarian: [true],
  });

  ngOnInit(): void {
    this.restaurantService.getCuisines().subscribe({ next: (c) => this.cuisines.set(c) });
    this.restaurantService.getMine().subscribe({
      next: (list: RestaurantDetail[]) => {
        if (list.length > 0) {
          const r = list[0];
          this.editingId.set(r.id);
          this.form.patchValue(r);
          this.loadMenu(r.id);
        }
      },
    });
  }

  save(): void {
    if (this.form.invalid) return;
    this.saving.set(true);
    this.message.set(null);

    const payload = this.form.getRawValue();
    const id = this.editingId();
    const req$ = id ? this.restaurantService.update(id, payload) : this.restaurantService.create(payload);

    req$.subscribe({
      next: (saved) => {
        this.editingId.set(saved.id);
        this.saving.set(false);
        this.message.set('Restaurant saved successfully!');
        this.loadMenu(saved.id);
      },
      error: () => this.saving.set(false),
    });
  }

  loadMenu(restaurantId: number): void {
    this.menuService.getMenu(restaurantId).subscribe({
      next: (categories) => {
        this.menu.set(categories);
        if (categories.length > 0 && this.itemForm.controls.menuCategoryId.value === 0) {
          this.itemForm.patchValue({ menuCategoryId: categories[0].id });
        }
      },
    });
  }

  addCategory(): void {
    const id = this.editingId();
    if (!id || this.categoryForm.invalid) return;
    this.menuService.createCategory(id, this.categoryForm.getRawValue()).subscribe({
      next: () => {
        this.categoryForm.reset({ name: '', displayOrder: 1 });
        this.loadMenu(id);
      },
    });
  }

  addItem(): void {
    const id = this.editingId();
    if (!id || this.itemForm.invalid) return;
    this.menuService.createItem(id, this.itemForm.getRawValue()).subscribe({
      next: () => {
        this.itemForm.patchValue({ name: '', description: '', price: 100 });
        this.loadMenu(id);
      },
    });
  }

  toggleAvailability(itemId: number, isAvailable: boolean): void {
    const id = this.editingId();
    if (!id) return;
    this.menuService.setAvailability(id, itemId, isAvailable).subscribe({
      next: () => this.loadMenu(id),
    });
  }
}