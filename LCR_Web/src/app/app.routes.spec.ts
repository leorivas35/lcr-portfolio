import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';

import { routes } from './app.routes';

describe('routes', () => {
  it.each([
    ['/', '/', 'Leo Rivas'],
    ['/about', '/about', 'About me'],
    ['/nowhere', '/', 'Leo Rivas'],
    ['/profile', '/login?returnUrl=%2Fprofile', 'Sign in'],
  ])('opens %s at %s for signed-out visitors', async (url, expectedUrl, heading) => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting(), provideRouter(routes)],
    });
    const harness = await RouterTestingHarness.create(url);

    expect(TestBed.inject(Router).url).toBe(expectedUrl);
    expect(harness.routeNativeElement?.querySelector('h1')?.textContent).toBe(heading);
  });
});
