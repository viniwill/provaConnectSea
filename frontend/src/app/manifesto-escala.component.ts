import { Component, OnInit } from '@angular/core';
import { HttpClient } from '@angular/common/http';

@Component({
  selector: 'manifesto-escala',
  template: `
    <div style="padding:20px;border:1px solid #ccc;margin:20px 0">
      <h3>Manifesto-Escala</h3>
      
      <div style="margin-bottom:15px">
        <label>Selecione um Manifesto:</label>
        <select [(ngModel)]="manifestoSelecionado" (change)="onManifestoChange()" style="width:100%;padding:5px;margin-top:5px">
          <option value="">-- Selecione --</option>
          <option *ngFor="let m of manifestos" [value]="m.id">
            {{m.numero}} - {{m.tipo}} - {{m.navio}}
          </option>
        </select>
      </div>

      <div style="margin-bottom:15px" *ngIf="manifestoSelecionado">
        <label>Selecione as Escalas:</label>
        <div style="max-height:150px;overflow-y:auto;border:1px solid #ddd;padding:10px;margin-top:5px">
          <div *ngFor="let e of escalas" style="margin:5px 0">
            <label>
              <input type="checkbox" [value]="e.id" (change)="onEscalaChange($event)" 
                     [disabled]="e.status === 'CANCELADA'">
              {{e.navio}} - {{e.porto}} - {{e.status}}
              <span *ngIf="e.status === 'CANCELADA'" style="color:red">(Cancelada)</span>
            </label>
          </div>
        </div>
      </div>

      <button (click)="vincular()" 
              [disabled]="!manifestoSelecionado || escalasIds.length === 0 || loading"
              style="padding:10px 20px;background:#007bff;color:white;border:none;cursor:pointer">
        {{loading ? 'Vinculando...' : 'Vincular'}}
      </button>

      <div *ngIf="mensagem" [style.color]="mensagem.includes('sucesso') ? 'green' : 'red'" 
           style="margin-top:10px">
        {{mensagem}}
      </div>
    </div>
  `
})
export class ManifestoEscalaComponent implements OnInit {
  manifestos: any[] = [];
  escalas: any[] = [];
  manifestoSelecionado: string = '';
  escalasIds: number[] = [];
  loading = false;
  mensagem = '';

  constructor(private http: HttpClient) {}

  ngOnInit(): void {
    this.carregarManifestos();
  }

  carregarManifestos(): void {
    this.http.get<any[]>('/api/manifestos').subscribe({
      next: (data) => this.manifestos = data,
      error: (err) => console.error('Erro ao carregar manifestos:', err)
    });
  }

  onManifestoChange(): void {
    this.escalasIds = [];
    this.escalas = [];
    this.mensagem = '';
    
    if (!this.manifestoSelecionado) return;
    
    const manifesto = this.manifestos.find(m => m.id == this.manifestoSelecionado);
    if (manifesto) {
      this.carregarEscalasPorNavio(manifesto.navio);
    }
  }

  carregarEscalasPorNavio(navio: string): void {
    this.http.get<any[]>(`/api/escalas/by-navio/${encodeURIComponent(navio)}`).subscribe({
      next: (data) => this.escalas = data,
      error: (err) => console.error('Erro ao carregar escalas:', err)
    });
  }

  onEscalaChange(event: any): void {
    const escalaId = parseInt(event.target.value);
    if (event.target.checked) {
      this.escalasIds.push(escalaId);
    } else {
      this.escalasIds = this.escalasIds.filter(id => id !== escalaId);
    }
  }

  vincular(): void {
    if (!this.manifestoSelecionado || this.escalasIds.length === 0) return;

    this.loading = true;
    this.mensagem = '';

    const request = {
      manifestoId: parseInt(this.manifestoSelecionado),
      escalaIds: this.escalasIds,
      usuario: 'Sistema'
    };

    this.http.post('/api/manifestoescalas/vincular', request).subscribe({
      next: (response: any) => {
        this.mensagem = 'Vinculação realizada com sucesso!';
        this.resetForm();
        this.loading = false;
      },
      error: (err) => {
        this.mensagem = 'Erro ao realizar vinculação: ' + (err.error?.message || err.message);
        this.loading = false;
      }
    });
  }

  resetForm(): void {
    this.manifestoSelecionado = '';
    this.escalasIds = [];
    // Desmarcar checkboxes
    const checkboxes = document.querySelectorAll('input[type="checkbox"]');
    checkboxes.forEach((cb: any) => cb.checked = false);
  }
}