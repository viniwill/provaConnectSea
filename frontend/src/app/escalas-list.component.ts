import { Component, OnInit } from '@angular/core';
import { HttpClient } from '@angular/common/http';

@Component({
  selector: 'escalas-list',
  template: `
    <div *ngIf="loading">Carregando...</div>
    <div *ngIf="error" style="color: red;">Erro: {{error}}</div>
    <ul *ngIf="!loading && !error">
      <li *ngFor="let e of items">
        <strong>{{e.navio}}</strong> — {{e.porto}} — <em>{{e.status}}</em><br />
        <small>ETA: {{e.eta | date:'short'}}</small>
      </li>
    </ul>
  `
})
export class EscalasListComponent implements OnInit {
  items: any[] = [];
  loading = true;
  error: string | null = null;

  constructor(private http: HttpClient) {}

  ngOnInit(): void {
    this.http.get<any[]>('/api/escalas').subscribe({
      next: (data) => {
        this.items = data;
        this.loading = false;
      },
      error: (err) => {
        this.error = 'Falha ao carregar escalas';
        this.loading = false;
        console.error(err);
      }
    });
  }
}
