import {
  ApplicationConfig,
  inject,
  provideAppInitializer,
  provideBrowserGlobalErrorListeners,
  isDevMode,
} from '@angular/core';
import { provideRouter, withComponentInputBinding, withRouterConfig } from '@angular/router';

import { routes } from './app.routes';
import { AuthService } from './services/auth-service';
import { firstValueFrom } from 'rxjs';
import { provideHttpClient, withInterceptors, withXhr } from '@angular/common/http';
import { TranslocoHttpLoader } from './transloco-loader';
import { provideTransloco } from '@jsverse/transloco';
import { MatIconRegistry } from '@angular/material/icon';
import { authInterceptor } from './services/interceptor/auth.interceptor';
import { toastErrorInterceptor } from './services/interceptor/toast.error.interceptor';

export const appConfig: ApplicationConfig = {
  providers: [
    provideBrowserGlobalErrorListeners(),
    provideRouter(routes, withComponentInputBinding(),withRouterConfig({ paramsInheritanceStrategy: 'always' })),
    provideAppInitializer(() => {
      const auth = inject(AuthService);
       inject(MatIconRegistry).setDefaultFontSetClass('material-symbols-outlined');

      return firstValueFrom(auth.loadUser());
    }),
    provideHttpClient(withXhr(), withInterceptors([authInterceptor, toastErrorInterceptor])),
    provideTransloco({
      config: {
        availableLangs: ['en', 'pl'],
        defaultLang: 'en',
        // Remove this option if your application doesn't support changing language in runtime.
        reRenderOnLangChange: true,
        prodMode: !isDevMode(),
      },
      loader: TranslocoHttpLoader,
    }),
  ],
};
