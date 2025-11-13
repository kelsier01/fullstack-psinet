import { Routes } from '@angular/router';
import { Login } from './auth/login/login';
import { Ticket } from './ticket/ticket/ticket';
import { authGuard } from './auth/auth-guard';


export const routes: Routes = [
    {
        path: 'login',
        component: Login
    },
    {
        path: 'ticket',
        component: Ticket,
        canActivate: [authGuard]
    },
    { 
        path: '', 
        redirectTo: '/login', 
        pathMatch: 'full' 
    },
    { 
        path: '**', 
        redirectTo: '/login' 
    }
];
