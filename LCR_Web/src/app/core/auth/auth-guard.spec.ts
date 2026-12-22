import { TestBed } from '@angular/core/testing';
import {
  ActivatedRouteSnapshot,
  provideRouter,
  Router,
  RouterStateSnapshot,
  UrlTree,
} from '@angular/router';

import { Auth } from './auth';
import { authGuard } from './auth-guard';

describe('authGuard', () => {
  function run(token: string | null) {
    TestBed.configureTestingModule({
      providers: [provideRouter([]), { provide: Auth, useValue: { validToken: () => token } }],
    });
    return TestBed.runInInjectionContext(() =>
      authGuard({} as ActivatedRouteSnapshot, { url: '/profile' } as RouterStateSnapshot),
    );
  }

  it('lets signed-in users through', () => {
    expect(run('jwt')).toBe(true);
  });

  it('sends signed-out users to sign in, remembering the page', () => {
    const result = run(null) as UrlTree;
    expect(TestBed.inject(Router).serializeUrl(result)).toBe('/login?returnUrl=%2Fprofile');
  });
});
