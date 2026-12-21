
import { Component, EventEmitter, Output, ElementRef, ViewChild } from '@angular/core';
import { FormsModule, NgForm } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { Appointment } from '../../models/appointment';

@Component({
  selector: 'app-appointment-form',
  standalone: true,
  imports: [FormsModule, CommonModule],
  templateUrl: './appointment-form.html',
  styleUrl: './appointment-form.css'
})
export class AppointmentForm {

  @Output() appointmentBooked = new EventEmitter<Appointment>();

  @ViewChild('patientNameInput')
  patientNameInput!: ElementRef;

  appointment = {
    patientName: '',
    email: '',
    phone: '',
    age: null as number | null,
    gender: '',
    department: '',
    doctorName: '',
    appointmentDate: '',
    appointmentTime: '',
    reason: '',
    terms: false
  };

  today = new Date().toLocaleDateString('en-CA');

  departments = [
    'General Medicine',
    'Cardiology',
    'Dermatology',
    'Orthopedics',
    'Neurology'
  ];

  doctors: any = {
  'General Medicine': ['Dr. Ravi', 'Dr. Priya'],
  'Cardiology': ['Dr. Kumar', 'Dr. Anjali'],
  'Dermatology': ['Dr. Sneha'],
  'Orthopedics': ['Dr. Raj'],
  'Neurology': ['Dr. Arun']
};

  availableDoctors: string[] = [];

  onDepartmentChange() {
    this.availableDoctors = this.doctors[this.appointment.department] || [];
    this.appointment.doctorName = '';
  }

  onSubmit(form: NgForm) {

    if (form.invalid || !this.appointment.terms) {
      return;
    }

    const newAppointment: Appointment = {
      id: Date.now(),
      patientName: this.appointment.patientName,
      email: this.appointment.email,
      phone: this.appointment.phone,
      age: Number(this.appointment.age),
      gender: this.appointment.gender,
      department: this.appointment.department,
      doctorName: this.appointment.doctorName,
      appointmentDate: this.appointment.appointmentDate,
      appointmentTime: this.appointment.appointmentTime,
      reason: this.appointment.reason,
      status: 'Confirmed'
    };

    this.appointmentBooked.emit(newAppointment);

    this.resetAppointmentForm(form);
  }

  resetAppointmentForm(form?: NgForm) {

    this.appointment = {
      patientName: '',
      email: '',
      phone: '',
      age: null,
      gender: '',
      department: '',
      doctorName: '',
      appointmentDate: '',
      appointmentTime: '',
      reason: '',
      terms: false
    };

    this.availableDoctors = [];

    form?.resetForm(this.appointment);
  }

  focusPatientName() {
    this.patientNameInput.nativeElement.focus();
  }
}
