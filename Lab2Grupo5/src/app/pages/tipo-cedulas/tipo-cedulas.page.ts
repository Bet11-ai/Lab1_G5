import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { IonContent, IonHeader, IonTitle, IonToolbar } from '@ionic/angular/standalone';

@Component({
  selector: 'app-tipo-cedulas',
  templateUrl: './tipo-cedulas.page.html',
  styleUrls: ['./tipo-cedulas.page.scss'],
  standalone: true,
  imports: [IonContent, IonHeader, IonTitle, IonToolbar, CommonModule, FormsModule]
})
export class TipoCedulasPage implements OnInit {

  constructor() { }

  ngOnInit() {
  }

}
