export interface UserProfile {
  id: string;
  fullName: string;
  email: string;
  roles: string[];
  isEmailVerified?: boolean;
}

export interface AuthResponse {
  accessToken: string;
  refreshToken: string;
  expiresAtUtc: string;
  user: UserProfile;
}

export interface LoginRequest {
  email: string;
  password: string;
}

export interface RegisterRequest {
  fullName: string;
  email: string;
  password: string;
  role?: string;
}

export interface VerifyEmailRequest {
  email: string;
  otp: string;
}