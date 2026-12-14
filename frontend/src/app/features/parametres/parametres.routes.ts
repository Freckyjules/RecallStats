import { Routes } from '@angular/router';

/** Routes des paramètres de l'application PC. */
export const routes: Routes = [
  {
    path: '',
    loadComponent: () => import('./pages/parametres-page/parametres-page').then((m) => m.ParametresPage),
    title: 'Paramètres · RecallStats',
  },
];
