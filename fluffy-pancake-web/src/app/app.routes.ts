import { Routes } from '@angular/router';
import { Shell } from './core/layout/shell/shell';
import { NotFound } from './core/layout/not-found/not-found';
import { Home } from './features/home/home';

export const routes: Routes = [
  {
    path: 'auth',
    loadChildren: () => import('./features/auth/auth.routes'),
  },
  {
    path: '',
    component: Shell,
    children: [
      {
        path: '',
        pathMatch: 'full',
        component: Home,
        data: {
          reuse: true,
        }
      },
      { path: 'not-found', component: NotFound },
      { path: 'photographs', component: NotFound },
      { path: 'work', component: NotFound },
      { path: 'about', component: NotFound },
      { path: 'rss', component: NotFound },
      { path: 'changelog', component: NotFound },
    ]
  },
  { path: '**', redirectTo: 'not-found' },
];
