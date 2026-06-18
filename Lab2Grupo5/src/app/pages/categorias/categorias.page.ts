import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';

import {
  IonContent,
  IonHeader,
  IonTitle,
  IonToolbar,
  IonList,
  IonItem,
  IonLabel,
  IonText,
  IonInput,
  IonButton,
  IonToggle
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
    IonInput,
    IonButton,
    IonToggle,
    CommonModule,
    ReactiveFormsModule
  ]
})
export class CategoriasPage implements OnInit {
  private categoriaService = inject(CategoriaService);
  private fb = inject(FormBuilder);

  categorias: Categoria[] = [];

  formulario = this.fb.group({
    categoriaId: [0],
    nombreCategoria: ['', Validators.required],
    activo: [true]
  });

  ngOnInit() {
    this.cargarCategorias();
  }

  cargarCategorias() {
    this.categoriaService.listar().subscribe((resp: any) => {
      console.log(resp);
      this.categorias = resp.valorRetorno ?? [];
    });
  }

  guardarCategoria() {
    const categoria: Categoria = {
      categoriaId: this.formulario.value.categoriaId ?? 0,
      nombreCategoria: this.formulario.value.nombreCategoria ?? '',
      activo: this.formulario.value.activo ?? true,
      creadoEn: new Date().toISOString(),
      creadoPor: 'admin',
      actualizadoEn: new Date().toISOString(),
      actualizadoPor: 'admin'
    };

    this.categoriaService.insertar(categoria).subscribe((resp: any) => {
      console.log(resp);
      this.formulario.reset({
        categoriaId: 0,
        nombreCategoria: '',
        activo: true
      });
      this.cargarCategorias();
    });
  }
}