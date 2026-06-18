import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { catchError, map, Observable, of } from 'rxjs';
import { environment } from '../../environments/environment';
import { TipoCedula } from '../models/tipo-cedula';

const baseUrl = environment.baseUrl;

@Injectable({
  providedIn: 'root'
})
export class TipoCedulaService {

  private http = inject(HttpClient);

  listar(): Observable<any> {
    return this.http.get(`${baseUrl}/TipoCedula`).pipe(
      map(resp => resp),
      catchError(error => this.handleError(error))
    );
  }

  insertar(tipoCedula: TipoCedula): Observable<any> {
    return this.http.post(`${baseUrl}/TipoCedula`, tipoCedula).pipe(
      map(resp => resp),
      catchError(error => this.handleError(error))
    );
  }

  private handleError(error: any) {
    console.error(error);
    return of(false);
  }
}