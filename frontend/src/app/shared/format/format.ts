const POURCENTAGE = new Intl.NumberFormat('fr-FR', { minimumFractionDigits: 1, maximumFractionDigits: 1 });

/** Pourcentage à un chiffre après la virgule, à la française : « 66,7 % ». */
export function formaterPourcentage(valeur: number): string {
  return `${POURCENTAGE.format(valeur)} %`;
}

/** Nombre de parties, accordé : « 1 partie », « 12 parties ». */
export function formaterParties(nombre: number): string {
  return `${nombre} ${nombre > 1 ? 'parties' : 'partie'}`;
}

/** Ancienneté d'un moment, en mots : « à l'instant », « il y a 5 min », « il y a 2 h », « il y a 3 j ». */
export function ilYA(moment: Date, maintenant: Date): string {
  const minutes = Math.floor((maintenant.getTime() - moment.getTime()) / 60_000);
  if (minutes < 1) {
    return "à l'instant";
  }
  if (minutes < 60) {
    return `il y a ${minutes} min`;
  }
  const heures = Math.floor(minutes / 60);
  if (heures < 24) {
    return `il y a ${heures} h`;
  }
  return `il y a ${Math.floor(heures / 24)} j`;
}

/**
 * Ancienneté d'une partie, à la minute près jusqu'à deux jours : « il y a 12 h - 05 min »,
 * puis en jours au-delà, où la minute ne dit plus rien : « il y a 3 j ».
 */
export function ilYAPrecis(moment: Date, maintenant: Date): string {
  const minutes = Math.floor((maintenant.getTime() - moment.getTime()) / 60_000);
  if (minutes < 60 || minutes >= 48 * 60) {
    return ilYA(moment, maintenant);
  }
  const reste = String(minutes % 60).padStart(2, '0');
  return `il y a ${Math.floor(minutes / 60)} h - ${reste} min`;
}

/** Durée d'une partie, comme un chronomètre : « 29:04 ». */
export function formaterDuree(secondes: number): string {
  return `${Math.floor(secondes / 60)}:${String(secondes % 60).padStart(2, '0')}`;
}

/** LP gagnés ou perdus, avec leur signe : « +20 LP », « −21 LP », « 0 LP ». */
export function formaterLp(changement: number): string {
  const signe = changement > 0 ? '+' : changement < 0 ? '−' : '';
  return `${signe}${Math.abs(changement)} LP`;
}

/** Date ISO (AAAA-MM-JJ) écrite à la française (JJ/MM/AAAA). */
export function dateFrancaise(date: string): string {
  const [annee, mois, jour] = date.split('-');
  return `${jour}/${mois}/${annee}`;
}
