import { Injectable } from '@angular/core';
import { Application } from '../models/application';

@Injectable({
  providedIn: 'root'
})
export class ApplicationService {

  private applications: Application[] = [];

  private nextId = 1;

  // Add Application
  addApplication(application: Omit<Application, 'id'>): void {

    const newApplication: Application = {
      id: this.nextId++,
      ...application
    };

    this.applications.push(newApplication);

    console.log('Application Added:', newApplication);
  }

  // Get All Applications
  getAllApplications(): Application[] {

    return this.applications;
  }

  // Get Application By ID
  getApplicationById(id: number): Application | undefined {

    return this.applications.find(app => app.id === id);
  }

  // Delete Application
  deleteApplication(id: number): void {

    this.applications = this.applications.filter(
      app => app.id !== id
    );

  }

}