# Guía de Explicación - Prueba Técnica Upscale / CEPLAN

## Diseño de la Arquitectura
* **Patrón:** MVC (Model-View-Controller) en ASP.NET Core 8.0/9.0.
* **Manejo de Estado:** Autenticación basada en Cookies nativa de .NET.
* **Datos:** Entity Framework Core conectado a SQL Server.

## Puntos Clave para Explicar en tu Video:

### 1. Seguridad en el Login (`AccountController.cs`)
* Se controla rigurosamente el límite de intentos.
* Por cada fallo de contraseña, se incrementa el campo `IntentosLogin` en la DB.
* Al llegar a 3 (según el diagrama de flujo), se establece una fecha en el campo `BloqueadoHasta`, impidiendo el login por 5 minutos aunque pongan la clave correcta.

### 2. Autenticación y Perfil (`PerfilController.cs`)
* Al loguearse exitosamente, toda la información necesaria (Nombre corto, Cargo, Dependencia) se guarda en los **Claims** de la identidad.
* Esto permite pintar el Header rojo superior *sin tener que consultar a la base de datos* en cada recarga de página, optimizando el rendimiento.
* La vista completa del perfil (Vista protegida con etiqueta `[Authorize]`) sí extrae el registro entero del usuario usando su ID.

### 3. Expiración de Sesión (`session.js`)
* Hay un doble control temporal: uno en el **Backend** (`Program.cs` -> Cookie ExpireTimeSpan = 20 min) que rechaza peticiones antiguas, y otro en el **Frontend**.
* En el frontend (`wwwroot/js/session.js`), un timer reiniciable escucha eventos como el movimiento del ratón o el scroll.
* Si el usuario deja de moverse por 19 minutos, salta el modal Bootstrap. Si el usuario hace clic en "Extender Sesión", se hace una petición invisible (`fetch`) al servidor para renovar la Cookie.

### 4. Estructura de Interfaz (Layouts)
* Se separó la UI en dos layouts maestros:
   * `_LayoutPublic.cshtml`: Limpio, sin menús, con el fondo tipo "montaña" para Login.
   * `_LayoutApp.cshtml`: Contiene el Header rojo de CEPLAN, la barra lateral estática y el pie de página institucional. Esto permite mantener DRY (Don't Repeat Yourself) el código HTML.
