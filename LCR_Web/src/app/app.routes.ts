import { Routes } from '@angular/router';

import { authGuard } from './core/auth/auth-guard';

export const routes: Routes = [
  {
    path: '',
    pathMatch: 'full',
    title: 'Leo Rivas | Software Engineer',
    loadComponent: () => import('./features/home/home').then((m) => m.Home),
  },
  {
    path: 'about',
    title: 'About me | LCR Portfolio',
    loadComponent: () => import('./features/about/about').then((m) => m.About),
  },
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
  { path: '**', redirectTo: '' },
];
