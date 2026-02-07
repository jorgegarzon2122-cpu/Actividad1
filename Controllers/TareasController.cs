using Microsoft.AspNetCore.Mvc;
using Actividad1.Models;

namespace Actividad1.Controllers
{
    [ApiController]
    [Route("api/tareas")]
    public class TareasController : ControllerBase
    {
        private static List<TaskModel> tareas = new List<TaskModel>();
        private static int nextId = 1;

        [HttpPost]
        public ActionResult<TaskModel> CrearTarea([FromBody] TaskModel tarea)
        {
            tarea.Id = nextId++;
            tarea.IsCompleted = false;
            tareas.Add(tarea);
            return CreatedAtAction(nameof(ObtenerTareas), new { id = tarea.Id }, tarea);
        }

        [HttpGet]
        public ActionResult<IEnumerable<TaskModel>> ObtenerTareas()
        {
            return Ok(tareas);
        }

        [HttpPut("{id}")]
        public ActionResult EditarTarea(int id, [FromBody] TaskModel tareaEditada)
        {
            var tarea = tareas.FirstOrDefault(t => t.Id == id);
            if (tarea == null) return NotFound();
            tarea.Title = tareaEditada.Title;
            tarea.Description = tareaEditada.Description;
            return NoContent();
        }

        [HttpDelete("{id}")]
        public ActionResult EliminarTarea(int id)
        {
            var tarea = tareas.FirstOrDefault(t => t.Id == id);
            if (tarea == null) return NotFound();
            tareas.Remove(tarea);
            return NoContent();
        }

        [HttpPatch("{id}/completar")]
        public ActionResult MarcarComoCompletada(int id)
        {
            var tarea = tareas.FirstOrDefault(t => t.Id == id);
            if (tarea == null) return NotFound();
            tarea.IsCompleted = true;
            return NoContent();
        }
    }
}