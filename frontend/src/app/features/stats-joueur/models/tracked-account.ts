/** Compte suivi, tel que renvoyé par l'API (`GET /api/tracked-account`). */
export interface TrackedAccount {
  riotId: string;
  gameName: string;
  tagLine: string;
  region: string;
}

/** Demande de déclaration du compte suivi (`PUT /api/tracked-account`). */
export interface TrackAccountRequest {
  riotId: string;
  region: string;
}

/** Serveur proposé à la déclaration du compte. */
export interface Region {
  code: string;
  name: string;
  isDefault: boolean;
}
