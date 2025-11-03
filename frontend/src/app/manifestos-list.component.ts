import { Component, OnInit } from '@angular/core';
import { HttpClient } from '@angular/common/http';

@Component({
  selector: 'manifestos-list',
  template: `
    <div *ngIf="loading">Carregando...</div>
    <div *ngIf="error" style="color: red;">Erro: {{error}}</div>
    <div *ngIf="!loading && !error">
      <div *ngFor="let m of items" style="border:1px solid #ddd;padding:10px;margin:10px 0;border-radius:5px">
        <div style="display:flex;justify-content:space-between;align-items:center">
          <div>
            <strong>{{m.numero}}</strong> — {{m.tipo}} — {{m.navio}}<br />
            <small>{{m.portoOrigem}} → {{m.portoDestino}}</small>
          </div>
          <button (click)="verVinculacoes(m.id)" 
                  style="padding:5px 10px;background:#28a745;color:white;border:none;border-radius:3px;cursor:pointer">
            Ver Vinculações
          </button>
        </div>
        <div *ngIf="vinculacoes[m.id]" style="margin-top:10px;padding:10px;background:#f8f9fa;border-radius:3px">
          <strong>Escalas Vinculadas:</strong>
          <div *ngIf="vinculacoes[m.id].length === 0" style="color:#666;font-style:italic">
            Nenhuma escala vinculada
          </div>
          <ul *ngIf="vinculacoes[m.id].length > 0" style="margin:5px 0;padding-left:20px">
            <li *ngFor="let v of vinculacoes[m.id]">
              {{v.escala.navio}} - {{v.escala.porto}} - {{v.escala.status}}
              <small style="color:#666">({{v.dataVinculacao | date:'short'}})</small>
            </li>
          </ul>
        </div>
      </div>
    </div>
  `
})
export class ManifestosListComponent implements OnInit {
  items: any[] = [];
  loading = true;
  error: string | null = null;
  vinculacoes: {[key: number]: any[]} = {};

  constructor(private http: HttpClient) {}

  ngOnInit(): void {
    this.http.get<any[]>('/api/manifestos').subscribe({
      next: (data) => {
        this.items = data;
        this.loading = false;
      },
      error: (err) => {
        this.error = 'Falha ao carregar manifestos';
        this.loading = false;
        console.error(err);
      }
    });
  }

  verVinculacoes(manifestoId: number): void {
    if (this.vinculacoes[manifestoId]) {
      // Se já carregou, toggle visibility
      delete this.vinculacoes[manifestoId];
      return;
    }

    this.http.get<any[]>(`/api/manifestoescalas/manifesto/${manifestoId}`).subscribe({
      next: (data) => {
        this.vinculacoes[manifestoId] = data;
      },
      error: (err) => {
        console.error('Erro ao carregar vinculações:', err);
        this.vinculacoes[manifestoId] = [];
      }
    });
  }
}
