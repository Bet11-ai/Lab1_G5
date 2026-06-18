import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { catchError, map, Observable, of } from 'rxjs';
import { environment } from '../../environments/environment';
import { Pedido } from '../models/pedido';

const baseUrl = environment.baseUrl;

@Injectable({
  providedIn: 'root'
})
export class PedidoService {

  private http = inject(HttpClient);

  listar(): Observable<any> {
    return this.http.get(`${baseUrl}/Pedido`).pipe(
      map(resp => resp),
      catchError(error => this.handleError(error))
    );
  }

  insertar(pedido: Pedido): Observable<any> {
    return this.http.post(`${baseUrl}/Pedido`, pedido).pipe(
      map(resp => resp),
      catchError(error => this.handleError(error))
    );
  }

  private handleError(error: any) {
    console.error(error);
    return of(false);
  }
}