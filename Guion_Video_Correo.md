# Entrega de Prueba Técnica - Upscale / CEPLAN

Este documento contiene un borrador para el correo electrónico y un guion paso a paso para que grabes la demostración de tu pantalla.

---

## 📩 1. Texto corto para responder el correo
*Copia y pega esto en tu respuesta de email. No olvides agregar los enlaces.*

**Asunto:** Entrega Prueba Técnica ASP.NET - [Tu Nombre]

¡Hola equipo de Upscale!

Adjunto mi entrega para la prueba técnica de Gestión de Usuarios.

**¿Qué hice?**
Implementé el flujo completo de autenticación y perfil de usuario basado en el diseño de Figma proporcionado. La aplicación cuenta con una pantalla de bienvenida, un sistema de login seguro y un panel protegido donde se visualiza el perfil del usuario autenticado.

**¿Cómo lo abordé?**
Opté por una arquitectura MVC limpia para separar claramente la lógica de negocio (Controladores), la base de datos (Modelos) y la interfaz (Vistas). Implementé validación de servidor para los intentos fallidos de login (bloqueo por seguridad al tercer intento) y un control de inactividad de sesión de 20 minutos con advertencia previa por JavaScript, tal como solicitaba el diagrama de flujo.

**¿Qué herramientas utilicé?**
- **Framework Backend:** ASP.NET Core 8.0 (MVC)
- **Base de Datos:** SQL Server Express con Entity Framework Core (Code-First para generación de la estructura).
- **Autenticación:** Cookie Authentication nativa de .NET.
- **Frontend:** Bootstrap 5 nativo (sin dependencias extra pesadas), CSS personalizado para igualar la identidad visual de CEPLAN e íconos de Bootstrap.

**Enlace al repositorio GitHub:** [Pega tu link aquí]
**Enlace del video explicativo:** [Pega tu link de Loom/YouTube aquí]

Quedo atento a sus comentarios. ¡Muchas gracias por la oportunidad!

---

## 🎥 2. Guion para tu grabación de pantalla (Paso a Paso)

*Usa este guion como referencia mientras grabas tu pantalla explicando el código (puedes usar Loom, OBS, o Zoom). Asegúrate de tener la app corriendo en el navegador y Visual Studio abierto en segundo plano.*

### Paso 1: Demostración Funcional (Browser)
> *"Hola, a continuación les presento el desarrollo de la prueba técnica. Primero les mostraré cómo funciona la aplicación. Tenemos la pantalla de inicio pública con la marca de CEPLAN. Si damos clic en Iniciar Sesión, entramos al Login."*
> 
> *(Escribe una contraseña incorrecta a propósito 3 veces)*
> 
> *"Como pueden ver, si fallo la contraseña 3 veces, el sistema bloquea inmediatamente la cuenta por seguridad durante 5 minutos, cumpliendo con la regla de negocio del diagrama de flujo."*
> 
> *(Inicia sesión correctamente con el usuario de prueba jmendoza / Admin123)*
> 
> *"Al ingresar correctamente, la sesión se guarda en una cookie encriptada. El sistema nos redirige al Perfil de Usuario, que es una vista protegida. Aquí cargamos dinámicamente desde la base de datos toda la información (Nombres, DNI, Cargo, etc.) usando los Claims de la identidad del usuario y Entity Framework."*

### Paso 2: Explicar el Manejo de Sesión (Inactividad)
> *"Adicionalmente, implementé el requerimiento de expiración de sesión. Tengo un script en JavaScript (`session.js`) que escucha la actividad del usuario (clicks, scroll). Si hay inactividad por 19 minutos, se dispara una alerta indicando que queda 1 minuto, dando la opción de extender la sesión regresando el contador a cero. Al llegar a 20 minutos sin actividad, hace logout automático."*

### Paso 3: Mostrar el Código (En Visual Studio)
> *(Abre Visual Studio y muestra el `AccountController.cs` en el método POST del Login)*
> 
> *"En cuanto al enfoque técnico, opté por el patrón **MVC en ASP.NET Core**. Aquí en el `AccountController`, al hacer Login verifico primero si el usuario existe y si su cuenta no está bloqueada ni inactiva. Llevo la cuenta de los Intentos Fallidos directamente en la base de datos para asegurar el bloqueo temporal real."*

### Paso 4: Base de Datos y Modelos
> *(Abre el archivo `Usuario.cs` y luego el `Program.cs`)*
> 
> *"Para la base de datos utilicé **SQL Server** gestionado a través de **Entity Framework Core**. En lugar de usar Identity clásico, creé una entidad `Usuario` personalizada ya que requeríamos muchos campos específicos (Nacionalidad, Tipo de Documentación, etc.)."*
> 
> *"En el `Program.cs` se puede observar cómo configuré la configuración del DbContext, y las Cookies de autenticación asegurando un `ExpireTimeSpan` de 20 minutos por requerimiento de seguridad."*

### Paso 5: Frontend
> *(Muestra un poco de `site.css` o el `_LayoutApp.cshtml`)*
> 
> *"Finalmente, para el Frontend, implementé un par de Layouts (uno público y uno interno). Utilicé **Bootstrap 5** tal como se requería, pero lo personalicé con CSS puro para replicar fielmente los mockups de Figma, incluyendo los colores institucionales (rojo CEPLAN), las tarjetas elevadas y el diseño responsivo."*
> 
> *"¡Con esto concluyo mi explicación! Muchas gracias por su tiempo."*
