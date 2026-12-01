# CryptoFlux

Trabajo Final - Programacion III

Sistema de gestion de cartera de criptomonedas.

## Tecnologias

- Frontend: Vue.js 3 + Vite + Axios
- Backend: ASP.NET Core 8 (C#)
- Base de datos: SQL Server
- ORM: Entity Framework Core
- API externa: CriptoYa (cotizaciones en tiempo real)

## Como correr el proyecto

### Backend

1. Abrir la solucion `backend/CryptoFlux.sln` en Visual Studio 2022
2. En `backend/CryptoFlux.API/appsettings.json`, cambiar `Server=LUQUE\\SQLEXPRESS` por el nombre del servidor SQL Server de tu PC
3. Crear la base de datos desde la Consola del Administrador de Paquetes:

```
Update-Database
```

4. Ejecutar el proyecto con F5
5. Swagger disponible en: `https://localhost:7212/swagger`

### Frontend

1. Abrir la carpeta `frontend` en VS Code
2. Ejecutar en la terminal:

```bash
npm install
npm run dev
```

3. La app estara disponible en: `http://localhost:5173`

## Funcionalidades

- Alta de clientes (nombre y email)
- Registrar compras de criptomonedas para un cliente (cotizacion automatica via CriptoYa)
- Registrar ventas de criptomonedas para un cliente (cotizacion automatica + validacion de saldo del cliente)
- Historial de movimientos por cliente
- Ver, editar y eliminar transacciones
- Analisis de la cartera de cada cliente con precios actuales
- Base de datos persistente (SQL Server)

## Autor

Lucas Luque - Legajo 17997
