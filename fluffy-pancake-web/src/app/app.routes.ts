import { Routes } from '@angular/router';
import { Shell } from './core/layout/shell/shell';
import { NotFound } from './core/layout/not-found/not-found';

export const routes: Routes = [
  {
    path: 'auth',
    loadChildren: () => import('./features/auth/auth.routes'),
  },
  { path: '', component: Shell, },
  { path: 'not-found', component: NotFound },
  { path: '**', redirectTo: 'not-found' },
];
