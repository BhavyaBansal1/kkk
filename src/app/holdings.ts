import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';

@Injectable({
  providedIn: 'root',
})
export class Holdings {

  private apiUrl = 'http://localhost:5000/api';

  list: any[] = [];

  constructor(private http: HttpClient) {}

  get_all_Holdings() {
    return this.http.get<any[]>(
      `${this.apiUrl}/holdings`,
      { withCredentials: true }
    );
  }

  getBalance() {
    return this.http.get<number>(
      `${this.apiUrl}/balance`,
      { withCredentials: true }
    );
  }

  getTransactions() {
    return this.http.get<any[]>(
      `${this.apiUrl}/transactions`,
      { withCredentials: true }
    );
  }

  updatePrices() {
    return this.http.post<any[]>(
      `${this.apiUrl}/holdings/update-prices`,
      {},
      { withCredentials: true }
    );
  }

  buy(stockName: string, quantity: number, type: string, price: number) {
    return this.http.post<any>(
      `${this.apiUrl}/trade/buy`,
      {
        stockName,
        quantity,
        type,
        price
      },
      { withCredentials: true }
    );
  }

  sell(stockName: string, quantity: number, type: string, price: number) {
    return this.http.post<any>(
      `${this.apiUrl}/trade/sell`,
      {
        stockName,
        quantity,
        type,
        price
      },
      { withCredentials: true }
    );
  }

  resetPortfolio() {
    return this.http.post<any>(
      `${this.apiUrl}/portfolio/reset`,
      {},
      { withCredentials: true }
    );
  }

  getQuantity(stockName: string): number {
    if (!stockName) {
      return 0;
    }

    const stock = this.list.find(s =>
      (s.stockName || s.StockName)?.toLowerCase() === stockName.toLowerCase()
    );

    return stock ? (stock.quantity || stock.Quantity || 0) : 0;
  }
}