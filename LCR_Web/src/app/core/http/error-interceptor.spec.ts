import { HttpClient, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';

import { Auth, LOGIN_URL } from '../auth/auth';
import { errorInterceptor } from './error-interceptor';

describe('errorInterceptor', () => {
  function fail(url: string, status: number) {
    const logout = vi.fn();
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(withInterceptors([errorInterceptor])),
        provideHttpClientTesting(),
        provideRouter([]),
        { provide: Auth, useValue: { logout } },
      ],
    });
    const navigate = vi.spyOn(TestBed.inject(Router), 'navigate').mockResolvedValue(true);
    const onError = vi.fn();
    TestBed.inject(HttpClient).get(url).subscribe({ error: onError });
    TestBed.inject(HttpTestingController).expectOne(url).flush(null, { status, statusText: 'x' });

    // Callers always still see the error.
    expect(onError).toHaveBeenCalledWith(expect.objectContaining({ status }));
    return { logout, navigate };
  }

  it('signs out and asks for credentials on a 401', () => {
    const { logout, navigate } = fail('/api/account/profiles/me', 401);
    expect(logout).toHaveBeenCalledOnce();
    expect(navigate).toHaveBeenCalledWith(['/login'], { queryParams: { returnUrl: '/' } });
  });

  it.each([
    [LOGIN_URL, 401],
    ['https://example.com/x', 401],
    ['/api/account/profiles/me', 404],
  ])('leaves the session alone for %s answering %i', (url, status) => {
    const { logout, navigate } = fail(url, status);
    expect(logout).not.toHaveBeenCalled();
    expect(navigate).not.toHaveBeenCalled();
  });
});
