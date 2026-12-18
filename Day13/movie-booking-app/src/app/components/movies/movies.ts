
import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';

import { Movie } from '../../models/movie.model';
import { movies } from '../../data/movies';

import { MovieCard } from '../movie-card/movie-card';
import { FormsModule } from '@angular/forms';


@Component({
  selector: 'app-movies',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    MovieCard
  ],
  templateUrl: './movies.html',
  styleUrl: './movies.css'
})
export class Movies {

  movieList: Movie[] = [...movies];

  selectedLanguage: string = 'All';
  selectedStatus: string = 'All';
  selectedTiming: string = 'All';

  languages: string[] = [
    'All',
    'English',
    'Telugu'
  ];

  statuses: string[] = [
    'All',
    'Now Showing',
    'Coming Soon',
    'Housefull'
  ];

  get filteredMovies(): Movie[] {

    return this.movieList.filter(movie => {

      const languageMatch =
        this.selectedLanguage === 'All' ||
        movie.language === this.selectedLanguage;

      const statusMatch =
        this.selectedStatus === 'All' ||
        movie.status === this.selectedStatus;

      const timingMatch =
        this.selectedTiming === 'All' ||
        movie.showTimings.includes(this.selectedTiming);

      return languageMatch && statusMatch && timingMatch;

    });

  }

  get showTimings(): string[] {

    const timings = this.movieList.flatMap(
      movie => movie.showTimings
    );

    return [...new Set(timings)].sort();

  }

  bookTicket(movieId: number): void {

    const movie = this.movieList.find(
      item => item.id === movieId
    );

    if (!movie) {
      return;
    }

    if (movie.status !== 'Now Showing' || movie.availableSeats <= 0) {
      return;
    }

    movie.availableSeats--;

    if (movie.availableSeats === 0) {
      movie.status = 'Housefull';
    }

    alert(
      `Ticket booked successfully for ${movie.name}!\nRemaining seats: ${movie.availableSeats}`
    );

  }

}
