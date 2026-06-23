# Asia 2026 Travel Hub

Aplicación web móvil en ASP.NET Core 9 que convierte la guía completa del viaje por Vietnam, Taiwan y Tokio en una experiencia rápida, instalable y disponible sin conexión.

## Incluye

- Itinerario completo de 22 días con plan principal, alternativas, comida y logística.
- Vuelos, hoteles, direcciones, reservas y traslados pendientes.
- Presupuesto de 3.000 € y registro rápido de gastos guardado en el dispositivo.
- Buscador global, filtros por país y enlaces directos a mapas.
- PWA instalable con caché para consultar la guía sin conexión.
- Fuente original conservada en `Source/Guia_Viaje_Asia_2026.docx`.

## Ejecutar localmente

```powershell
dotnet run
```

Abre la URL que aparece en la terminal. El endpoint de comprobación está en `/health`.

## Publicar en Render

El proyecto está preparado para desplegarse como Blueprint con Docker y .NET 9. Sigue la guía completa de [`RENDER_BLUEPRINT.md`](RENDER_BLUEPRINT.md).

Los gastos se guardan en `localStorage`, por lo que permanecen únicamente en el navegador donde se añaden. Para usarlos en otro móvil hay que exportarlos o añadir sincronización en una versión posterior.
