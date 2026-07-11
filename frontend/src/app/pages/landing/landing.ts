import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import { IconComponent } from '../../shared/components/icon/icon';
import { PulseGridComponent } from '../../shared/components/pulse-grid/pulse-grid';

interface Feature {
  icon: string;
  title: string;
  description: string;
}

interface Step {
  number: string;
  title: string;
  description: string;
}

@Component({
  selector: 'app-landing',
  standalone: true,
  imports: [RouterLink, IconComponent, PulseGridComponent],
  templateUrl: './landing.html',
  styleUrl: './landing.scss',
})
export class LandingComponent {
  features: Feature[] = [
    {
      icon: 'cpu',
      title: 'Device fleet management',
      description:
        'Register, track and decommission every sensor, camera and smart light across the city from a single registry.',
    },
    {
      icon: 'activity',
      title: 'Live monitoring',
      description:
        'Stream telemetry — temperature, humidity, battery — from every device the moment it reports in, no polling required.',
    },
    {
      icon: 'bell',
      title: 'Threshold-based alerting',
      description:
        'Automatic detection of overheating sensors, low battery devices and offline hardware, with an actionable alert queue.',
    },
    {
      icon: 'shield',
      title: 'Role-based access',
      description:
        'City admins, field technicians, operators and viewers each get exactly the access they need — nothing more.',
    },
  ];

  steps: Step[] = [
    { number: '01', title: 'Register a device', description: 'Add any sensor or camera to the registry in seconds.' },
    { number: '02', title: 'Stream telemetry', description: 'Readings flow in automatically via the event pipeline.' },
    { number: '03', title: 'Act on alerts', description: 'Get notified the moment a threshold is crossed, and resolve it.' },
  ];
}
