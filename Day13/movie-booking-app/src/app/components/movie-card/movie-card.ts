
import { Component, Input, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';

import { Movie } from '../../models/movie.model';

import { MovieHighlight } from '../../directives/movie-highlight';
import { TrendingMovie } from '../../directives/trending-movie';

import { DiscountPipe } from '../../pipes/discount-pipe';
import { MovieDurationPipe } from '../../pipes/movie-duration-pipe';
@Component({
  selector: 'app-movie-card',
  standalone: true,
  imports: [
    CommonModule,
    MovieHighlight,
    TrendingMovie,
    DiscountPipe,
    MovieDurationPipe
  ],
  templateUrl: './movie-card.html',
  styleUrl: './movie-card.css'
})
export class MovieCard {

  @Input() movie!: Movie;

  @Output() bookTicket = new EventEmitter<number>();

  bookNow(): void {
    this.bookTicket.emit(this.movie.id);
  }

  getRatingColor(): string {

    if (this.movie.rating >= 8) {
      return 'green';
    }

    if (this.movie.rating >= 5) {
      return 'orange';
    }

    return 'red';
  }

  getStatusClass(): string {

    switch (this.movie.status) {

      case 'Now Showing':
        return 'bg-success';

      case 'Coming Soon':
        return 'bg-warning text-dark';

      case 'Housefull':
        return 'bg-danger';

      default:
        return 'bg-secondary';
    }
  }
}
