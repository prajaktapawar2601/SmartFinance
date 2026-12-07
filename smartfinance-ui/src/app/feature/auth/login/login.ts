
import { Component } from '@angular/core';
import {
  FormBuilder,
  FormGroup,
  Validators,
  ReactiveFormsModule
} from '@angular/forms';

import { AuthService } from '../../../core/services/auth.service';
import { Router } from '@angular/router';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [ReactiveFormsModule],
  templateUrl: './login.html',
  styleUrl: './login.css'
})
export class Login {

  loginForm: FormGroup;

  constructor(
    private fg: FormBuilder,
    private authService: AuthService,
    private router:Router

  ) {
    this.loginForm = this.fg.group({
      email: ['', [Validators.required, Validators.email]],
      password: ['', [Validators.required, Validators.minLength(6)]]
    });
  }

  onsubmit() {
  
  console.log('Login Button Clicked');
    if (this.loginForm.invalid) {
      this.loginForm.markAllAsTouched();
      return;
    }
 debugger;
    this.authService.login(this.loginForm.value).subscribe({
      next: (response: any) => {
  console.log('Login Successful:', response);

  localStorage.setItem('token', response.token);
  localStorage.setItem('user', JSON.stringify(response.user));

  this.router.navigate(['/dashboard']);
},

      error: (error: any) => {

        console.log('Login Failed:', error);

      }

    });
  }
}
