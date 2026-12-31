import { Component, OnInit, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Cuisine, RestaurantDetail } from '../../core/models/restaurant.models';
import { RestaurantService } from '../../core/services/restaurant.service';

@Component({
  selector: 'app-partner-restaurant-page',
  standalone: true,
  imports: [ReactiveFormsModule],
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
  `,
  styleUrl: '../auth/auth-form.scss',
  styles: [`.ok-box { padding: 0.75rem; margin-bottom: 1rem; background: #dcfce7; color: #166534; border-radius: 10px; }`],
})
export class PartnerRestaurantPage implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly restaurantService = inject(RestaurantService);

  readonly cuisines = signal<Cuisine[]>([]);
  readonly editingId = signal<number | null>(null);
  readonly saving = signal(false);
  readonly message = signal<string | null>(null);

  readonly form = this.fb.nonNullable.group({
    name: ['', [Validators.required]],
    description: [''],
    cuisineId: [1, [Validators.required]],
    city: ['', [Validators.required]],
    minimumOrderAmount: [100, [Validators.required, Validators.min(0)]],
    isOpen: [true],
  });

  ngOnInit(): void {
    this.restaurantService.getCuisines().subscribe({ next: (c) => this.cuisines.set(c) });
    this.restaurantService.getMine().subscribe({
      next: (list: RestaurantDetail[]) => {
        if (list.length > 0) {
          const r = list[0];
          this.editingId.set(r.id);
          this.form.patchValue(r);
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
      },
      error: () => this.saving.set(false),
    });
  }
}