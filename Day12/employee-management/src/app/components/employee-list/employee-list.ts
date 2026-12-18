
import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Employee } from '../../models/employee.model';
import { employees } from '../../data/employees';

@Component({
  selector: 'app-employee-list',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './employee-list.html',
  styleUrl: './employee-list.css'
})
export class EmployeeList {

  employeeList: Employee[] = [...employees];

  addEmployee(): void {

    const name = prompt('Enter employee name:');
    const email = prompt('Enter employee email:');

    if (!name || !email) {
      return;
    }

    const newEmployee: Employee = {
      id: Date.now(),
      name,
      email,
      designation: 'New Employee',
      department: 'General',
      salary: 25000,
      phone: 'Not provided'
    };

    this.employeeList.push(newEmployee);
  }

  editEmployee(employee: Employee): void {

    const newName = prompt('Enter new employee name:', employee.name);

    if (newName?.trim()) {
      employee.name = newName.trim();
    }
  }

  deleteEmployee(id: number): void {

    const confirmDelete = confirm(
      'Are you sure you want to delete this employee?'
    );

    if (confirmDelete) {
      this.employeeList = this.employeeList.filter(
        employee => employee.id !== id
      );
    }
  }
}
