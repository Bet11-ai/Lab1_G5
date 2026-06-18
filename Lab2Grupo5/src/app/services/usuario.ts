import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { catchError, map, Observable, of } from 'rxjs';
import { environment } from '../../environments/environment';
import { Usuario } from '../models/usuario';

const baseUrl = environment.baseUrl;

@Injectable({
  providedIn: 'root'
})
export class UsuarioService {

  private http = inject(HttpClient);

  listar(): Observable<any> {
    return this.http.get(`${baseUrl}/Usuario`).pipe(
      map(resp => resp),
      catchError(error => this.handleError(error))
    );
  }

  insertar(usuario: Usuario): Observable<any> {
    return this.http.post(`${baseUrl}/Usuario`, usuario).pipe(
      map(resp => resp),
      catchError(error => this.handleError(error))
    );
  }

  private handleError(error: any) {
    console.error(error);
    return of(false);
  }
}