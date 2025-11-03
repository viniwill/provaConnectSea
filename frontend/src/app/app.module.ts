import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { HttpClientModule } from '@angular/common/http';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { AppComponent } from './app.component';
import { ManifestosListComponent } from './manifestos-list.component';
import { EscalasListComponent } from './escalas-list.component';
import { ManifestoEscalaComponent } from './manifesto-escala.component';

@NgModule({
  declarations: [AppComponent, ManifestosListComponent, EscalasListComponent, ManifestoEscalaComponent],
  imports: [BrowserModule, HttpClientModule, CommonModule, FormsModule],
  bootstrap: [AppComponent]
})
export class AppModule { }
