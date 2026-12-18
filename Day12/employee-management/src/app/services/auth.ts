
import { Injectable } from '@angular/core';
import { User } from '../models/user.model';

@Injectable({
  providedIn: 'root'
})
export class AuthService {

  private users: User[] = [
    {
      email: 'admin@gmail.com',
      password: 'Admin@123',
      role: 'ADMIN'
    },
    {
      email: 'employee@gmail.com',
      password: 'Employee@123',
      role: 'EMPLOYEE'
    }
  ];

  login(email: string, password: string): boolean {

    const user = this.users.find(
      u => u.email === email && u.password === password
    );

    if (user) {
      localStorage.setItem('user', JSON.stringify(user));
      return true;
    }

    return false;
  }

  getUser(): User | null {
    const user = localStorage.getItem('user');

    return user ? JSON.parse(user) as User : null;
  }

  isLoggedIn(): boolean {
    return this.getUser() !== null;
  }

  getRole(): string | null {
    return this.getUser()?.role ?? null;
  }

  logout(): void {
    localStorage.removeItem('user');
  }
}
