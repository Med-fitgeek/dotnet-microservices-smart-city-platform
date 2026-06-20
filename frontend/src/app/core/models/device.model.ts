export type DeviceType =
  | 'TemperatureSensor'
  | 'PollutionSensor'
  | 'NoiseSensor'
  | 'Camera'
  | 'SmartLight';

export type DeviceStatus = 'Active' | 'Inactive' | 'Maintenance';

export interface Device {
  id: string;
  name: string;
  type: DeviceType;
  status: DeviceStatus;
  location: string;
  firmwareVersion: string;
  createdAt: string;
}

export interface CreateDeviceRequest {
  name: string;
  type: DeviceType;
  location: string;
  firmwareVersion: string;
}

export const DEVICE_TYPES: DeviceType[] = [
  'TemperatureSensor',
  'PollutionSensor',
  'NoiseSensor',
  'Camera',
  'SmartLight',
];

export const DEVICE_TYPE_LABELS: Record<DeviceType, string> = {
  TemperatureSensor: 'Temperature sensor',
  PollutionSensor: 'Pollution sensor',
  NoiseSensor: 'Noise sensor',
  Camera: 'Camera',
  SmartLight: 'Smart light',
};

export const DEVICE_TYPE_ICONS: Record<DeviceType, string> = {
  TemperatureSensor: 'thermometer',
  PollutionSensor: 'wind',
  NoiseSensor: 'volume-2',
  Camera: 'video',
  SmartLight: 'lightbulb',
};
