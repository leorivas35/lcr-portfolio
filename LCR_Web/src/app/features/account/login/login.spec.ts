import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';

import { Auth, LOGIN_URL } from '../../../core/auth/auth';
import { loginResponse, settle } from '../../../testing/session';
import { Login } from './login';

describe('Login', () => {
  let fixture: ComponentFixture<Login>;
  let element: HTMLElement;
  let http: HttpTestingController;
  let navigateByUrl: ReturnType<typeof vi.fn>;

  beforeEach(async () => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting(), provideRouter([])],
    });
    http = TestBed.inject(HttpTestingController);
    navigateByUrl = vi.fn().mockResolvedValue(true);
    TestBed.inject(Router).navigateByUrl = navigateByUrl as Router['navigateByUrl'];
    fixture = TestBed.createComponent(Login);
    element = fixture.nativeElement;
    document.body.append(element);
    await fixture.whenStable();
  });

  afterEach(() => {
    http.verify();
    element.remove();
  });

  async function submit(values: Record<string, string>) {
    for (const [id, value] of Object.entries(values)) {
      const field = element.querySelector<HTMLInputElement>(`#${id}`)!;
      field.value = value;
      field.dispatchEvent(new Event('input'));
    }
    element.querySelector('form')!.dispatchEvent(new Event('submit', { cancelable: true }));
    await settle(fixture);
  }

  const text = (selector: string) => element.querySelector(selector)?.textContent?.trim();

  const credentials = { email: 'leo@example.com', password: 'Passw0rd!' };

  it('asks for missing values and focuses the first one, without calling the API', async () => {
    await submit({});

    expect(text('#email-error')).toBe('Enter your email.');
    expect(text('#password-error')).toBe('Enter your password.');
    expect(element.querySelector('#email')?.getAttribute('aria-describedby')).toBe('email-error');
    expect(document.activeElement?.id).toBe('email');
  });

  it('signs in and opens the profile', async () => {
    await submit(credentials);
    const call = http.expectOne(LOGIN_URL);
    expect(call.request.body).toEqual(credentials);
    call.flush(loginResponse());
    await settle(fixture);

    expect(TestBed.inject(Auth).validToken()).toBe('jwt');
    expect(navigateByUrl).toHaveBeenCalledWith('/profile');
  });

  it('returns to the page the user came from', async () => {
    fixture.componentRef.setInput('returnUrl', '/profile?tab=1');
    await submit(credentials);
    http.expectOne(LOGIN_URL).flush(loginResponse());
    await settle(fixture);

    expect(navigateByUrl).toHaveBeenCalledWith('/profile?tab=1');
  });

  it('shows why the API refused', async () => {
    await submit(credentials);
    http
      .expectOne(LOGIN_URL)
      .flush(
        { status: 401, detail: 'The email or password is incorrect.' },
        { status: 401, statusText: 'Unauthorized' },
      );
    await settle(fixture);

    expect(text('[role=alert]')).toBe('The email or password is incorrect.');
    expect(navigateByUrl).not.toHaveBeenCalled();
  });
});
