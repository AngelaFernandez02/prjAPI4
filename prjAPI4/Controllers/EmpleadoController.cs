using Microsoft.AspNetCore.Mvc;
using prjAPI4.Data;
using prjAPI4.Models.catEmpleados;

namespace prjAPI4.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmpleadoController : ControllerBase
    {
        private readonly clsCatEmpleadosData _empleadoData;

        public EmpleadoController(clsCatEmpleadosData empleadoData)
        {
            _empleadoData = empleadoData;
        }

        // GET: api/Empleado/listar
        [HttpGet("listar")]
        public async Task<IActionResult> Listar()
        {
            var lista = await _empleadoData.ListaEmpleados();
            return Ok(lista); // Status 200 OK
        }

        // GET: api/Empleado/obtener/1
        [HttpGet("obtener/{idEmpleado}")]
        public async Task<IActionResult> Obtener(int idEmpleado)
        {
            var empleado = await _empleadoData.ObtenerEmpleado(idEmpleado);
            if (empleado != null)
                return Ok(empleado); // Status 200 OK
            else
                return NotFound(new { mensaje = "Empleado no encontrado" }); // Status 404
        }

        [HttpPost("crear")]
        public async Task<IActionResult> Crear([FromBody] clsCatEmpleados empleado)
        {
            var exito = await _empleadoData.CrearEmpleado(empleado);

            if (exito)
                return Ok(new { mensaje = "Empleado creado correctamente" });
            else
                return BadRequest(new { mensaje = "No se pudo crear el empleado" });
        }



        // PUT: api/Empleado/editar/1
        [HttpPut("editar/{idEmpleado}")]
        public async Task<IActionResult> Editar(int idEmpleado, [FromBody] clsCatEmpleados empleado)
        {
            if (idEmpleado != empleado.intIdEmpleado)
                return BadRequest(new { mensaje = "El ID del empleado no coincide" });

            var exito = await _empleadoData.EditarEmpleado(empleado);

            if (exito)
                return Ok(new { mensaje = "Empleado EDITADO correctamente" });
            else
                return BadRequest(new { mensaje = "No se pudo EDITAR el empleado" });
        }


        // DELETE: api/Empleado/eliminar/1
        [HttpDelete("eliminar/{idEmpleado}")]
        public async Task<IActionResult> Eliminar(int idEmpleado)
        {
            var exito = await _empleadoData.EliminarEmpleado(idEmpleado);

            if (exito)
                return Ok(new { mensaje = "Empleado eliminado correctamente" });
            else
                return BadRequest(new { mensaje = "No se pudo eliminar el empleado" });
        }
    }
}