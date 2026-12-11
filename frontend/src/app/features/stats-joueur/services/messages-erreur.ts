import { CODE_SERVICE_INDISPONIBLE, ProblemDetails } from '../../../core/api/problem-details';

/** Code renvoyé quand aucun compte n'est encore déclaré. */
export const CODE_AUCUN_COMPTE = 'TrackedAccount.NoneTracked';

const MESSAGES: Record<string, string> = {
  'TrackedAccount.PlayerNotFound': 'Aucun joueur trouvé avec ce Riot ID sur ce serveur',
  'TrackedAccount.UnknownRegion': "Ce serveur n'existe pas",
  [CODE_SERVICE_INDISPONIBLE]: 'Service Riot indisponible, réessayez dans quelques instants',
};

/** Message affiché pour une erreur de l'API, choisi d'après son code stable et jamais d'après son texte. */
export function messagePour(probleme: ProblemDetails): string {
  return (probleme.code && MESSAGES[probleme.code]) || 'Une erreur inattendue est survenue.';
}
