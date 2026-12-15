import { TestBed } from '@angular/core/testing';
import { QueueStats } from '../../models/player-stats';
import { CarteRang } from './carte-rang';

function file(rankLabel: string): QueueStats {
  const classe = rankLabel !== 'Non classé';
  return { queue: 'SoloDuo', queueLabel: 'Solo/Duo', isRanked: classe, tier: '', rankLabel, leaguePoints: classe ? 50 : 0, wins: 0, losses: 0, games: 0, winRate: 0 };
}

function afficher(rankLabel: string): HTMLElement {
  const fixture = TestBed.createComponent(CarteRang);
  fixture.componentRef.setInput('file', file(rankLabel));
  fixture.detectChanges();
  return fixture.nativeElement as HTMLElement;
}

describe('CarteRang', () => {
  it("affiche l'emblème du palier à côté du rang", () => {
    const element = afficher('Émeraude II');

    expect(element.querySelector('.embleme image')?.getAttribute('href')).toContain('emblem-emerald.png');
    expect(element.querySelector('.titre-rang')?.textContent).toBe('Émeraude II');
  });

  it('remplace l\'emblème par un tiret quand la file n\'est pas classée', () => {
    const element = afficher('Non classé');

    expect(element.querySelector('.embleme')).toBeNull();
    expect(element.querySelector('.sans-embleme')?.textContent).toBe('–');
  });
});
