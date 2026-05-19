import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';

@Injectable({
  providedIn: 'root',
})
export class BalanceService {

  private apiUrl = 'http://localhost:5000/api';

  balanceamount: number = 10000;

  constructor(private http: HttpClient) {}

  getBalance() {
    return this.http.get<number>(
      `${this.apiUrl}/balance`,
      { withCredentials: true }
    );
  }

  setBalance(amount: number) {
    this.balanceamount = amount;
  }
}