import { Routes } from '@angular/router';

export const routes: Routes = [
  {
    path: '',
    loadChildren: () => import('./features/stats-joueur/stats-joueur.routes').then((m) => m.routes),
  },
];
