import { CurrencyPipe } from '@angular/common';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { RestaurantSummary } from '../../core/models/restaurant.models';
import { RestaurantService } from '../../core/services/restaurant.service';

@Component({
  selector: 'app-restaurants-page',
  standalone: true,
  imports: [CurrencyPipe, FormsModule, RouterLink],
  templateUrl: './restaurants-page.html',
  styleUrl: './restaurants-page.scss',
})
export class RestaurantsPage implements OnInit {
  private readonly restaurantService = inject(RestaurantService);

  readonly restaurants = signal<RestaurantSummary[]>([]);
  readonly loading = signal(true);
  readonly error = signal<string | null>(null);
  searchTerm = '';

  ngOnInit(): void {
    this.loadRestaurants();
  }

  loadRestaurants(): void {
    this.loading.set(true);
    this.error.set(null);

    this.restaurantService.getRestaurants(this.searchTerm).subscribe({
      next: (result) => {
        this.restaurants.set(result.items);
        this.loading.set(false);
      },
      error: () => {
        this.error.set('Could not load restaurants. Make sure the backend API is running.');
        this.loading.set(false);
      },
    });
  }
}