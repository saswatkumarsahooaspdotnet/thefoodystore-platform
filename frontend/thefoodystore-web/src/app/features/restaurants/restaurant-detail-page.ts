import { CurrencyPipe } from '@angular/common';
import { Component, OnInit, inject, signal } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { RestaurantDetail } from '../../core/models/restaurant.models';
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
        <p class="hint">Menu items will appear here in Phase 4.</p>
      </section>
    }
  `,
  styles: [`
    .back-link { display: inline-block; margin-bottom: 1rem; color: var(--accent); text-decoration: none; font-weight: 600; }
    .detail-card { background: var(--surface); border: 1px solid var(--border); border-radius: 14px; padding: 1.5rem; }
    .meta { display: flex; justify-content: space-between; margin-bottom: 0.5rem; font-size: 0.9rem; }
    .cuisine { color: var(--accent); font-weight: 600; }
    .status { padding: 0.2rem 0.6rem; border-radius: 999px; background: #f1f5f9; }
    .status.open { background: #dcfce7; color: #166534; }
    .hint { margin-top: 1rem; color: var(--text-muted); font-size: 0.9rem; }
  `],
})
export class RestaurantDetailPage implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly restaurantService = inject(RestaurantService);

  readonly restaurant = signal<RestaurantDetail | null>(null);
  readonly loading = signal(true);
  readonly error = signal<string | null>(null);

  ngOnInit(): void {
    const slug = this.route.snapshot.paramMap.get('slug') ?? '';
    this.restaurantService.getBySlug(slug).subscribe({
      next: (r) => {
        this.restaurant.set(r);
        this.loading.set(false);
      },
      error: () => {
        this.error.set('Restaurant not found.');
        this.loading.set(false);
      },
    });
  }
}