export type AlertType = 'HighTemperature' | 'LowBattery' | 'DeviceOffline';

export type AlertSeverity = 'Low' | 'Medium' | 'High' | 'Critical';

export interface Alert {
  id: string;
  deviceId: string;
  type: AlertType;
  severity: AlertSeverity;
  message: string;
  createdAt: string;
  acknowledged: boolean;
}

export const ALERT_TYPE_LABELS: Record<AlertType, string> = {
  HighTemperature: 'High temperature',
  LowBattery: 'Low battery',
  DeviceOffline: 'Device offline',
};
