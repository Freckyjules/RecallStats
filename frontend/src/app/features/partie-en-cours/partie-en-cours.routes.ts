import { Routes } from '@angular/router';

/** Routes de l'épique « Partie en cours ». */
export const routes: Routes = [
  {
    path: '',
    loadComponent: () => import('./pages/partie-page/partie-page').then((m) => m.PartiePage),
    title: 'Partie en cours · RecallStats',
  },
];
