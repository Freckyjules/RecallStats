import { HttpErrorResponse } from '@angular/common/http';

/** Réponse d'erreur de l'API, au format ProblemDetails, avec le code stable de l'erreur. */
export interface ProblemDetails {
  status: number;
  title?: string;
  detail?: string;
  code?: string;
}

/** Code renvoyé quand l'API Riot ne répond pas. */
export const CODE_SERVICE_INDISPONIBLE = 'ExternalService.Unavailable';

/**
 * Extrait le ProblemDetails d'une erreur HTTP.
 * Une erreur réseau (API arrêtée) est traitée comme une indisponibilité du service.
 */
export function lireProblemDetails(erreur: unknown): ProblemDetails {
  if (erreur instanceof HttpErrorResponse && erreur.error && typeof erreur.error === 'object') {
    return { ...(erreur.error as ProblemDetails), status: erreur.status };
  }
  const status = erreur instanceof HttpErrorResponse ? erreur.status : 0;
  return { status, code: CODE_SERVICE_INDISPONIBLE };
}
