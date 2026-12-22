import { Component, inject, input, signal } from '@angular/core';
import { FormRoot, form, required } from '@angular/forms/signals';
import { Router, RouterLink } from '@angular/router';

import { Auth } from '../../../core/auth/auth';
import { toFormErrors } from '../../../core/http/problem-details';
import { TextField } from '../../../shared/text-field/text-field';

@Component({
  selector: 'app-login',
  imports: [FormRoot, RouterLink, TextField],
  templateUrl: './login.html',
})
export class Login {
  private readonly auth = inject(Auth);
  private readonly router = inject(Router);

  /** Where to go after signing in, from the query string. */
  readonly returnUrl = input<string>();
  /** Set by the register page when the account exists but signing in did not work. */
  readonly registered = input<string>();

  protected readonly loginForm = form(
    signal({ email: '', password: '' }),
    (path) => {
      required(path.email, { message: 'Enter your email.' });
      required(path.password, { message: 'Enter your password.' });
    },
    {
      submission: {
        action: async (field) => {
          try {
            await this.auth.login(field().value());
          } catch (error) {
            return toFormErrors(error, { email: field.email, password: field.password });
          }

          await this.router.navigateByUrl(this.returnUrl() || '/profile');
          return;
        },
        onInvalid: (field) => field().errorSummary()[0]?.fieldTree().focusBoundControl(),
      },
    },
  );
}
