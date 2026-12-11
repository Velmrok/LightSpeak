import { HttpErrorResponse } from '@angular/common/http';
import { Component, computed, inject, input, OnInit, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../services/auth-service';
import { TranslocoModule } from '@jsverse/transloco';

@Component({
  selector: 'app-auth-page',
  imports: [ReactiveFormsModule, RouterLink, TranslocoModule],
  templateUrl: './auth-page.component.html',
  styleUrl: './auth-page.component.scss',
})
export class AuthPageComponent implements OnInit {
  public mode = input<'login' | 'register'>('login');

  private formBuilder = inject(FormBuilder);
  private auth = inject(AuthService);
  private router = inject(Router);

  protected isRegister = computed(() => this.mode() === 'register');
  protected submitting = signal(false);
  protected errorMsg = signal<string | null>(null);

  protected form = this.formBuilder.nonNullable.group({
    username: ['', Validators.required],
    email: ['', [Validators.required, Validators.email]],
    password: ['', Validators.required],
  });

  public ngOnInit(): void {
    if (!this.isRegister()) {
      this.form.controls.email.disable();
    }
  }

  protected submit(): void {
    if (this.form.invalid) return;

    this.submitting.set(true);
    this.errorMsg.set(null);

    const { username, email, password } = this.form.getRawValue();
    const request = this.isRegister()
      ? this.auth.register({ username, email, password })
      : this.auth.login({ username, password });

    request.subscribe({
      next: () => {this.router.navigateByUrl('/home');},
      error: (err: HttpErrorResponse) => {
        this.submitting.set(false);
        this.errorMsg.set(this.messageFor(err));
      },
    });
  }

  private messageFor(err: HttpErrorResponse): string {

    if (err.status === 401) return 'auth.invalidCredentials';

    if (err.status === 409) return 'auth.userAlreadyExists';

    return 'unexpectedError';
  }
}