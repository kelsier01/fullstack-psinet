import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Router } from '@angular/router';
import { tap } from 'rxjs';
import { environment } from '../../environments/environment';

@Injectable({
  providedIn: 'root',
})
export class Auth {
  //Instancio las depedencias
  private http = inject(HttpClient);
  private router = inject(Router);

  //instanciamos las varaibles de entorno
  private apiUrl = `${environment.apiUrl}/auth/`;

  login(credentials: { email: string, password: string}){
    return this.http.post<any>(this.apiUrl+'login', credentials).pipe(
      tap((response: { accessToken: string, email: string, expiresIn: number})=> {
        localStorage.setItem('token', response.accessToken);
        this.router.navigate(['/ticket']);
      }),
    )
  }
  logout(){
    localStorage.removeItem('token');
    this.router.navigate(['/login']);
  }

  register(credentials: any) {
    return this.http.post<any>(this.apiUrl+'register', credentials);
  }

  getToken(): string | null {
    return localStorage.getItem('token');
  }

  isLoggedIn(){
    return !!this.getToken();
  }

}
