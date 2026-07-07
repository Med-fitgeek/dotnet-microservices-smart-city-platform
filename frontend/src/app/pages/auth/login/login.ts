import { Component, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../../core/services/auth.service';
import { IconComponent } from '../../../shared/components/icon/icon';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink, IconComponent],
  templateUrl: './login.html',
  styleUrl: '../auth-pages.scss',
})
export class LoginComponent {
  username = '';
  password = '';
  isSubmitting = signal(false);
  errorMessage = signal<string | null>(null);

  constructor(
    private readonly auth: AuthService,
    private readonly router: Router
  ) {}

  submit(): void {
    if (!this.username || !this.password) {
      this.errorMessage.set('Please fill in both fields.');
      return;
    }

    this.isSubmitting.set(true);
    this.errorMessage.set(null);

    this.auth.login({ username: this.username, password: this.password }).subscribe({
      next: () => this.router.navigate(['/app/overview']),
      error: () => {
        this.isSubmitting.set(false);
        this.errorMessage.set('Incorrect username or password.');
      },
    });
  }
}
