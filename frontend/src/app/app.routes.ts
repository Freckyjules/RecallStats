import { Routes } from '@angular/router';

export const routes: Routes = [
  {
    path: 'matchup/:championId/:opponentId/:role',
    loadComponent: () => import('./features/notes-matchup/pages/matchup-page/matchup-page').then((m) => m.MatchupPage),
    title: 'Matchup · RecallStats',
  },
  {
    path: 'preparer-un-matchup',
    loadComponent: () => import('./features/notes-matchup/pages/preparation-page/preparation-page').then((m) => m.PreparationPage),
    title: 'Préparer un matchup · RecallStats',
  },
  {
    path: 'partie-en-cours',
    loadChildren: () => import('./features/partie-en-cours/partie-en-cours.routes').then((m) => m.routes),
  },
  {
    path: 'parametres',
    loadChildren: () => import('./features/parametres/parametres.routes').then((m) => m.routes),
  },
  {
    path: '',
    loadComponent: () => import('./accueil/accueil-page').then((m) => m.AccueilPage),
    title: 'RecallStats',
  },
];
