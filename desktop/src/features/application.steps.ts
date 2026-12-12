import { When } from '@cucumber/cucumber';

/** Ouverture de l'application, définie par le contexte de chaque fonctionnalité. */
export interface ApplicationWorld {
  openApplication: () => Promise<void>;
}

When("j'ouvre l'application", function (this: ApplicationWorld) {
  return this.openApplication();
});
