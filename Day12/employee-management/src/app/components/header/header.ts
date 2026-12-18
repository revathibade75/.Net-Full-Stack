
import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterLink, NavigationEnd } from '@angular/router';
import { AuthService } from '../../services/auth';
import { filter } from 'rxjs';

@Component({
  selector: 'app-header',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './header.html',
  styleUrl: './header.css'
})
export class Header {

  isLoggedIn = false;
  role: string | null = null;

  constructor(
    private authService: AuthService,
    private router: Router
  ) {

    this.updateUser();

    this.router.events
      .pipe(filter(event => event instanceof NavigationEnd))
      .subscribe(() => {
        this.updateUser();
      });
  }

  updateUser(): void {
    this.isLoggedIn = this.authService.isLoggedIn();
    this.role = this.authService.getRole();
  }

  logout(): void {
    this.authService.logout();
    this.updateUser();
    this.router.navigate(['/login']);
  }
}
