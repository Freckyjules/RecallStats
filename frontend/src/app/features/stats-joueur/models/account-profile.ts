/** Champion dont l'illustration remplit le bandeau de la carte du compte. */
export interface BannerChampion {
  id: string;
  name: string;
  imageUrl: string;
  splashUrl: string;
}

/** Profil de la carte du compte suivi (`GET /api/tracked-account/profile`). */
export interface AccountProfile {
  /** Vide si Riot n'a pas répondu. */
  profileIconUrl: string;
  /** `null` si Riot n'a pas répondu. */
  summonerLevel: number | null;
  /** `null` tant qu'aucune partie n'est enregistrée. */
  bannerChampion: BannerChampion | null;
  trackedSince: string;
  gamesCount: number;
  notesCount: number;
}
