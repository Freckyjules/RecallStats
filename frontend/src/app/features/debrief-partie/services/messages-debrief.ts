import { CODE_SERVICE_INDISPONIBLE, ProblemDetails } from '../../../core/api/problem-details';

const MESSAGES: Record<string, string> = {
  'Debrief.Empty': 'Note au moins un critère ou écris un point clé à retenir',
  'Debrief.InvalidRating': 'Une note va de 0 à 5',
  'Debrief.AlreadySaved': 'Le débrief de cette partie est déjà enregistré',
  'Debrief.MatchNotFound': "Cette partie n'est pas encore connue de l'application",
  'Debrief.UnknownMatchup': "Cette partie n'a pas d'adversaire de lane identifié",
  'Server.Unreachable': 'Serveur RecallStats injoignable, vérifiez votre connexion',
  [CODE_SERVICE_INDISPONIBLE]: 'Service Riot indisponible, réessayez dans quelques instants',
};

/** Message affiché pour une erreur du débrief, choisi d'après son code stable. */
export function messageDebrief(probleme: ProblemDetails): string {
  return (probleme.code && MESSAGES[probleme.code]) || 'Une erreur inattendue est survenue.';
}
