import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { catchError, map, Observable, of } from 'rxjs';
import { environment } from '../../environments/environment';
import { Categoria } from '../models/categoria';

const baseUrl = environment.baseUrl;

@Injectable({
  providedIn: 'root'
})
export class CategoriaService {
  private http = inject(HttpClient);

  listar(): Observable<any> {
    return this.http.get(`${baseUrl}/Categoria`).pipe(
      map((resp) => resp),
      catchError((error: any) => this.handleError(error))
    );
  }

  insertar(categoria: Categoria): Observable<any> {
    return this.http.post(`${baseUrl}/Categoria`, categoria).pipe(
      map((resp) => resp),
      catchError((error: any) => this.handleError(error))
    );
  }

  private handleError(error: any) {
    console.error(error);
    return of(false);
  }
}