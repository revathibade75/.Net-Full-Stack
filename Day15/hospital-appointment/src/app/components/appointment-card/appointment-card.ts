
import { Component, Input, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Appointment } from '../../models/appointment';

@Component({
  selector: 'app-appointment-card',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './appointment-card.html',
  styleUrl: './appointment-card.css'
})
export class AppointmentCard {

  @Input() appointment!: Appointment;

  @Output() cancelAppointment = new EventEmitter<number>();

  onCancel() {
    this.cancelAppointment.emit(this.appointment.id);
  }
}
