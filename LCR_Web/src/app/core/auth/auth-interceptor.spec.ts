import { HttpClient, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';

import { Auth } from './auth';
import { authInterceptor } from './auth-interceptor';

describe('authInterceptor', () => {
  function authorizationFor(url: string, token: string | null): string | null {
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(withInterceptors([authInterceptor])),
        provideHttpClientTesting(),
        { provide: Auth, useValue: { validToken: () => token } },
      ],
    });
    TestBed.inject(HttpClient).get(url).subscribe();
    const call = TestBed.inject(HttpTestingController).expectOne(url);
    return call.request.headers.get('Authorization');
  }

  it('adds the token to API calls', () => {
    expect(authorizationFor('/api/account/profiles/me', 'jwt')).toBe('Bearer jwt');
  });

  it('adds nothing when signed out', () => {
    expect(authorizationFor('/api/account/profiles/me', null)).toBeNull();
  });

  it.each(['https://example.com/api/x', '//example.com/api/x', '/apis/x'])(
    'never sends the token to %s',
    (url) => {
      expect(authorizationFor(url, 'jwt')).toBeNull();
    },
  );
});
