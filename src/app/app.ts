import { Component, OnInit } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { Navbar } from './navbar/navbar';
import { AuthService } from './auth-service';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet, Navbar],
  templateUrl: './app.html',
  styleUrls: ['./app.css']
})
export class App implements OnInit {

  constructor(private authService: AuthService) {}

  ngOnInit(): void {
  this.authService.checkLogin().subscribe({
    next: user => {
      this.authService.setUser(user);
    },
    error: () => {
      this.authService.clearUser();
    }
  });
}
}