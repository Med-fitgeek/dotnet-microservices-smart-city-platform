import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';

/**
 * Grille décorative de points pulsants, façon "carte de capteurs urbains vue du dessus".
 * Purement visuel — utilisée sur la landing page pour illustrer le concept sans écran
 * réel ni fausses données chiffrées. Chaque point a un délai d'animation pseudo-aléatoire
 * dérivé de son index, pour un effet organique et reproductible (pas de Math.random()
 * qui casserait l'hydratation / les tests).
 */
@Component({
  selector: 'sc-pulse-grid',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="pulse-grid">
      @for (dot of dots; track $index) {
        <span
          class="pulse-dot"
          [class.active]="dot.active"
          [style.animation-delay.ms]="dot.delay"
        ></span>
      }
    </div>
  `,
  styleUrl: './pulse-grid.scss',
})
export class PulseGridComponent {
  @Input() columns = 14;
  @Input() rows = 8;

  get dots(): { active: boolean; delay: number }[] {
    const total = this.columns * this.rows;
    return Array.from({ length: total }, (_, i) => ({
      active: (i * 7 + 3) % 5 === 0,
      delay: (i * 137) % 3000,
    }));
  }
}
