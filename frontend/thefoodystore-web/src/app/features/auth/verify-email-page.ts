import { Component, OnInit, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { AuthService } from '../../core/services/auth.service';

@Component({
  selector: 'app-verify-email-page',
  standalone: true,
  imports: [ReactiveFormsModule],
  template: `
    <section class="auth-card">
      <h1>Verify Your Email</h1>
      <p class="subtitle">Enter the 6-digit OTP sent to your email address.</p>

      @if (error()) { <div class="alert" role="alert">{{ error() }}</div> }
      @if (success()) { <div class="ok-box">{{ success() }}</div> }

      <form [formGroup]="form" (ngSubmit)="submit()">
        <label for="v-email">Email</label>
        <input id="v-email" type="email" formControlName="email" />

        <label for="v-otp">6-Digit OTP</label>
        <input id="v-otp" type="text" maxlength="6" formControlName="otp" placeholder="123456" />

        <button type="submit" [disabled]="loading()">
          {{ loading() ? 'Verifying...' : 'Verify Email' }}
        </button>
      </form>

      <p class="switch">
        Didn't get the code?
        <button type="button" class="link-btn" (click)="resend()" [disabled]="resending()">
          {{ resending() ? 'Sending...' : 'Resend OTP' }}
        </button>
      </p>
    </section>
  `,
  styleUrl: './auth-form.scss',
  styles: [`
    .ok-box { padding: 0.75rem; margin-bottom: 1rem; background: #dcfce7; color: #166534; border-radius: 10px; }
    .link-btn { background: none; border: none; color: var(--accent); font-weight: 600; cursor: pointer; padding: 0; font: inherit; }
  `],
})
export class VerifyEmailPage implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly auth = inject(AuthService);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);

  readonly loading = signal(false);
  readonly resending = signal(false);
  readonly error = signal<string | null>(null);
  readonly success = signal<string | null>(null);

  readonly form = this.fb.nonNullable.group({
    email: ['', [Validators.required, Validators.email]],
    otp: ['', [Validators.required, Validators.minLength(6), Validators.maxLength(6)]],
  });

  ngOnInit(): void {
    const email = this.route.snapshot.queryParamMap.get('email') ?? this.auth.currentUser()?.email ?? '';
    if (email) {
      this.form.patchValue({ email });
    }
  }

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.loading.set(true);
    this.error.set(null);
    this.success.set(null);

    this.auth.verifyEmail(this.form.getRawValue()).subscribe({
      next: () => {
        this.success.set('Email verified! Redirecting...');
        this.loading.set(false);
        setTimeout(() => this.router.navigateByUrl('/'), 1000);
      },
      error: (err) => {
        this.error.set(err?.error?.title ?? 'Invalid or expired OTP.');
        this.loading.set(false);
      },
    });
  }

  resend(): void {
    const email = this.form.controls.email.value;
    if (!email) return;

    this.resending.set(true);
    this.error.set(null);
    this.success.set(null);

    this.auth.resendOtp(email).subscribe({
      next: () => {
        this.success.set('A new OTP has been sent to your email.');
        this.resending.set(false);
      },
      error: (err) => {
        this.error.set(err?.error?.title ?? 'Could not resend OTP right now.');
        this.resending.set(false);
      },
    });
  }
}