import { Injectable } from '@angular/core';
import { CanActivate, Router, UrlTree } from '@angular/router';
import { Observable, map } from 'rxjs';
import { AuthService } from './auth-service';

@Injectable({
  providedIn: 'root'
})
export class controlauthGuard implements CanActivate {

  constructor(
    public auth: AuthService,
    public router: Router
  ) {}

  canActivate(): Observable<boolean | UrlTree> {
    return this.auth.checkLogin().pipe(
      map(user => {

        if (user && user.role === 'Trader') {
          return true;
        }

        return this.router.createUrlTree(['/dashboard']);
      })
    );
  }
}