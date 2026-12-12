import { CODE_SERVICE_INDISPONIBLE, ProblemDetails } from '../../../core/api/problem-details';

/** Code renvoyé quand aucun compte n'est encore déclaré. */
export const CODE_AUCUN_COMPTE = 'TrackedAccount.NoneTracked';

/** Codes d'une période refusée : le message va sous le choix des dates. */
export const CODES_PERIODE = ['PlayerStats.InvalidPeriod', 'PlayerStats.MissingDates'];

const MESSAGES: Record<string, string> = {
  'TrackedAccount.PlayerNotFound': 'Aucun joueur trouvé avec ce Riot ID sur ce serveur',
  'TrackedAccount.UnknownRegion': "Ce serveur n'existe pas",
  'PlayerStats.InvalidPeriod': 'La date de fin doit être après la date de début',
  'PlayerStats.MissingDates': 'Choisissez une date de début et une date de fin',
  // Renvoyé par l'application PC elle-même, quand elle n'atteint pas le serveur.
  'Server.Unreachable': 'Serveur RecallStats injoignable, vérifiez votre connexion',
  [CODE_SERVICE_INDISPONIBLE]: 'Service Riot indisponible, réessayez dans quelques instants',
};

/** Message affiché pour une erreur de l'API, choisi d'après son code stable et jamais d'après son texte. */
export function messagePour(probleme: ProblemDetails): string {
  return (probleme.code && MESSAGES[probleme.code]) || 'Une erreur inattendue est survenue.';
}
