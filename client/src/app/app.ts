import { Component, inject, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';

@Component({
  selector: 'app-root',
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {
  private http = inject(HttpClient);
  protected readonly status = signal('Checking API...');

  constructor() {
    this.http.get<{ status: string; time: string }>('/api/v1/health').subscribe({
      next: r => this.status.set(`API says: ${r.status} at ${r.time}`),
      error: () => this.status.set('API not reachable')
    });
  }
}
