import { HttpClient } from '@angular/common/http';
import { Service, computed, inject, signal } from '@angular/core';
import { firstValueFrom } from 'rxjs';

import { parseUtc } from '../http/parse-utc';
import { LoginRequest, LoginResponse, RegisterRequest, RegisterResponse } from './auth.models';

export const LOGIN_URL = '/api/account/login';
export const REGISTER_URL = '/api/account/register';

/**
 * Signs users in and out. The token lives in memory only, never in browser storage,
 * so refreshing the page signs the user out.
 */
@Service()
export class Auth {
  private readonly http = inject(HttpClient);
  private readonly session = signal<LoginResponse | null>(null);

  /** The signed-in user, or null. */
  readonly user = computed(() => {
    const session = this.session();
    return session && { id: session.userId, email: session.email, roles: session.roles };
  });

  async login(request: LoginRequest): Promise<void> {
    this.session.set(await firstValueFrom(this.http.post<LoginResponse>(LOGIN_URL, request)));
  }

  /** Creates the account only. Call login next to get a token. */
  register(request: RegisterRequest): Promise<RegisterResponse> {
    return firstValueFrom(this.http.post<RegisterResponse>(REGISTER_URL, request));
  }

  logout(): void {
    this.session.set(null);
  }

  /** The access token, or null when signed out. An expired session is ended here. */
  validToken(): string | null {
    const session = this.session();
    if (!session) {
      return null;
    }

    if (parseUtc(session.expiresAtUtc).getTime() <= Date.now()) {
      this.logout();
      return null;
    }

    return session.accessToken;
  }
}
