
import { Routes } from '@angular/router';

import { Home } from './home/home';
import { About } from './about/about';
import { Students } from './students/students';
import { StudentDetails } from './student-details/student-details';

export const routes: Routes = [

  // Default route
  {
    path: '',
    redirectTo: 'home',
    pathMatch: 'full'
  },

  // Static routes
  {
    path: 'home',
    component: Home
  },
  {
    path: 'about',
    component: About
  },
  {
    path: 'students',
    component: Students
  },

  // Dynamic route
  {
    path: 'students/:id',
    component: StudentDetails
  },

  // Invalid route
  {
    path: '**',
    redirectTo: 'home'
  }

];
