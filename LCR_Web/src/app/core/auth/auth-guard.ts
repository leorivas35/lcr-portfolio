import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';

import { Auth } from './auth';

/** Sends signed-out users to the sign-in page, which brings them back afterwards. */
export const authGuard: CanActivateFn = (_route, state) =>
  inject(Auth).validToken() !== null ||
  inject(Router).createUrlTree(['/login'], { queryParams: { returnUrl: state.url } });
