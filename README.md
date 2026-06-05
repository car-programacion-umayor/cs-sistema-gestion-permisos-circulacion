# Sistema de Gestión de Permisos de Circulación

**Asignatura:** Programación en C# (`cs-`)

---

Aplicación de escritorio desarrollada en C# con Windows Forms para la centralización de datos de contribuyentes y la administración del parque vehicular asociado, integrando persistencia relacional mediante un servidor MySQL para garantizar la consistencia y disponibilidad de la información en entornos locales.

## Credenciales de Acceso

Para ejecutar la aplicación localmente e interactuar con los flujos de autenticación del sistema, utilice los siguientes registros preconfigurados en el ambiente de desarrollo:

* **Usuario:** admin
* **Contraseña:** 1234
  
## Arquitectura del Sistema

El sistema implementa una arquitectura multicapa orientada a objetos que asegura el aislamiento de responsabilidades y la integridad referencial de los datos procesados:

* **Control y Seguridad (Capa de Control):** Centralización de la lógica de autenticación en componentes dedicados. La verificación de acceso se gestiona a través de `Encrypt.cs`, aplicando criptografía con el algoritmo SHA-256 para la validación segura de credenciales contra los registros almacenados.
* **Capa de Datos y Persistencia:** Aislamiento de las sentencias SQL mediante `Conexion.cs`, encargada de gestionar el ciclo de vida de las conexiones hacia el motor relacional MySQL, mitigando la existencia de datos huérfanos y controlando las excepciones de llave foránea.
* **Modelamiento de Entidades (Modelos):** Representación lógica de los datos de negocio a través de clases tipadas (`Contribuyente.cs`, `Vehiculo.cs`, e `InfoDetallada.cs`), permitiendo la colaboración de objetos para estructurar de manera exacta las relaciones uno-a-muchos entre los titulares y sus unidades automotrices.
* **Interfaz de Usuario (Vistas):** Punto de entrada controlado mediante `Program.cs` que despliega el contenedor principal `FrmPrincipal.cs` tras una autenticación exitosa en `FrmLogin.cs`. Los flujos operativos se modularizan en controles de usuario personalizados (`UC_Contribuyentes.cs`, `UC_Vehiculos.cs`, `UC_Consultas.cs` y `UC_ListadoGeneral.cs`) para aislar los procesos de búsqueda, ordenamiento de formatos, alertas de bloqueo y la presentación de los datos en tablas ordenadas.
