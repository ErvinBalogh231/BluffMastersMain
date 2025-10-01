import { bootstrapApplication } from '@angular/platform-browser';
import { appConfig } from './app/app.config';
import { AppComponent } from './app/app.component';
import { ToolbarComponent } from './app/core/components/toolbar/toolbar.component';

bootstrapApplication(AppComponent, appConfig)
  .catch((err) => console.error(err));
