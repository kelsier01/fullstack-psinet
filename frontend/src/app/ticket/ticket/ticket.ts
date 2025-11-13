import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, inject, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatTableModule } from '@angular/material/table';
import { TicketService } from '../../services/ticket';
@Component({
  selector: 'app-ticket',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatButtonModule,
    MatTableModule,
    MatIconModule
  ],
  templateUrl: './ticket.html',
  styleUrl: './ticket.css',
})
export class Ticket implements OnInit{

  private fb = inject(FormBuilder);
  private ticketService = inject(TicketService);
  private cdr = inject(ChangeDetectorRef);

  ticketForm: FormGroup;
  filterForm: FormGroup;

  allTickets: any[] = [];
  filteredTickets: any[] = [];

  columnas: string[] = ['id', 'titulo', 'descripcion', 'prioridad', 'estado','acciones']
  editarTicketId: number | null = null;

  prioridades = ['Baja', 'Media', 'Alta'];
  estados = ['Nuevo', 'En Progreso', 'Resuelto'];

  constructor(){
    this.ticketForm = this.fb.group({
      titulo: ['', Validators.required],
      descripcion: ['', Validators.required],
      prioridad: ['Media', Validators.required],
      estado: ['Abierto', Validators.required],
      usuarioId: [1, Validators.required]
    });

    this.filterForm = this.fb.group({
      estado: [null],
      prioridad: [null]
    });
  }

  ngOnInit(): void {
    this.loadTickets();
    this.filterForm.valueChanges.subscribe(filters => {
      this.applyFilters(filters);
    });

  }

  loadTickets(): void {
    this.ticketService.getTickets().subscribe(data => {
      this.allTickets = data;
      this.filteredTickets = data;
      this.cdr.detectChanges();
    });
  }

  applyFilters(filters: any): void {
    let tempTickets = [...this.allTickets];
    if(filters.estado){
      tempTickets = tempTickets.filter(ticket => ticket.estado === filters.estado);
    }
    if(filters.prioridad){
      tempTickets = tempTickets.filter(ticket => ticket.prioridad === filters.prioridad);
    }

    this.filteredTickets = tempTickets;
    this.cdr.detectChanges();
  }

  clearFilters(): void {
    this.filterForm.reset({
      estado: null,
      prioridad: null
    });
  }

  resetForm(): void {
    this.ticketForm.reset({
      prioridad: 'Media',
      estado: 'Abierto',
      usuarioId: 1
    });
    this.editarTicketId = null;
  }

  onSubmit(){
    if(this.ticketForm.invalid) return;
    if(this.editarTicketId){
      const ticketData = {...this.ticketForm.value, id: this.editarTicketId};
      this.ticketService.updateTicket(this.editarTicketId, ticketData).subscribe(()=>{
        this.loadTickets();
        this.resetForm();
      });
    }else{
      this.ticketService.createTicket(this.ticketForm.value).subscribe(()=>{
        this.loadTickets();
        this.resetForm();
      });
    }
  }

  onEdit(ticket: any): void {
    this.editarTicketId = ticket.id;
    this.ticketForm.patchValue({
      titulo: ticket.titulo,
      descripcion: ticket.descripcion,
      prioridad: ticket.prioridad,
      estado: ticket.estado,
      usuarioId: ticket.usuarioId
    });
  }

  onDelete(id: number): void {
    if(confirm('¿Estas seguro de eliminar el ticket?')){
      this.ticketService.deleteTicket(id).subscribe(()=>{
        this.loadTickets();
      });
    }
  }

  








}
