import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { MesParties } from './mes-parties';

describe('MesParties', () => {
  it('applique le même type de partie aux rôles et à la liste, Solo/Duo par défaut', async () => {
    TestBed.configureTestingModule({ providers: [provideHttpClient(), provideHttpClientTesting(), provideRouter([])] });
    const http = TestBed.inject(HttpTestingController);
    const fixture = TestBed.createComponent(MesParties);
    fixture.componentRef.setInput('periode', { period: 'Season' });
    fixture.componentRef.setInput('version', 0);
    await fixture.whenStable();
    const types = () => ['/api/role-stats', '/api/games'].map((url) => http.expectOne((r) => r.url === url).request.params.get('queue'));
    const choisir = async (libelle: string) => {
      const boutons = [...(fixture.nativeElement as HTMLElement).querySelectorAll('button')];
      boutons.find((b) => b.textContent?.trim() === libelle)!.click();
      await fixture.whenStable();
    };

    expect(types()).toEqual(['SoloDuo', 'SoloDuo']);

    await choisir('Normale');
    expect(types()).toEqual(['Normal', 'Normal']);

    await choisir('Toutes');
    expect(types()).toEqual([null, null]);
  });
});
