import { Routes } from '@angular/router';

import { authGuard } from './core/auth/auth-guard';

export const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'profile' },
  {
    path: 'login',
    title: 'Sign in | LCR Portfolio',
    loadComponent: () => import('./features/account/login/login').then((m) => m.Login),
  },
  {
    path: 'register',
    title: 'Create account | LCR Portfolio',
    loadComponent: () => import('./features/account/register/register').then((m) => m.Register),
  },
  {
    path: 'profile',
    title: 'My profile | LCR Portfolio',
    canActivate: [authGuard],
    loadComponent: () => import('./features/profile/profile').then((m) => m.Profile),
  },
  { path: '**', redirectTo: 'profile' },
];
