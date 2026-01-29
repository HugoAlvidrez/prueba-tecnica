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

Preparación antes de subir a GitHub:

- Asegúrate de borrar o no subir credenciales reales. Usa `.env` para variables sensibles y rellena `.env.example`.
- El archivo `docker-compose.yml` usa variables de entorno para la contraseña `SA_PASSWORD`. Copia `.env.example` a `.env` y modifica la contraseña.
- Hay un `LICENSE` (MIT) incluido.
- Se añadió CI GitHub Actions en `.github/workflows/ci.yml` que ejecuta `dotnet build` y `dotnet test`.

Comandos recomendados para commit y push:

```bash
git init
git add .
git commit -m "Initial project with ML sentiment, Docker, tests and CI"
git branch -M main
git remote add origin <your-repo-url>
git push -u origin main
```

Esquema de BD:
El script para crear la tabla está en `scripts/create_table.sql`.

Decisiones y supuestos:
- La clasificación es basada en palabras clave (case-insensitive).
- Se usa SQL Server en Docker con credenciales de ejemplo `sa/Your_password123`.
- Para producción ajustar contraseña y otras configuraciones.
