import { HttpClient } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { environment } from '../../../environments/environment';
import { UserProfile } from '../../core/models/auth.models';
import { AuthService } from '../../core/services/auth.service';

@Component({
  selector: 'app-account-page',
  standalone: true,
  template: `
    <section class="auth-card">
      <h1>My Account</h1>
      @if (profile()) {
        <p><strong>Name:</strong> {{ profile()!.fullName }}</p>
        <p><strong>Email:</strong> {{ profile()!.email }}</p>
        <p><strong>Roles:</strong> {{ profile()!.roles.join(', ') }}</p>
      } @else {
        <p>Loading profile...</p>
      }
      <button type="button" (click)="auth.logout()">Sign out</button>
    </section>
  `,
  styleUrl: './auth-form.scss',
})
export class AccountPage implements OnInit {
  readonly auth = inject(AuthService);
  private readonly http = inject(HttpClient);
  readonly profile = signal<UserProfile | null>(null);

  ngOnInit(): void {
    this.http.get<UserProfile>(`${environment.apiBaseUrl}/auth/me`).subscribe({
      next: (p) => this.profile.set(p),
    });
  }
}