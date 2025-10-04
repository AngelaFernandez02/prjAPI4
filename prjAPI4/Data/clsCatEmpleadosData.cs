using prjAPI4.Models.catEmpleados;
using System.Data;
using System.Data.SqlClient;

namespace prjAPI4.Data
{
    public class clsCatEmpleadosData
    {
        private readonly string _conexion;

        public clsCatEmpleadosData(IConfiguration configuration)
        {
            _conexion = configuration.GetConnectionString("CadenaSQL");
        }

        // LISTAR EMPLEADOS
        public async Task<List<clsCatEmpleados>> ListaEmpleados()
        {
            var lista = new List<clsCatEmpleados>();
            using var con = new SqlConnection(_conexion);
            await con.OpenAsync();

            using var cmd = new SqlCommand("sp_listaEmpleado", con)
            {
                CommandType = CommandType.StoredProcedure
            };

            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                lista.Add(new clsCatEmpleados
                {
                    intIdEmpleado = Convert.ToInt32(reader["IdEmpleado"]),
                    strNombreCompleto = reader["NombreCompleto"].ToString(),
                    strCorreo = reader["Correo"].ToString(),
                    dbSueldo = Convert.ToDecimal(reader["Sueldo"]),
                    strFechaContratacion = reader["FechaContrato"].ToString(),
                    strEstatus = reader["Estatus"].ToString()
                });
            }

            return lista;
        }

        // OBTENER EMPLEADO POR ID
        public async Task<clsCatEmpleados?> ObtenerEmpleado(int idEmpleado)
        {
            clsCatEmpleados? empleado = null;
            using var con = new SqlConnection(_conexion);
            await con.OpenAsync();

            using var cmd = new SqlCommand("sp_obtenerEmpleado", con)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@IdEmpleado", idEmpleado);

            using var reader = await cmd.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                empleado = new clsCatEmpleados
                {
                    intIdEmpleado = Convert.ToInt32(reader["IdEmpleado"]),
                    strNombreCompleto = reader["NombreCompleto"].ToString(),
                    strCorreo = reader["Correo"].ToString(),
                    dbSueldo = Convert.ToDecimal(reader["Sueldo"]),
                    strFechaContratacion = reader["FechaContrato"].ToString(),
                    strEstatus = reader["Estatus"].ToString()
                };
            }

            return empleado;
        }

        // CREAR EMPLEADO
        public async Task<bool> CrearEmpleado(clsCatEmpleados empleado)
        {
            try
            {
                using var con = new SqlConnection(_conexion);
                using var cmd = new SqlCommand("sp_crearEmpleado", con)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.AddWithValue("@NombreCompleto", (object?)empleado.strNombreCompleto ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Correo", (object?)empleado.strCorreo ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Sueldo", empleado.dbSueldo);
                cmd.Parameters.AddWithValue("@FechaContrato", (object?)empleado.strFechaContratacion ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Estatus", (object?)empleado.strEstatus ?? DBNull.Value);

                await con.OpenAsync();
                var filas = await cmd.ExecuteNonQueryAsync();
                return filas > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al crear empleado: {ex.Message}");
                return false;
            }
        }

        // EDITAR EMPLEADO (igual que crear)
        public async Task<bool> EditarEmpleado(clsCatEmpleados empleado)
        {
            try
            {
                using var con = new SqlConnection(_conexion);
                using var cmd = new SqlCommand("sp_editarEmpleado", con)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.AddWithValue("@IdEmpleado", empleado.intIdEmpleado);
                cmd.Parameters.AddWithValue("@NombreCompleto", empleado.strNombreCompleto);
                cmd.Parameters.AddWithValue("@Correo", empleado.strCorreo);
                cmd.Parameters.AddWithValue("@Sueldo", empleado.dbSueldo);
                cmd.Parameters.AddWithValue("@FechaContrato", empleado.strFechaContratacion);
                cmd.Parameters.AddWithValue("@Estatus", empleado.strEstatus);

                await con.OpenAsync();
                await cmd.ExecuteNonQueryAsync(); // ya no dependemos de filas afectadas
                return true; // si no hay excepción, consideramos éxito
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al editar empleado: {ex.Message}");
                return false;
            }
        }

        // ELIMINAR EMPLEADO (igual que crear)
        public async Task<bool> EliminarEmpleado(int idEmpleado)
        {
            try
            {
                using var con = new SqlConnection(_conexion);
                using var cmd = new SqlCommand("sp_eliminarEmpleado", con)
                {
                    CommandType = CommandType.StoredProcedure
                };
                cmd.Parameters.AddWithValue("@IdEmpleado", idEmpleado);

                await con.OpenAsync();
                await cmd.ExecuteNonQueryAsync(); // no dependemos de filas afectadas
                return true; // si no hay excepción, consideramos éxito
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al eliminar empleado: {ex.Message}");
                return false;
            }
        }

    }
}