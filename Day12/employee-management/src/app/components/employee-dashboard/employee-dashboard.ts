
import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';

interface Task {
  id: number;
  title: string;
  description: string;
  status: string;
}

@Component({
  selector: 'app-employee-dashboard',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './employee-dashboard.html',
  styleUrl: './employee-dashboard.css'
})
export class EmployeeDashboard {

  employee = {
    name: 'Rahul Sharma',
    email: 'employee@gmail.com',
    designation: 'Software Developer',
    department: 'IT',
    phone: '9876543210'
  };

  tasks: Task[] = [
    {
      id: 1,
      title: 'Complete Angular Assignment',
      description: 'Develop an employee management application.',
      status: 'Completed'
    },
    {
      id: 2,
      title: 'Develop Login Page',
      description: 'Create a responsive login page using Bootstrap.',
      status: 'In Progress'
    },
    {
      id: 3,
      title: 'Testing Application',
      description: 'Perform application testing and fix errors.',
      status: 'Pending'
    },
    {
      id: 4,
      title: 'Update Documentation',
      description: 'Prepare project documentation.',
      status: 'Pending'
    }
  ];

}
