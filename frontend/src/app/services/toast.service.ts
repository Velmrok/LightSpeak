import { computed, Service, signal } from '@angular/core';

import {  inject } from '@angular/core';
import { ERROR_TOAST_TIME, MAX_TOASTS, RESUME_TOAST_TIME, SUCCESS_TOAST_TIME, Toast, ToastType } from '../models/toast';


@Service()
export class ToastService {
  private toasts = signal<Toast[]>([]);
  private nextId = 0;
  private timers = new Map<number, ReturnType<typeof setTimeout>>();
  public allToasts = this.toasts.asReadonly();

  public error(message: string): void {
    this.addToast(message,'error')
  }
  public success(message: string): void {
    this.addToast(message,'success')
  }
  private remove(id: number): void {
    this.toasts.update((list)=>list.filter((toast) => toast.id !== id))
  }
  public pause(id: number) {
    this.clearTimer(id);
  }
  public resume(id: number) {
    this.startTimer(id, RESUME_TOAST_TIME);
  }
  private addToast(message:string,type:ToastType){
    const newToast: Toast = {
      id: this.nextId++,
      message,
      type: type
    };
    this.toasts.update(list => [newToast, ...list].slice(0, MAX_TOASTS));
    const duration = type == 'error' ?  ERROR_TOAST_TIME : SUCCESS_TOAST_TIME;
    this.startTimer(newToast.id,duration);
  }
  private startTimer(id: number, duration: number) {
    this.clearTimer(id);
    this.timers.set(id, setTimeout(() => this.dismiss(id), duration));
  }

  private clearTimer(id: number) {
    const handle = this.timers.get(id);
    if (handle !== undefined) {
      clearTimeout(handle);
      this.timers.delete(id);
    }
  }
  public dismiss(id: number) {
    this.clearTimer(id);
    this.remove(id);
  }
}