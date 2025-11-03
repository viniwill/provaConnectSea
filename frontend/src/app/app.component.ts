import { Component } from '@angular/core';

@Component({
  selector: 'app-root',
  template: `
    <div style="padding:20px;font-family:Arial,Helvetica,sans-serif">
      <h1>Prova ConnectSea — Manifestos & Escalas</h1>
      
      <manifesto-escala></manifesto-escala>
      
      <div style="display:flex;gap:20px;margin-top:20px">
        <div style="flex:1">
          <h2>Manifestos</h2>
          <manifestos-list></manifestos-list>
        </div>
        <div style="flex:1">
          <h2>Escalas</h2>
          <escalas-list></escalas-list>
        </div>
      </div>
    </div>
  `
})
export class AppComponent { }
