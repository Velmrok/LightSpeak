import { Component, computed, effect, inject, input, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { AdminPanelService } from '../../../services/admin-panel.service';
import { TranslocoDirective, TranslocoService } from '@jsverse/transloco';
import { GLOBAL_ROLES, GlobalRole } from '../../../models/user';
import { Router } from '@angular/router';
import { toSignal } from '@angular/core/rxjs-interop';
import { ToastService } from '../../../services/toast.service';
import { map } from 'rxjs';

@Component({
  imports: [TranslocoDirective, ReactiveFormsModule],
  selector: 'app-admin-user-form',
  styleUrl: './admin-user-form.component.scss',
  templateUrl: './admin-user-form.component.html',
})
export class AdminUserFormComponent {
  private fb = inject(FormBuilder);
  private router = inject(Router);
  private adminPanelService = inject(AdminPanelService);
  private toastService = inject(ToastService);
  private transoloco = inject(TranslocoService);
  public userId = input<string>();
  protected isEdit = computed(() => !!this.userId());
  protected form = this.fb.group({
    username: [null as string | null, [Validators.required, Validators.minLength(3)]],
    email: [null as string | null, [Validators.required, Validators.email]],
    password: [null as string | null, this.isEdit() ? [] : [Validators.required]],
    roles: this.fb.control<string[] | null>(null),
  });
  protected initialValue = signal(this.form.getRawValue());
  protected currentValue = toSignal(this.form.valueChanges.pipe(map(()=>this.form.getRawValue())),{initialValue:this.initialValue()})
  protected valueChanged = computed(()=>JSON.stringify(this.currentValue())!==JSON.stringify(this.initialValue()));
  private roles = toSignal(this.form.controls.roles.valueChanges, { initialValue: null });
  protected submitting = signal(false);
  protected readonly globalRoles = GLOBAL_ROLES;

  public constructor() {
    effect(() => {
      this.userId();
      const password = this.form.controls.password;
      password.setValidators(this.isEdit() ? [] : [Validators.required]);
      password.updateValueAndValidity();
      this.resetForm();
    });
  }

  protected hasRole(role: GlobalRole): boolean {
    return this.roles()?.includes(role) ?? false;
  }

  protected toggleRole(role: GlobalRole, checked: boolean): void {
    const control = this.form.controls.roles;
    const current = control.value ?? [];
    control.setValue(checked ? [...current, role] : current.filter((r) => r !== role));
    control.markAsDirty();
  }



  protected submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();

      return;
    }
    this.submitting.set(true);
    if (this.isEdit()) {
      this.adminPanelService.updateUser(this.userId()!, this.form.getRawValue()).subscribe(() => {
        this.submitting.set(false);
        this.router.navigate(['/admin/users', this.userId()]);
        this.toastService.success(this.transoloco.translate("success"))
      });
    } else {
      const { username, email, password, roles } = this.form.getRawValue();
      this.adminPanelService.createUser({ username: username!, email: email!, password: password!, roles }).subscribe((id) => {
        this.submitting.set(false);
        this.router.navigate(['/admin/users', id]);
        this.toastService.success(this.transoloco.translate("success"))
      });
    }
    
    
  }
  private resetForm(): void {
    this.form.markAsPristine();
    if (this.isEdit()) {
      
      this.adminPanelService.getUserDetails(this.userId()!).subscribe((details) => {
        
        this.form.patchValue({
          username: details.username,
          email: details.email,
          roles: details.roles,
          password: null,
        });
        this.initialValue.set(this.form.getRawValue());
      });
    } else {
      this.form.reset();
    }
  }
}
