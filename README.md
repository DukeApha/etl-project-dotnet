🧾 1. Introducción

El presente proyecto tiene como objetivo diseñar e implementar un proceso ETL enfocado en la fase de extracción, utilizando tecnologías modernas como .NET 8 y principios de arquitectura limpia.

🏗️ 2. Arquitectura del sistema

Se implementó una arquitectura basada en Clean Architecture, separando responsabilidades en capas:

Application: Interfaces y lógica de negocio

Infrastructure: Implementación de acceso a datos

Domain: Entidades del sistema

Worker: Ejecución del proceso ETL

🔄 3. Flujo del proceso ETL

(pon el diagrama que hicimos)

Explicación breve:

Se cargan configuraciones

Se ejecuta el Worker

Se procesan múltiples fuentes (CSV, BD, API)

Se validan datos

Se almacenan en staging

⚙️ 4. Tecnologías utilizadas

.NET 8

C#

CsvHelper

SQL Server

HttpClient

ILogger

🧠 5. Justificación de la arquitectura
✔ Rendimiento

Uso de programación asíncrona (async/await) y medición de tiempo con Stopwatch.

✔ Escalabilidad

La implementación de la interfaz IExtractor permite agregar nuevas fuentes sin modificar el sistema.

✔ Seguridad

Las credenciales se gestionan mediante appsettings.json.

✔ Mantenibilidad

Se aplicaron principios SOLID y Clean Architecture.

💾 6. Proceso de Staging

Los datos extraídos se almacenan en archivos JSON mediante un servicio DataLoader, permitiendo desacoplar la extracción del procesamiento posterior.
