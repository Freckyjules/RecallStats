import { ProblemDetails } from '../../../core/api/problem-details';

/** Code renvoyé tant que la suppression n'est pas confirmée. */
export const CODE_CONFIRMATION = 'MatchupNote.ConfirmationRequired';

const MESSAGES: Record<string, string> = {
  'MatchupNote.Empty': "Une note vide n'est pas enregistrée",
  'MatchupNote.NotFound': "Cette note n'existe plus",
  'MatchupNote.MatchNotFound': "Cette partie n'est pas encore connue de l'application",
  'MatchupNote.UnknownMatchup': "L'adversaire de cette partie est inconnu",
  'Matchup.UnknownChampion': "Ce champion n'existe pas",
  'MatchupNote.AlreadyWritten': 'Cette partie a déjà une note',
};

/** Message affiché pour une erreur sur une note, d'après son code stable. */
export function messageNote(probleme: ProblemDetails): string {
  return (probleme.code && MESSAGES[probleme.code]) || "La note n'a pas pu être enregistrée.";
}
