import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import {
  FormRoot,
  email,
  form,
  maxLength,
  minLength,
  pattern,
  required,
} from '@angular/forms/signals';
import { Router, RouterLink } from '@angular/router';

import { Auth } from '../../../core/auth/auth';
import { ACCOUNT_LIMITS } from '../../../core/auth/auth.models';
import { errorMessage, toFormErrors } from '../../../core/http/problem-details';
import { TextField } from '../../../shared/text-field/text-field';

const { emailMaxLength, passwordMinLength, passwordMaxLength, nameMaxLength } = ACCOUNT_LIMITS;

@Component({
  selector: 'app-register',
  imports: [FormRoot, RouterLink, TextField],
  templateUrl: './register.html',
})
export class Register {
  private readonly auth = inject(Auth);
  private readonly router = inject(Router);

  /** The same rules as the API, so most mistakes show before a request is sent. */
  protected readonly registerForm = form(
    signal({ name: '', email: '', password: '' }),
    (path) => {
      required(path.name, { message: 'Enter your name.' });
      pattern(path.name, /\S/, { message: 'Enter your name.' });
      maxLength(path.name, nameMaxLength, {
        message: `Use at most ${nameMaxLength} characters.`,
      });

      required(path.email, { message: 'Enter your email.' });
      email(path.email, { message: 'Enter a valid email, such as name@example.com.' });
      maxLength(path.email, emailMaxLength, {
        message: `Use at most ${emailMaxLength} characters.`,
      });

      required(path.password, { message: 'Enter a password.' });
      minLength(path.password, passwordMinLength, {
        message: `Use at least ${passwordMinLength} characters.`,
      });
      maxLength(path.password, passwordMaxLength, {
        message: `Use at most ${passwordMaxLength} characters.`,
      });
      pattern(path.password, /[A-Z]/, { message: 'Add an upper-case letter.' });
      pattern(path.password, /[a-z]/, { message: 'Add a lower-case letter.' });
      pattern(path.password, /[0-9]/, { message: 'Add a digit.' });
      pattern(path.password, /[^A-Za-z0-9]/, { message: 'Add a symbol, such as ! or #.' });
    },
    {
      submission: {
        action: async (field) => {
          const request = field().value();

          try {
            await this.auth.register(request);
          } catch (error) {
            // 409: the email is taken, so show it on that field.
            return error instanceof HttpErrorResponse && error.status === 409
              ? { kind: 'server', message: errorMessage(error), fieldTree: field.email }
              : toFormErrors(error, {
                  name: field.name,
                  email: field.email,
                  password: field.password,
                });
          }

          try {
            await this.auth.login({ email: request.email, password: request.password });
          } catch {
            // The account exists now, so registering again would fail: sign in instead.
            await this.router.navigate(['/login'], { queryParams: { registered: true } });
            return;
          }

          await this.router.navigateByUrl('/profile');
          return;
        },
        onInvalid: (field) => field().errorSummary()[0]?.fieldTree().focusBoundControl(),
      },
    },
  );
}
