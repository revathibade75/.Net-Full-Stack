
import { Component } from '@angular/core';

import { Header } from './components/header/header';
import { Footer } from './components/footer/footer';
import { Movies } from './components/movies/movies';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [
    Header,
    Footer,
    Movies
  ],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {
}
