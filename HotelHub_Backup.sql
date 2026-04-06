-- SCRIPT DE CREACION Y DATOS INICIALES PARA HOTEL-HUB
-- Este script recrea la estructura necesaria para que el equipo trabaje

-- 1. Crear tabla de Tipos de Habitación
CREATE TABLE IF NOT EXISTS "TipoHabitaciones" (
    "Id" SERIAL PRIMARY KEY,
    "Nombre" VARCHAR(50) NOT NULL,
    "Descripcion" VARCHAR(200),
    "PrecioBase" DECIMAL(18,2) NOT NULL
);

-- 2. Crear tabla de Habitaciones
CREATE TABLE IF NOT EXISTS "Habitaciones" (
    "Id" SERIAL PRIMARY KEY,
    "Numero" VARCHAR(20) NOT NULL,
    "TipoHabitacionId" INTEGER REFERENCES "TipoHabitaciones"("Id"),
    "Estado" VARCHAR(20) DEFAULT 'Disponible'
);

-- 3. Crear tabla de Clientes
CREATE TABLE IF NOT EXISTS "Clientes" (
    "Id" SERIAL PRIMARY KEY,
    "Nombre" VARCHAR(50) NOT NULL,
    "Apellido" VARCHAR(50) NOT NULL,
    "Email" VARCHAR(100) NOT NULL UNIQUE,
    "Telefono" VARCHAR(20),
    "Direccion" VARCHAR(200),
    "FechaRegistro" TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP
);

-- 4. Crear tabla de Reservas
CREATE TABLE IF NOT EXISTS "Reservas" (
    "Id" SERIAL PRIMARY KEY,
    "ClienteId" INTEGER REFERENCES "Clientes"("Id"),
    "HabitacionId" INTEGER REFERENCES "Habitaciones"("Id"),
    "FechaEntrada" TIMESTAMP WITH TIME ZONE NOT NULL,
    "FechaSalida" TIMESTAMP WITH TIME ZONE NOT NULL,
    "Total" DECIMAL(18,2) NOT NULL,
    "Estado" VARCHAR(20) DEFAULT 'Confirmada',
    "FechaCreacion" TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP
);

-- 5. Crear tabla de Usuarios (Sistema)
CREATE TABLE IF NOT EXISTS "Usuarios" (
    "Id" SERIAL PRIMARY KEY,
    "NombreUsuario" VARCHAR(50) NOT NULL UNIQUE,
    "Email" VARCHAR(100) NOT NULL,
    "PasswordHash" TEXT NOT NULL,
    "Rol" VARCHAR(20) NOT NULL
);

-- DATOS SEMILLA (Seed Data)
INSERT INTO "TipoHabitaciones" ("Nombre", "PrecioBase") VALUES ('Simple', 50.00), ('Doble', 85.00), ('Suite', 150.00) ON CONFLICT DO NOTHING;
INSERT INTO "Usuarios" ("NombreUsuario", "Email", "PasswordHash", "Rol") VALUES ('adm', 'adm@hotel.com', '123456', 'Administrador') ON CONFLICT DO NOTHING;
