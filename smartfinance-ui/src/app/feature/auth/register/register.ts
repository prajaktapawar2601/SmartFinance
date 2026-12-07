
import { Component } from '@angular/core';
import {
  FormBuilder,
  FormGroup,
  Validators,
  ReactiveFormsModule,
  AbstractControl,
  ValidationErrors
} from '@angular/forms';
import { RouterLink } from '@angular/router';
import { AuthService } from '../../../core/services/auth.service';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './register.html',
  styleUrl: './register.css'
})
export class Register {

  registerForm: FormGroup;

  constructor(private fb: FormBuilder,
    private authservice:AuthService
  ) {

    this.registerForm = this.fb.group({

      fullName: ['', [
        Validators.required,
        Validators.minLength(3)
      ]],

      email: ['', [
        Validators.required,
        Validators.email
      ]],

      password: ['', [
        Validators.required,
        Validators.minLength(6)
      ]],

      confirmPassword: ['', Validators.required]

    }, {
      validators: this.passwordMatchValidator
    });

  }

  // Password matching validation
  passwordMatchValidator(
    control: AbstractControl
  ): ValidationErrors | null {

    const password = control.get('password')?.value;
    const confirmPassword = control.get('confirmPassword')?.value;

    if (!password || !confirmPassword) {
      return null;
    }

    return password === confirmPassword
      ? null
      : { passwordMismatch: true };

  }

  // Register button click
 onSubmit(): void {

   console.log('Form Valid:', this.registerForm.valid);
  console.log('Form Errors:', this.registerForm.errors);
  console.log('Form Values:', this.registerForm.value);

  if (this.registerForm.invalid) {
    this.registerForm.markAllAsTouched();
    return;
  }
  const registerData = {
    fullName: this.registerForm.value.fullName,
    email: this.registerForm.value.email,
    password: this.registerForm.value.password
  };

  this.authservice.register(registerData).subscribe({

    next: (response: any) => {
      console.log('Registration Successful:', response);

      alert('Registration successful!');

      this.registerForm.reset();
    },

    error: (error: any) => {
      console.log('Registration Failed:', error);

      alert(error.error?.message || 'Registration failed!');
    }

  });

}

}
