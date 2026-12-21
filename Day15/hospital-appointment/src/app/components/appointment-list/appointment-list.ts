
import { Component, Input, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

import { Appointment } from '../../models/appointment';
import { AppointmentCard } from '../appointment-card/appointment-card';

@Component({
  selector: 'app-appointment-list',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    AppointmentCard
  ],
  templateUrl: './appointment-list.html',
  styleUrl: './appointment-list.css'
})
export class AppointmentList {

  @Input() appointments: Appointment[] = [];

  @Output() cancellationRequested = new EventEmitter<number>();

  searchText = '';

  selectedDepartment = '';

  departments = [
    'General Medicine',
    'Cardiology',
    'Dermatology',
    'Orthopedics',
    'Neurology'
  ];

  get filteredAppointments(): Appointment[] {

    return this.appointments.filter(appointment => {

      const matchesName = appointment.patientName
        .toLowerCase()
        .includes(this.searchText.toLowerCase());

      const matchesDepartment =
        this.selectedDepartment === '' ||
        appointment.department === this.selectedDepartment;

      return matchesName && matchesDepartment;

    });
  }

  cancelAppointment(id: number) {
    this.cancellationRequested.emit(id);
  }
}
