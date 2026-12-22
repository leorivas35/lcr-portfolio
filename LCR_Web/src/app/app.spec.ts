import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';

import { App } from './app';
import { Auth, LOGIN_URL } from './core/auth/auth';
import { loginResponse } from './testing/session';

describe('App', () => {
  it('offers sign in, then shows the user and signs them out', async () => {
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(withInterceptors([])),
        provideHttpClientTesting(),
        provideRouter([]),
      ],
    });
    const navigate = vi.spyOn(TestBed.inject(Router), 'navigateByUrl').mockResolvedValue(true);
    const fixture = TestBed.createComponent(App);
    const element = fixture.nativeElement as HTMLElement;
    await fixture.whenStable();
    expect(element.querySelector('nav')?.textContent).toContain('Sign in');

    const login = TestBed.inject(Auth).login({ email: 'leo@example.com', password: 'x' });
    TestBed.inject(HttpTestingController).expectOne(LOGIN_URL).flush(loginResponse());
    await login;
    await fixture.whenStable();
    expect(element.querySelector('nav')?.textContent).toContain('leo@example.com');

    element.querySelector<HTMLButtonElement>('nav button')!.click();
    await fixture.whenStable();
    expect(element.querySelector('nav')?.textContent).toContain('Sign in');
    expect(navigate).toHaveBeenCalledWith('/login');
  });
});
