import { Component } from '@angular/core';
import { Router } from '@angular/router';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [],
  templateUrl: './home.html',
  styleUrl: './home.css'
})
export class Home {

  hospitalName = 'City Care Hospital';

  description = 'Providing quality healthcare with experienced doctors and modern medical facilities.';

  hospitalImage = 'https://images.unsplash.com/photo-1586773860418-d37222d8fce3?w=1000';

  constructor(private router: Router) {}

  bookAppointment() {
    this.router.navigate(['/appointments']);
  }
}