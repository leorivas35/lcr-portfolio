import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';

import { Auth, LOGIN_URL, REGISTER_URL } from '../../../core/auth/auth';
import { loginResponse, settle } from '../../../testing/session';
import { Register } from './register';

describe('Register', () => {
  let fixture: ComponentFixture<Register>;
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
    fixture = TestBed.createComponent(Register);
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

  const account = { name: 'Leo', email: 'leo@example.com', password: 'Passw0rd!' };
  const created = { userId: 'user-1', profileId: 'p-1', email: account.email };

  it.each([
    ['name', '   ', 'Enter your name.'],
    ['email', 'nope', 'Enter a valid email, such as name@example.com.'],
    ['password', 'Pa0!', 'Use at least 8 characters.'],
    ['password', 'passw0rd!', 'Add an upper-case letter.'],
    ['password', 'PASSW0RD!', 'Add a lower-case letter.'],
    ['password', 'Password!', 'Add a digit.'],
    ['password', 'Passw0rds', 'Add a symbol, such as ! or #.'],
  ])('rejects %s "%s" before calling the API', async (field, value, message) => {
    await submit({ ...account, [field]: value });

    expect(text(`#${field}-error`)).toBe(message);
  });

  it('creates the account, signs in and opens the profile', async () => {
    await submit(account);
    http.expectOne(REGISTER_URL).flush(created, { status: 201, statusText: 'Created' });
    await settle(fixture);
    const login = http.expectOne(LOGIN_URL);
    expect(login.request.body).toEqual({ email: account.email, password: account.password });
    login.flush(loginResponse());
    await settle(fixture);

    expect(TestBed.inject(Auth).user()?.email).toBe(account.email);
    expect(navigateByUrl).toHaveBeenCalledWith('/profile');
  });

  it('shows a taken email on the email field', async () => {
    await submit(account);
    http
      .expectOne(REGISTER_URL)
      .flush({ status: 409, detail: 'Email taken.' }, { status: 409, statusText: 'Conflict' });
    await settle(fixture);

    expect(text('#email-error')).toBe('Email taken.');
  });

  it('shows API validation messages on their fields', async () => {
    await submit(account);
    http
      .expectOne(REGISTER_URL)
      .flush(
        { status: 400, errors: { Password: ['Too weak.'] } },
        { status: 400, statusText: 'Bad Request' },
      );
    await settle(fixture);

    expect(text('#password-error')).toBe('Too weak.');
  });

  it('sends the user to sign in when the account exists but signing in fails', async () => {
    const navigate = vi.spyOn(TestBed.inject(Router), 'navigate').mockResolvedValue(true);
    await submit(account);
    http.expectOne(REGISTER_URL).flush(created, { status: 201, statusText: 'Created' });
    await settle(fixture);
    http.expectOne(LOGIN_URL).flush(null, { status: 429, statusText: 'Too Many Requests' });
    await settle(fixture);

    expect(navigate).toHaveBeenCalledWith(['/login'], { queryParams: { registered: true } });
  });
});
