import { Routes } from '@angular/router';

import { Home } from './components/home/home';
import { JobApplication } from './components/job-application/job-application';
import { Applications } from './components/applications/applications';
import { ApplicationDetails } from './components/application-details/application-details';

export const routes: Routes = [

  {
    path: '',
    redirectTo: 'home',
    pathMatch: 'full'
  },

  {
    path: 'home',
    component: Home
  },

  {
    path: 'apply',
    component: JobApplication
  },

  {
    path: 'applications',
    component: Applications
  },

  {
    path: 'applications/:id',
    component: ApplicationDetails
  },

  {
    path: '**',
    redirectTo: 'home'
  }

];