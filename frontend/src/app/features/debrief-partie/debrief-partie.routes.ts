import { Routes } from '@angular/router';

/** Routes de l'épique « Débrief de partie ». */
export const routes: Routes = [
  {
    path: ':matchId',
    loadComponent: () => import('./pages/debrief-page/debrief-page').then((m) => m.DebriefPage),
    title: 'Débrief · RecallStats',
  },
];
