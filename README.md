# API de Análisis de Sentimiento de Comentarios

Proyecto minimal en C# / ASP.NET Core para recibir comentarios, asignar sentimiento simple y almacenarlos en SQL Server.

Modelo de IA:
- Se añadió un clasificador local usando ML.NET en `SentimentApi.Services.MlSentimentService`.
- Al iniciar, el servicio entrena un modelo pequeño si no existe un `sentiment_model.zip` y lo guarda en la carpeta de la aplicación.
- `POST /api/comments` ahora usa el modelo ML para predecir `sentiment` y cae de vuelta al analizador por reglas si hace falta.

Instrucciones rápidas:
- Clona el repo.
- Copia y ajusta el `ConnectionStrings:DefaultConnection` si no usas Docker.

Usando Docker (recomendado):
```bash
docker-compose up --build
```
La API quedará expuesta en `http://localhost:5000`.

Script de conveniencia:

Se incluye `scripts/run.ps1` para automatizar restaurar, compilar, ejecutar pruebas y levantar Docker.
+
Usarlo desde PowerShell:
+
```powershell
.\scripts\run.ps1
```
+
O para evitar levantar Docker:
+
```powershell
.\scripts\run.ps1 -NoDocker
```

Endpoints:
- `POST /api/comments` - body JSON: `{ "product_id":"PROD001", "user_id":"USER001", "comment_text":"Texto" }`. Devuelve el comentario con `id` y `sentiment`.
- `POST /api/comments` - body JSON: `{ "product_id":"PROD001", "user_id":"USER001", "comment_text":"Texto" }`. Devuelve el comentario con `id` y `sentiment`.
- `GET /api/comments` - opcional `?product_id=PROD001` y/o `?sentiment=positivo`. Ordenado por `created_at` descendente.
- `GET /api/sentiment-summary` - resumen de conteo por sentimiento.

Esquema de BD:
El script para crear la tabla está en `scripts/create_table.sql`.

Decisiones y supuestos:
- La clasificación es basada en palabras clave (case-insensitive).
- Se usa SQL Server en Docker con credenciales de ejemplo `sa/Your_password123`.