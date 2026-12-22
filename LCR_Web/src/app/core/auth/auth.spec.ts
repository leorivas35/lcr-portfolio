import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';

import { loginResponse } from '../../testing/session';
import { Auth, LOGIN_URL, REGISTER_URL } from './auth';

describe('Auth', () => {
  let auth: Auth;
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    auth = TestBed.inject(Auth);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  async function signIn(expiresAtUtc?: string) {
    const login = auth.login({ email: 'leo@example.com', password: 'Passw0rd!' });
    http.expectOne(LOGIN_URL).flush(loginResponse(expiresAtUtc ? { expiresAtUtc } : {}));
    await login;
  }

  it('starts signed out', () => {
    expect(auth.user()).toBeNull();
    expect(auth.validToken()).toBeNull();
  });

  it('keeps the user and token after login, and nothing in browser storage', async () => {
    await signIn();

    expect(auth.user()).toEqual({ id: 'user-1', email: 'leo@example.com', roles: [] });
    expect(auth.validToken()).toBe('jwt');
    expect(localStorage.length + sessionStorage.length).toBe(0);
  });

  it('stays signed out when login fails', async () => {
    const login = auth.login({ email: 'leo@example.com', password: 'wrong' });
    http.expectOne(LOGIN_URL).flush(null, { status: 401, statusText: 'Unauthorized' });

    await expect(login).rejects.toMatchObject({ status: 401 });
    expect(auth.user()).toBeNull();
  });

  it('forgets the session on logout', async () => {
    await signIn();
    auth.logout();

    expect(auth.user()).toBeNull();
    expect(auth.validToken()).toBeNull();
  });

  it('ends an expired session', async () => {
    await signIn(new Date(Date.now() - 1000).toISOString());

    expect(auth.validToken()).toBeNull();
    expect(auth.user()).toBeNull();
  });

  it('does not sign in by registering', async () => {
    const request = { email: 'leo@example.com', password: 'Passw0rd!', name: 'Leo' };
    const register = auth.register(request);
    const call = http.expectOne(REGISTER_URL);
    expect(call.request.body).toEqual(request);
    call.flush({ userId: 'user-1', profileId: 'p-1', email: request.email });

    await register;
    expect(auth.user()).toBeNull();
  });
});
