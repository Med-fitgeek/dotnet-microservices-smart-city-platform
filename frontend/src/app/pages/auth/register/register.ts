import { Component, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../../core/services/auth.service';
import { RegisterRequest } from '../../../core/models/auth.model';
import { IconComponent } from '../../../shared/components/icon/icon';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink, IconComponent],
  templateUrl: './register.html',
  styleUrl: '../auth-pages.scss',
})
export class RegisterComponent {
  form: RegisterRequest = {
    firstName: '',
    lastName: '',
    username: '',
    email: '',
    password: '',
  };

  isSubmitting = signal(false);
  errorMessage = signal<string | null>(null);

  constructor(
    private readonly auth: AuthService,
    private readonly router: Router
  ) {}

  submit(): void {
    const { firstName, lastName, username, email, password } = this.form;
    if (!firstName || !lastName || !username || !email || !password) {
      this.errorMessage.set('Please fill in every field.');
      return;
    }

    if (password.length < 8) {
      this.errorMessage.set('Password must be at least 8 characters long.');
      return;
    }

    this.isSubmitting.set(true);
    this.errorMessage.set(null);

    this.auth.register(this.form).subscribe({
      next: () => this.router.navigate(['/app/overview']),
      error: () => {
        this.isSubmitting.set(false);
        this.errorMessage.set('Registration failed — that username may already be taken.');
      },
    });
  }
}
