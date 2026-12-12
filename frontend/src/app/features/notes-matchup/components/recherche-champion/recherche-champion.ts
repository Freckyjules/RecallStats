import { ChangeDetectionStrategy, Component, computed, inject, input, output, signal } from '@angular/core';
import { Champion } from '../../../../core/partie/live-game';
import { Portrait } from '../../../../shared/ui/portrait/portrait';
import { MatchupsApi } from '../../services/matchups';

const MAX_PROPOSITIONS = 6;
let prochainId = 0;

/** Champ de recherche d'un champion, avec propositions au fil de la frappe ; utilisable au clavier. */
@Component({
  selector: 'app-recherche-champion',
  imports: [Portrait],
  templateUrl: './recherche-champion.html',
  styleUrl: './recherche-champion.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class RechercheChampion {
  private readonly api = inject(MatchupsApi);

  /** Libellé du champ (ex. « Mon champion »). */
  readonly libelle = input.required<string>();
  /** Champion retenu, ou `null` dès que le texte change. */
  readonly choisir = output<Champion | null>();

  protected readonly id = `recherche-champion-${prochainId++}`;
  protected readonly texte = signal('');
  protected readonly propositions = signal<Champion[]>([]);
  protected readonly ouverte = signal(false);
  protected readonly active = signal(0);
  protected readonly visible = computed(() => this.ouverte() && this.propositions().length > 0);

  protected saisir(evenement: Event): void {
    this.texte.set((evenement.target as HTMLInputElement).value);
    this.choisir.emit(null);
    this.chercher();
  }

  protected chercher(): void {
    const texte = this.texte().trim();
    if (texte === '') {
      this.propositions.set([]);
      return;
    }
    this.api.chercher(texte).subscribe({
      next: (champions) => {
        // Une réponse en retard ne remplace pas celles du texte actuel.
        if (texte === this.texte().trim()) {
          this.propositions.set(champions.slice(0, MAX_PROPOSITIONS));
          this.active.set(0);
          this.ouverte.set(true);
        }
      },
      error: () => this.propositions.set([]),
    });
  }

  protected retenir(champion: Champion): void {
    this.texte.set(champion.name);
    this.propositions.set([]);
    this.ouverte.set(false);
    this.choisir.emit(champion);
  }

  protected naviguer(evenement: KeyboardEvent): void {
    if (!this.visible()) {
      return;
    }
    const dernier = this.propositions().length - 1;
    switch (evenement.key) {
      case 'ArrowDown':
        this.active.update((i) => Math.min(i + 1, dernier));
        break;
      case 'ArrowUp':
        this.active.update((i) => Math.max(i - 1, 0));
        break;
      case 'Enter':
        this.retenir(this.propositions()[this.active()]);
        break;
      case 'Escape':
        this.ouverte.set(false);
        break;
      default:
        return;
    }
    evenement.preventDefault();
  }
}
