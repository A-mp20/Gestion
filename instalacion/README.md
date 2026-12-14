# Instalacion y ejecucion

Esta carpeta permite ejecutar ProjectHub con Docker Compose. No es necesario instalar .NET ni Node.js en la computadora.

## Requisitos

- Docker Desktop en Windows/macOS, o Docker Engine con el complemento Docker Compose en Linux.
- Conexion a internet durante la primera ejecucion para descargar las imagenes y dependencias.

## Iniciar

Desde la carpeta raiz del repositorio, ejecutar:

```powershell
docker compose -f instalacion\compose.yaml up --build
```

Cuando termine la compilacion:

- Aplicacion web: http://localhost:8080
- API: http://localhost:5164/api/projects

La primera ejecucion puede tardar varios minutos. Las siguientes reutilizan las imagenes ya compiladas.

## Ejecutar en segundo plano

```powershell
docker compose -f instalacion\compose.yaml up --build -d
```

Ver los registros:

```powershell
docker compose -f instalacion\compose.yaml logs -f
```

Detener y quitar los contenedores:

```powershell
docker compose -f instalacion\compose.yaml down
```

Si los puertos 8080 o 5164 ya estan ocupados, cambia el puerto de la izquierda en `compose.yaml` y actualiza `VITE_API_URL` en la configuracion de compilacion para que apunte al nuevo puerto de la API.

## Nota sobre los datos

Actualmente la API guarda los proyectos en memoria. Los datos se reinician al recrear o detener el contenedor; aun no hay una base de datos configurada para conservarlos.
