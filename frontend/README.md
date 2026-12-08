# Frontend de Sikua Rutas

Frontend web con React, TypeScript, Vite, Tailwind CSS y Lucide React. Las pantallas se implementan por incrementos de acuerdo con [`../docs/DESIGN_SPEC.md`](../docs/DESIGN_SPEC.md).

## Requisitos

- Node.js 22.12 o posterior.
- El backend local ejecutándose con el perfil HTTP en `http://localhost:5112` para consumir `/api`.

## Arranque local

En una terminal, iniciar el backend desde `backend/`:

```powershell
dotnet run --project src/SikuaRutas.Api --launch-profile http
```

En otra terminal, desde `frontend/`:

```powershell
npm install
npm run dev
```

Abrir `http://localhost:5173`. Vite reenvía las solicitudes `/api/*` al backend en el puerto 5112. El perfil HTTP local es necesario para este proxy.

## Verificación

```powershell
npm run build
```

Este scaffold compila, pero aún no contiene pantallas funcionales ni consumo de API.
