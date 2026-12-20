
export type ToastType = 'error' | 'success'

export interface Toast{
    id : number;
    type : ToastType;
    message: string;

}
export const MAX_TOASTS = 3;
export const ERROR_TOAST_TIME = 6000;
export const SUCCESS_TOAST_TIME = 3000;
export const  RESUME_TOAST_TIME = 1500;
