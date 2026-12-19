import { ChangeDetectionStrategy, Component, computed, signal } from '@angular/core';
import { PcScreen, WindowMode, WindowSettings } from '../../../../core/partie/jeu-local';
import { Filtres, OptionFiltre } from '../../../../shared/ui/filtres/filtres';
import { ImportRang } from '../../components/import-rang/import-rang';

/** Écran du plan, placé en pourcentage comme sur le bureau Windows. */
interface EcranPlace {
  ecran: PcScreen;
  numero: number;
  gauche: number;
  haut: number;
  largeur: number;
  hauteur: number;
}

/** Paramètres de l'application PC : sa fenêtre et l'import de l'historique de rang. */
@Component({
  selector: 'app-parametres-page',
  imports: [Filtres, ImportRang],
  templateUrl: './parametres-page.html',
  styleUrl: './parametres-page.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ParametresPage {
  private readonly pont = window.recallStats;

  protected readonly disponible = this.pont !== undefined;
  protected readonly reglages = signal<WindowSettings | null>(null);
  protected readonly erreur = signal(false);

  protected readonly affichages: OptionFiltre<WindowMode>[] = [
    { valeur: 'windowed', libelle: 'Fenêtré' },
    { valeur: 'maximized', libelle: 'Agrandi' },
    { valeur: 'fullscreen', libelle: 'Plein écran' },
  ];

  /** Zone qui contient tous les écrans. */
  private readonly bureau = computed(() => {
    const cadres = (this.reglages()?.screens ?? []).map(({ bounds }) => bounds);
    const x = Math.min(...cadres.map((c) => c.x));
    const y = Math.min(...cadres.map((c) => c.y));
    return { x, y, largeur: Math.max(...cadres.map((c) => c.x + c.width)) - x, hauteur: Math.max(...cadres.map((c) => c.y + c.height)) - y };
  });

  protected readonly proportions = computed(() => `${this.bureau().largeur} / ${this.bureau().hauteur}`);

  protected readonly ecrans = computed<EcranPlace[]>(() => {
    const { x, y, largeur, hauteur } = this.bureau();
    return (this.reglages()?.screens ?? []).map((ecran, i) => ({
      ecran,
      numero: i + 1,
      gauche: ((ecran.bounds.x - x) / largeur) * 100,
      haut: ((ecran.bounds.y - y) / hauteur) * 100,
      largeur: (ecran.bounds.width / largeur) * 100,
      hauteur: (ecran.bounds.height / hauteur) * 100,
    }));
  });

  constructor() {
    void this.suivre(this.pont?.readWindowSettings());
  }

  protected choisir(choix: { screenId?: number; mode?: WindowMode }): void {
    const reglages = this.reglages();
    if (reglages) {
      const { screenId, mode } = reglages;
      void this.suivre(this.pont?.saveWindowSettings({ screenId, mode, ...choix }));
    }
  }

  private async suivre(demande: Promise<WindowSettings> | undefined): Promise<void> {
    try {
      this.reglages.set((await demande) ?? null);
      this.erreur.set(false);
    } catch {
      this.erreur.set(true);
    }
  }
}
