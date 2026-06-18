import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { catchError, map, Observable, of } from 'rxjs';
import { environment } from '../../environments/environment';
import { Producto } from '../models/producto';

const baseUrl = environment.baseUrl;

@Injectable({
  providedIn: 'root'
})
export class ProductoService {

  private http = inject(HttpClient);

  listar(): Observable<any> {
    return this.http.get(`${baseUrl}/Producto`).pipe(
      map(resp => resp),
      catchError(error => this.handleError(error))
    );
  }

  insertar(producto: Producto): Observable<any> {
    return this.http.post(`${baseUrl}/Producto`, producto).pipe(
      map(resp => resp),
      catchError(error => this.handleError(error))
    );
  }

  private handleError(error: any) {
    console.error(error);
    return of(false);
  }
}