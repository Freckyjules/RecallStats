import { ChangeDetectionStrategy, Component, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { formaterParties, formaterPourcentage } from '../../../../shared/format/format';
import { Portrait } from '../../../../shared/ui/portrait/portrait';
import { MatchupSummary } from '../../models/resume-matchup';

/** En dessous, un pourcentage ne veut pas dire grand-chose : la même limite que côté API. */
const PARTIES_POUR_JUGER = 5;

/** Liste de matchups avec leur résultat ; un clic ouvre la page du matchup. */
@Component({
  selector: 'app-liste-matchups',
  imports: [Portrait, RouterLink],
  templateUrl: './liste-matchups.html',
  styleUrl: './liste-matchups.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ListeMatchups {
  /** Les matchups, dans l'ordre d'affichage. */
  readonly matchups = input.required<MatchupSummary[]>();
  /** Carte étroite : sans barre, le nombre de parties passe sous le nom. */
  readonly compacte = input(false);
  /** Même adversaire partout : seul le champion du joueur est écrit. */
  readonly sansAdversaire = input(false);
  /** Écrit « pas de note » sur les matchups qui n'en ont pas. */
  readonly signalerSansNote = input(false);

  protected readonly pourcentage = formaterPourcentage;
  protected readonly parties = formaterParties;

  protected nom(m: MatchupSummary): string {
    return this.sansAdversaire() ? m.champion.name : `${m.champion.name} vs ${m.opponent.name}`;
  }

  protected details(m: MatchupSummary): string {
    const details = [
      this.sansAdversaire() ? '' : m.roleLabel,
      this.compacte() ? formaterParties(m.games) : '',
      m.games < PARTIES_POUR_JUGER ? 'peu de parties' : '',
      m.notesCount > 0 ? `${m.notesCount} ${m.notesCount > 1 ? 'notes' : 'note'}` : this.signalerSansNote() ? 'pas de note' : '',
    ]
      .filter((detail) => detail !== '')
      .join(' · ');
    return details.charAt(0).toUpperCase() + details.slice(1);
  }
}
