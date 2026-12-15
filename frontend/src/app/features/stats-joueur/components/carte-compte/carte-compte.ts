import { ChangeDetectionStrategy, Component, computed, inject, input, output } from '@angular/core';
import { toObservable, toSignal } from '@angular/core/rxjs-interop';
import { catchError, map, of, switchMap } from 'rxjs';
import { Portrait } from '../../../../shared/ui/portrait/portrait';
import { AccountProfile } from '../../models/account-profile';
import { TrackedAccount } from '../../models/tracked-account';
import { CompteSuivi } from '../../services/compte-suivi';

const DATE_LONGUE = new Intl.DateTimeFormat('fr-FR', { day: 'numeric', month: 'long', year: 'numeric' });

/** Historique gardé par l'application, en une ligne : « Suivi depuis le 2 décembre 2026 · 214 parties enregistrées · 37 notes ». */
export function resumerHistorique(profil: AccountProfile): string {
  const depuis = `Suivi depuis le ${DATE_LONGUE.format(new Date(profil.trackedSince))}`;
  const parties = profil.gamesCount === 0
    ? 'aucune partie enregistrée'
    : `${profil.gamesCount} ${profil.gamesCount > 1 ? 'parties enregistrées' : 'partie enregistrée'}`;
  const notes = profil.notesCount === 0 ? 'aucune note' : `${profil.notesCount} ${profil.notesCount > 1 ? 'notes' : 'note'}`;
  return [depuis, parties, notes].join(' · ');
}

/** Carte du compte suivi : bandeau du champion le plus joué, icône de profil avec le niveau, et historique gardé par l'application. */
@Component({
  selector: 'app-carte-compte',
  imports: [Portrait],
  templateUrl: './carte-compte.html',
  styleUrl: './carte-compte.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class CarteCompte {
  private readonly api = inject(CompteSuivi);

  /** Compte affiché : le profil se recharge quand il change. */
  readonly compte = input.required<TrackedAccount>();
  /** Demande d'ouvrir le choix d'un autre compte. */
  readonly changer = output<void>();

  /** Le profil n'est qu'un complément : s'il ne se charge pas, la carte garde le Riot ID et le bouton. */
  protected readonly profil = toSignal(
    toObservable(this.compte).pipe(
      switchMap(() => this.api.profil().pipe(
        map((profil): AccountProfile | null => profil),
        catchError(() => of(null)),
      )),
    ),
    { initialValue: null },
  );

  protected readonly bandeau = computed(() => this.profil()?.bannerChampion?.splashUrl ?? '');
  protected readonly historique = computed(() => {
    const profil = this.profil();
    return profil ? resumerHistorique(profil) : '';
  });
}
