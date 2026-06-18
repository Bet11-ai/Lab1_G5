import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { catchError, map, Observable, of } from 'rxjs';
import { environment } from '../../environments/environment';
import { DetallePedido } from '../models/detalle-pedido';

const baseUrl = environment.baseUrl;

@Injectable({
  providedIn: 'root'
})
export class DetallePedidoService {

  private http = inject(HttpClient);

  listar(): Observable<any> {
    return this.http.get(`${baseUrl}/DetallePedido`).pipe(
      map(resp => resp),
      catchError(error => this.handleError(error))
    );
  }

  insertar(detalle: DetallePedido): Observable<any> {
    return this.http.post(`${baseUrl}/DetallePedido`, detalle).pipe(
      map(resp => resp),
      catchError(error => this.handleError(error))
    );
  }

  private handleError(error: any) {
    console.error(error);
    return of(false);
  }
}