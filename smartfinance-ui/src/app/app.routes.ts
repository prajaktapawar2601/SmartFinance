import { Routes } from '@angular/router';
import { Login } from './feature/auth/login/login';
import { Register } from './feature/auth/register/register';
import { Dashboard } from './feature/dashboard/dashboard';

export const  routes: Routes = [
{
    path:'',
    redirectTo:'login',
    pathMatch:'full'
},
{
    path:'login',
    component:Login
},
{
    path:'register',
    component:Register
},
{
    path:'dashboard',
    component:Dashboard
}

];
