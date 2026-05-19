import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BehaviorSubject } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class AuthService {

  private apiUrl = 'http://localhost:5000/api/auth';

  private currentUserSubject = new BehaviorSubject<any | null>(null);
  currentUser$ = this.currentUserSubject.asObservable();

  constructor(private http: HttpClient) {}

  signup(email: string, password: string, role: string) {
    return this.http.post<any>(
      `${this.apiUrl}/signup`,
      { email, password, role },
      { withCredentials: true }
    );
  }

  login(email: string, password: string, role: string) {
    return this.http.post<any>(
      `${this.apiUrl}/login`,
      { email, password, role },
      { withCredentials: true }
    );
  }

  checkLogin() {
    return this.http.get<any>(
      `${this.apiUrl}/me`,
      { withCredentials: true }
    );
  }

  logout() {
    return this.http.post<any>(
      `${this.apiUrl}/logout`,
      {},
      { withCredentials: true }
    );
  }

  setUser(user: any) {
    if (!user) {
      this.currentUserSubject.next(null);
      return;
    }

    this.currentUserSubject.next({
      email: user.email || user.Email,
      role: user.role || user.Role,
      name: user.name || user.Name
    });
  }

  clearUser() {
    this.currentUserSubject.next(null);
  }

  getrole(): string {
    return this.currentUserSubject.value?.role || '';
  }

  get_user(): any {
    return this.currentUserSubject.value;
  }

  isLoggedIn(): boolean {
    return this.currentUserSubject.value !== null;
  }
}