# API de Gestión de Tareas (ASP.NET Core)

## Descripción
API RESTful para la gestión de tareas, implementada en ASP.NET Core. Permite crear, consultar, editar, eliminar y marcar tareas como completadas. El almacenamiento es en memoria (no persistente).

## Endpoints

- **POST /api/tareas**: Crear una nueva tarea
  - Body: `{ "title": "string", "description": "string" }`
- **GET /api/tareas**: Obtener todas las tareas
- **PUT /api/tareas/{id}**: Editar título y descripción de una tarea
  - Body: `{ "title": "string", "description": "string" }`
- **DELETE /api/tareas/{id}**: Eliminar una tarea
- **PATCH /api/tareas/{id}/completar**: Marcar tarea como completada

## Ejemplo de Solicitudes (Postman)

### Crear tarea
POST http://localhost:5000/api/tareas
Body (JSON):
```
{
  "title": "Comprar pan",
  "description": "Ir a la panadería"
}
```

### Obtener tareas
GET http://localhost:5000/api/tareas

### Editar tarea
PUT http://localhost:5000/api/tareas/1
Body (JSON):
```
{
  "title": "Comprar leche",
  "description": "Ir al supermercado"
}
```

### Eliminar tarea
DELETE http://localhost:5000/api/tareas/1

### Marcar como completada
PATCH http://localhost:5000/api/tareas/1/completar

## Pruebas con Postman
1. Importa los endpoints en Postman.
2. Realiza pruebas de creación, consulta, edición, eliminación y completado de tareas.
3. Puedes exportar la colección de Postman y adjuntar capturas de pantalla de las pruebas.

## Simulación de almacenamiento
Las tareas se almacenan en una lista en memoria (`List<TaskModel>`). Al reiniciar la aplicación, los datos se pierden.

## Ejemplo de respuesta
```
[
  {
    "id": 1,
    "title": "Comprar pan",
    "description": "Ir a la panadería",
    "isCompleted": false
  }
]
```

## Ejecución
1. Ejecuta el proyecto:
   ```
   dotnet run
   ```
2. La API estará disponible en `http://localhost:5000` o el puerto indicado en la consola.

---

**Autor:** Jorge Luis Garzon Parada
