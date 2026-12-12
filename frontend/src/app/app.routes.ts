import { Routes } from '@angular/router';

export const routes: Routes = [
  {
    path: 'partie-en-cours',
    loadChildren: () => import('./features/partie-en-cours/partie-en-cours.routes').then((m) => m.routes),
  },
  {
    path: '',
    loadChildren: () => import('./features/stats-joueur/stats-joueur.routes').then((m) => m.routes),
  },
];
