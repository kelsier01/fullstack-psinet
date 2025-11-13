import { ChangeDetectorRef, Component, inject } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Auth } from '../../services/auth';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule
  ],
  templateUrl: './login.html',
  styleUrl: './login.css',
})
export class Login {
  private fb = inject(FormBuilder);
  private authService = inject(Auth);
  private cdr = inject(ChangeDetectorRef);

  loginForm: FormGroup;

  isRegisterMode = false; 
  loginError = false;         
  registerSuccess = false;    
  registerError: string | null = null;

  constructor(){
    this.loginForm = this.fb.group({
      email: ['', [Validators.required, Validators.email]],
      password: ['', [Validators.required, Validators.minLength(2)]]
    });
  }

  onSubmit(){
    if(this.loginForm.invalid) return;
    
    this.loginError = false;
    this.registerSuccess = false;
    this.registerError = null;

    if(this.isRegisterMode){
      this.authService.register(this.loginForm.value).subscribe({
        next: (response)=>{
          console.log("Registro exitoso", response);
          this.registerSuccess = true;
          this.toggleMode();
        },
        error: (err)=>{
          console.log("Registro error", err);
          if(err.status === 400){
            this.registerError = err.error;
          }else{
            this.registerError = "Error desconocido";
          }
        }
      });
    }else{
      this.authService.login(this.loginForm.value).subscribe({
        next: (response) => {
          console.log("Login exitso", response);
        },
        error: (error) => {
          console.log("Login error", error);
          this.loginError = true;
        }
      });
    }
  }

  toggleMode(): void {
    this.isRegisterMode = !this.isRegisterMode;
    this.loginError = false;
    this.registerSuccess = false;
    this.registerError = null;
    this.cdr.detectChanges();
  }
}
