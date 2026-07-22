CREATE TABLE IF NOT EXISTS monitored_devices
(
    id UUID PRIMARY KEY,
    device_id UUID NOT NULL UNIQUE,
    status VARCHAR(50) NOT NULL,
    last_temperature DOUBLE PRECISION,
    last_humidity DOUBLE PRECISION,
    last_battery_level DOUBLE PRECISION,
    created_at TIMESTAMPTZ NOT NULL,
    last_seen_at TIMESTAMPTZ NOT NULL
);

CREATE TABLE IF NOT EXISTS sensor_readings
(
    id UUID PRIMARY KEY,
    device_id UUID NOT NULL,
    temperature DOUBLE PRECISION,
    humidity DOUBLE PRECISION,
    battery_level DOUBLE PRECISION,
    occurred_at TIMESTAMPTZ NOT NULL DEFAULT now()
);

CREATE INDEX IF NOT EXISTS idx_sensor_device ON sensor_readings(device_id);
