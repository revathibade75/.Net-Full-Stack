import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { Application } from '../../models/application';
import { ApplicationService } from '../../services/application';
@Component({
  selector: 'app-applications',
  standalone: true,
  imports: [CommonModule, RouterLink, ReactiveFormsModule],
  templateUrl: './applications.html',
  styleUrl: './applications.css'
})
export class Applications implements OnInit {

  applications: Application[] = [];
  searchControl = new FormControl('');

roleControl = new FormControl('');

  searchText: string = '';

  selectedRole: string = '';

  jobRoles: string[] = [
    'Frontend Developer',
    'Backend Developer',
    'Full Stack Developer',
    'Software Tester',
    'Data Analyst',
    'UI/UX Designer'
  ];

  constructor(
    private applicationService: ApplicationService
  ) {}

  ngOnInit(): void {
    this.loadApplications();
  }

  // Load all applications
  loadApplications(): void {
    this.applications = this.applicationService.getAllApplications();
  }

  // Search and Filter
  // Search and Filter
get filteredApplications(): Application[] {

  const search = (this.searchControl.value || '').toLowerCase().trim();

  const role = this.roleControl.value || '';

  return this.applications.filter(app => {

    const name = app.personalInformation.fullName.toLowerCase();

    return name.includes(search) &&
      (role === '' || app.professionalInformation.jobRole === role);

  });

}

  // Delete Application
  deleteApplication(id: number): void {

    const confirmDelete = confirm(
      'Are you sure you want to delete this application?'
    );

    if (confirmDelete) {

      this.applicationService.deleteApplication(id);

      this.loadApplications();

    }

  }

}