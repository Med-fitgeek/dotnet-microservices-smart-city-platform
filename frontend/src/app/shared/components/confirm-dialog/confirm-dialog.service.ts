import { Injectable, signal } from '@angular/core';
import { Observable, Subject } from 'rxjs';

export interface ConfirmOptions {
  title: string;
  message: string;
  confirmLabel?: string;
  cancelLabel?: string;
  tone?: 'default' | 'danger';
}

interface ConfirmState extends ConfirmOptions {
  open: boolean;
}

/**
 * Dialogue de confirmation global piloté par signal, monté une seule fois dans
 * AppShell/PublicShell. Évite de dupliquer un <dialog> par page pour chaque
 * action destructive (désactivation d'un device, etc.).
 */
@Injectable({ providedIn: 'root' })
export class ConfirmDialogService {
  private readonly stateSignal = signal<ConfirmState>({
    open: false,
    title: '',
    message: '',
  });
  private resultSubject?: Subject<boolean>;

  readonly state = this.stateSignal.asReadonly();

  confirm(options: ConfirmOptions): Observable<boolean> {
    this.resultSubject = new Subject<boolean>();
    this.stateSignal.set({ ...options, open: true });
    return this.resultSubject.asObservable();
  }

  resolve(result: boolean): void {
    this.stateSignal.update((s) => ({ ...s, open: false }));
    this.resultSubject?.next(result);
    this.resultSubject?.complete();
  }
}
