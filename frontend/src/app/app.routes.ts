import { Routes } from '@angular/router';

export const routes: Routes = [
  {
    path: 'partie-en-cours',
    loadChildren: () => import('./features/partie-en-cours/partie-en-cours.routes').then((m) => m.routes),
  },
  {
    path: '',
    loadComponent: () => import('./accueil/accueil-page').then((m) => m.AccueilPage),
    title: 'RecallStats',
  },
];
