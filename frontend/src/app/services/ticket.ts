import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { environment } from '../../environments/environment';

@Injectable({
  providedIn: 'root',
})
export class TicketService {
  private http = inject(HttpClient);
  private apiUrl = `${environment.apiUrl}/tickets`

  createTicket(data: any){
    return this.http.post(this.apiUrl, data);
  }

  getTickets(){
    return this.http.get<any[]>(this.apiUrl);
  }

  getTicket(id: number){
    return this.http.get(`${this.apiUrl}/${id}`);
  }

  updateTicket(id: number, data: any){
    return this.http.put(`${this.apiUrl}/${id}`, data);
  }

  deleteTicket(id: number){
    return this.http.delete(`${this.apiUrl}/${id}`);
  }
}
