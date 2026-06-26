import { Injectable, signal } from '@angular/core';

export type NotificationKind = 'success' | 'error' | 'info';

export interface AppNotification {
  id: number;
  kind: NotificationKind;
  message: string;
}

let nextId = 1;

/**
 * File de notifications "toast" pilotée par signal, consommée par shared/components/toast.
 * Volontairement minimaliste (pas de queue persistée, pas d'action bouton) — suffisant
 * pour les retours d'action du dashboard (succès/échec d'une requête API).
 */
@Injectable({ providedIn: 'root' })
export class NotificationService {
  private readonly notificationsSignal = signal<AppNotification[]>([]);
  readonly notifications = this.notificationsSignal.asReadonly();

  success(message: string): void {
    this.push('success', message);
  }

  error(message: string): void {
    this.push('error', message);
  }

  info(message: string): void {
    this.push('info', message);
  }

  dismiss(id: number): void {
    this.notificationsSignal.update((list) => list.filter((n) => n.id !== id));
  }

  private push(kind: NotificationKind, message: string): void {
    const notification: AppNotification = { id: nextId++, kind, message };
    this.notificationsSignal.update((list) => [...list, notification]);
    setTimeout(() => this.dismiss(notification.id), 5000);
  }
}
