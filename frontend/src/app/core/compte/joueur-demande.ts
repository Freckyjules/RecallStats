import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { CompteAffiche } from './compte-affiche';

/** Annonce à l'API, à chaque demande, le joueur affiché sur cet appareil. */
export const joueurDemande: HttpInterceptorFn = (requete, suite) => {
  const joueur = inject(CompteAffiche).joueur();
  if (!joueur || !requete.url.startsWith('/api/')) {
    return suite(requete);
  }
  // Un en-tête n'accepte pas les caractères accentués : le Riot ID est encodé comme dans une adresse.
  return suite(requete.clone({ setHeaders: { 'X-Player-Riot-Id': encodeURIComponent(joueur.riotId), 'X-Player-Region': joueur.region } }));
};
