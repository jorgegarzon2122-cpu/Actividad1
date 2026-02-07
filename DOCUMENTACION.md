# Documentación Técnica

## Implementación de la API RESTful
- Proyecto ASP.NET Core Web API.
- Controlador `TareasController` con endpoints para crear, consultar, editar, eliminar y marcar tareas como completadas.
- Modelo `TaskModel` con propiedades: Id, Title, Description, IsCompleted.
- Almacenamiento simulado en memoria usando `List<TaskModel>` estática.

## Ejemplo de Solicitudes y Respuestas (Postman)

### Crear tarea
- **POST** `/api/tareas`
- Body:
```
{
  "title": "Estudiar matemáticas",
  "description": "Repasar álgebra"
}
```
- Respuesta:
```
{
  "id": 1,
  "title": "Estudiar matemáticas",
  "description": "Repasar álgebra",
  "isCompleted": false
}
```

### Obtener tareas
- **GET** `/api/tareas`
- Respuesta:
```
[
  {
    "id": 1,
    "title": "Estudiar matemáticas",
    "description": "Repasar álgebra",
    "isCompleted": false
  }
]
```

### Editar tarea
- **PUT** `/api/tareas/1`
- Body:
```
{
  "title": "Estudiar física",
  "description": "Repasar dinámica"
}
```
- Respuesta: 204 No Content

### Eliminar tarea
- **DELETE** `/api/tareas/1`
- Respuesta: 204 No Content

### Marcar como completada
- **PATCH** `/api/tareas/1/completar`
- Respuesta: 204 No Content

## Notas
- Todos los endpoints pueden ser probados con Postman.
- Adjunta la colección exportada y capturas de pantalla de las pruebas.
