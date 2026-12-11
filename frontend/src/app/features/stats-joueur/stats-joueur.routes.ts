import { Routes } from '@angular/router';

/** Routes de l'épique « Stats du joueur ». */
export const routes: Routes = [
  {
    path: '',
    loadComponent: () => import('./pages/compte-page/compte-page').then((m) => m.ComptePage),
    title: 'RecallStats',
  },
];
