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
    path: 'debrief',
    loadChildren: () => import('./features/debrief-partie/debrief-partie.routes').then((m) => m.routes),
  },
  {
    // Le compte affiché, ouvert sur le choix d'un autre compte : c'est la page du compte de l'en-tête.
    path: 'compte',
    loadComponent: () => import('./features/stats-joueur/pages/compte-page/compte-page').then((m) => m.ComptePage),
    data: { changer: true },
    title: 'Compte · RecallStats',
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
