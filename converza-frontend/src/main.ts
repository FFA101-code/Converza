import 'zone.js';
import { bootstrapApplication } from '@angular/platform-browser';
import { appConfig } from './app/app.config';
import { App } from './app/app';

bootstrapApplication(App, appConfig)
  .catch((err) => {
    console.error(err);
    document.body.innerHTML = '<pre style="padding:20px;color:red;white-space:pre-wrap;">' + (err?.message || err) + '\n\n' + (err?.stack || '') + '</pre>';
  });
