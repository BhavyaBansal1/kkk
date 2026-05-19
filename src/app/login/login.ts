import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../auth-service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './login.html',
  styleUrls: ['./login.css']
})
export class Login {

  email: string = '';
  password: string = '';
  role: string = '';
  error: string = '';

  constructor(
    private authService: AuthService,
    private router: Router
  ) {}

  login() {
  this.error = '';

  this.authService.login(this.email, this.password, this.role).subscribe({
    next: res => {
      this.authService.setUser(res.user || res.User);
      alert('Login successful');
      this.router.navigate(['/dashboard']);
    },
    error: err => {
      this.error = err.error || 'Login failed';
    }
  });
}
}