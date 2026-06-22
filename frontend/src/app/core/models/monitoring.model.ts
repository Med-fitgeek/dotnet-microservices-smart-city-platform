export interface MonitoredDevice {
  id: string;
  deviceId: string;
  status: string;
  lastTemperature: number | null;
  lastHumidity: number | null;
  lastBatteryLevel: number | null;
  createdAt: string;
  lastSeenAt: string;
}

export interface SensorReading {
  id: string;
  deviceId: string;
  temperature: number;
  humidity: number;
  batteryLevel: number;
  occurredAt: string;
}

export interface PagedResult<T> {
  items: T[];
  page: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
}
