# Publicar Asia 2026 en Render mediante Blueprint

El proyecto ya está preparado. Render construirá automáticamente el `Dockerfile` con .NET 9 usando el archivo `render.yaml` de la raíz.

## Importante antes de empezar

La carpeta `Asia2026TravelHub` debe ser la raíz del repositorio. Al abrir el repositorio en GitHub debes ver directamente:

- `render.yaml`
- `Dockerfile`
- `Asia2026TravelHub.csproj`
- `Program.cs`
- las carpetas `Pages`, `Services`, `Data` y `wwwroot`

No subas una carpeta exterior que contenga `Asia2026TravelHub` como subcarpeta, porque Render no encontraría el Blueprint en la raíz.

## 1. Crear el repositorio en GitHub

1. Entra en <https://github.com/new>.
2. Escribe un nombre, por ejemplo `asia-2026-travel-hub`.
3. Selecciona repositorio privado si la guía y las referencias de reservas no deben ser públicas.
4. No marques README, `.gitignore` ni licencia, porque el proyecto ya contiene sus archivos.
5. Pulsa **Create repository**.

## 2. Subir esta carpeta con Git

Abre PowerShell dentro de la carpeta `Asia2026TravelHub` y ejecuta:

```powershell
git init
git add .
git commit -m "Publicar Asia 2026 Travel Hub"
git branch -M main
git remote add origin https://github.com/TU_USUARIO/asia-2026-travel-hub.git
git push -u origin main
```

Sustituye `TU_USUARIO` y el nombre del repositorio si utilizaste otro.

## 3. Crear el Blueprint en Render

1. Entra en <https://dashboard.render.com/>.
2. Pulsa **New** y después **Blueprint**.
3. Conecta GitHub si Render todavía no tiene acceso.
4. Selecciona el repositorio `asia-2026-travel-hub`.
5. Render detectará automáticamente `render.yaml`.
6. Comprueba que aparece un servicio web llamado `asia-2026-travel-hub`, con runtime **Docker** y plan **Free**.
7. Pulsa **Apply** o **Deploy Blueprint**.

También puedes abrir directamente esta dirección después de subir el repositorio:

```text
https://dashboard.render.com/blueprint/new?repo=https://github.com/TU_USUARIO/asia-2026-travel-hub
```

## 4. Comprobar el despliegue

Render construirá dos etapas Docker:

1. Compilación con `mcr.microsoft.com/dotnet/sdk:9.0-alpine`.
2. Ejecución con `mcr.microsoft.com/dotnet/aspnet:9.0-alpine`.

El primer despliegue puede tardar varios minutos. Cuando indique **Live**:

1. Abre la URL terminada en `.onrender.com`.
2. Comprueba `https://TU-SERVICIO.onrender.com/health`; debe responder como servicio saludable.
3. Instala la web en el móvil desde **Añadir a pantalla de inicio**.

## Actualizaciones posteriores

Cada vez que hagas cambios:

```powershell
git add .
git commit -m "Actualizar guía de viaje"
git push
```

`autoDeployTrigger: commit` hará que Render publique automáticamente la nueva versión.

## Datos y privacidad

La aplicación no necesita base de datos ni secretos. Los gastos se guardan en el `localStorage` del navegador utilizado, no en Render. Las referencias de vuelos incluidas en la guía quedarán accesibles para cualquiera que conozca la URL de la web, aunque el repositorio sea privado.
