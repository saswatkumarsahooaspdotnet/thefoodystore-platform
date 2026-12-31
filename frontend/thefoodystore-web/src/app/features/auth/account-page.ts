import { HttpClient } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { environment } from '../../../environments/environment';
import { Address } from '../../core/models/address.models';
import { UserProfile } from '../../core/models/auth.models';
import { AddressService } from '../../core/services/address.service';
import { AuthService } from '../../core/services/auth.service';

@Component({
  selector: 'app-account-page',
  standalone: true,
  imports: [ReactiveFormsModule],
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

    <section class="auth-card">
      <h2>Saved Addresses</h2>
      @if (addresses().length === 0) {
        <p class="subtitle">No saved addresses yet.</p>
      } @else {
        <div class="address-list">
          @for (a of addresses(); track a.id) {
            <div class="address-item">
              <div>
                <strong>{{ a.label }}</strong>
                @if (a.isDefault) { <span class="badge">Default</span> }
                <div>{{ a.line1 }}, {{ a.city }} - {{ a.postalCode }}</div>
              </div>
              <div class="actions">
                @if (!a.isDefault) {
                  <button type="button" (click)="setDefault(a.id)">Make Default</button>
                }
                <button type="button" (click)="remove(a.id)">Delete</button>
              </div>
            </div>
          }
        </div>
      }

      <form [formGroup]="addressForm" (ngSubmit)="addAddress()">
        <label for="addr-label">Label (e.g. Home, Work)</label>
        <input id="addr-label" formControlName="label" />
        <label for="addr-line1">Street / Area</label>
        <input id="addr-line1" formControlName="line1" />
        <label for="addr-city">City</label>
        <input id="addr-city" formControlName="city" />
        <label for="addr-zip">Postal Code</label>
        <input id="addr-zip" formControlName="postalCode" />
        <button type="submit" [disabled]="saving()">{{ saving() ? 'Saving...' : 'Add Address' }}</button>
      </form>
    </section>
  `,
  styleUrl: './auth-form.scss',
  styles: [`
    .address-list { display: flex; flex-direction: column; gap: 0.75rem; margin-bottom: 1.25rem; }
    .address-item { border: 1px solid var(--border); border-radius: 10px; padding: 0.75rem; display: flex; justify-content: space-between; gap: 0.5rem; align-items: center; }
    .badge { margin-left: 0.4rem; padding: 0.15rem 0.5rem; border-radius: 999px; background: #dcfce7; color: #166534; font-size: 0.75rem; }
    .actions { display: flex; gap: 0.4rem; }
  `],
})
export class AccountPage implements OnInit {
  readonly auth = inject(AuthService);
  private readonly http = inject(HttpClient);
  private readonly addressService = inject(AddressService);
  private readonly fb = inject(FormBuilder);

  readonly profile = signal<UserProfile | null>(null);
  readonly addresses = signal<Address[]>([]);
  readonly saving = signal(false);

  readonly addressForm = this.fb.nonNullable.group({
    label: ['Home', [Validators.required, Validators.maxLength(50)]],
    line1: ['', [Validators.required, Validators.maxLength(200)]],
    city: ['', [Validators.required, Validators.maxLength(80)]],
    postalCode: ['', [Validators.required, Validators.maxLength(20)]],
    isDefault: [true],
  });

  ngOnInit(): void {
    this.http.get<UserProfile>(`${environment.apiBaseUrl}/auth/me`).subscribe({
      next: (p) => this.profile.set(p),
    });
    this.loadAddresses();
  }

  loadAddresses(): void {
    this.addressService.getMine().subscribe({ next: (list) => this.addresses.set(list) });
  }

  addAddress(): void {
    if (this.addressForm.invalid) return;
    this.saving.set(true);
    this.addressService.create(this.addressForm.getRawValue()).subscribe({
      next: () => {
        this.addressForm.reset({ label: 'Home', line1: '', city: '', postalCode: '', isDefault: false });
        this.saving.set(false);
        this.loadAddresses();
      },
      error: () => this.saving.set(false),
    });
  }

  setDefault(id: number): void {
    this.addressService.setDefault(id).subscribe({ next: () => this.loadAddresses() });
  }

  remove(id: number): void {
    this.addressService.delete(id).subscribe({ next: () => this.loadAddresses() });
  }
}