
import { Component, ViewChild } from '@angular/core';

import { Appointment } from '../../models/appointment';

import { AppointmentForm } from '../appointment-form/appointment-form';
import { AppointmentList } from '../appointment-list/appointment-list';
import { AppointmentSummary } from '../appointment-summary/appointment-summary';

@Component({
  selector: 'app-appointments',
  standalone: true,
  imports: [
    AppointmentForm,
    AppointmentList,
    AppointmentSummary
  ],
  templateUrl: './appointments.html',
  styleUrl: './appointments.css'
})
export class Appointments {

  appointments: Appointment[] = [];

  @ViewChild(AppointmentForm)
  appointmentForm!: AppointmentForm;

  addAppointment(newAppointment: Appointment) {
    this.appointments = [
      ...this.appointments,
      newAppointment
    ];
  }

  cancelAppointment(id: number) {
    this.appointments = this.appointments.map(appointment =>
      appointment.id === id
        ? { ...appointment, status: 'Cancelled' }
        : appointment
    );
  }

  clearForm() {
    this.appointmentForm.resetAppointmentForm();
  }

  focusPatientName() {
    this.appointmentForm.focusPatientName();
  }
}
