import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

import {
  IonContent,
  IonHeader,
  IonTitle,
  IonToolbar,
  IonList,
  IonItem,
  IonLabel,
  IonText
} from '@ionic/angular/standalone';

import { CategoriaService } from '../../services/categoria';
import { Categoria } from '../../models/categoria';

@Component({
  selector: 'app-categorias',
  templateUrl: './categorias.page.html',
  styleUrls: ['./categorias.page.scss'],
  standalone: true,
  imports: [
    IonContent,
    IonHeader,
    IonTitle,
    IonToolbar,
    IonList,
    IonItem,
    IonLabel,
    IonText,
    CommonModule,
    FormsModule
  ]
})
export class CategoriasPage implements OnInit {

  private categoriaService = inject(CategoriaService);

  categorias: Categoria[] = [];

  constructor() { }

  ngOnInit() {
    this.cargarCategorias();
  }

  cargarCategorias() {
    this.categoriaService.listar().subscribe((resp: any) => {
      console.log(resp);
      this.categorias = resp.valorRetorno ?? [];
    });
  }
}