import { Routes } from '@angular/router';
import { Shell } from './core/layout/shell/shell';
import { NotFound } from './core/layout/not-found/not-found';

export const routes: Routes = [
  {
    path: 'auth',
    loadChildren: () => import('./features/auth/auth.routes'),
  },
  {
    path: '',
    component: Shell,
    children: [
      { path: 'not-found', component: NotFound },
      { path: 'photographs', component: NotFound },
      { path: 'work', component: NotFound },
      { path: 'about', component: NotFound },
      { path: 'rrs', component: NotFound },
      { path: 'changelog', component: NotFound },
    ]
  },
  { path: '**', redirectTo: 'not-found' },
];
