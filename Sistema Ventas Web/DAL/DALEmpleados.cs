using Dapper;
using Sistema_Ventas_Web.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Security.Cryptography;

namespace Sistema_Ventas_Web.DAL
{
    public class DALEmpleados
    {
        private readonly string _cadenaConexion = System.Configuration.ConfigurationManager.ConnectionStrings["ConexionSQL"].ConnectionString;

        public List<MEmpleados> Listar()
        {
            using (IDbConnection db = new SqlConnection(_cadenaConexion))
            {
                return db.Query<MEmpleados>(
                    "sp_Empleados_Listar",
                    commandType: CommandType.StoredProcedure
                    ).ToList();
            }
        }

        public List<MEmpleados> BuscarPorNombre(string nombre)
        {
            using (IDbConnection db = new SqlConnection(_cadenaConexion))
            {
                return db.Query<MEmpleados>(
                    "sp_Empleados_BuscarPorNombre",
                    new { Nombre = nombre ?? string.Empty },
                    commandType: CommandType.StoredProcedure
                    ).ToList();
            }
        }

        public bool Registrar(MEmpleados empleados) 
        {
            empleados.Contrasenia = generarHash(empleados.contraseniaTexto);
            using (IDbConnection db = new SqlConnection(_cadenaConexion)) 
            {
                var parametros = new
                {
                    empleados.Nombre,
                    empleados.Apellidos,
                    empleados.Sexo,
                    empleados.Direccion,
                    empleados.Telefono,
                    empleados.Correo,
                    empleados.Usuario,
                    empleados.Contrasenia,
                    empleados.Rol
                };

                return db.Execute(
                    "sp_Empleados_Registrar",
                    parametros,
                    commandType: CommandType.StoredProcedure
                    ) > 0;
            }
        }

        public bool Actualizar(MEmpleados empleados)
        {
            using (IDbConnection db = new SqlConnection(_cadenaConexion))
            {
                var parametros = new
                {
                    empleados.Id,
                    empleados.Nombre,
                    empleados.Apellidos,
                    empleados.Sexo,
                    empleados.Direccion,
                    empleados.Telefono,
                    empleados.Correo,
                    empleados.Rol
                };

                return db.Execute(
                    "sp_Empleados_Editar",
                    parametros,
                    commandType: CommandType.StoredProcedure
                    ) > 0;
            }
        }

        public bool Eliminar(int id)
        {
            using (IDbConnection db = new SqlConnection(_cadenaConexion))
            {
                return db.Execute(
                    "sp_Empleados_Eliminar",
                    new { Id = id},
                    commandType: CommandType.StoredProcedure
                    ) > 0;
            }
        }

        public bool ActualizarCredenciales(MEmpleados empleados) 
        {
            empleados.Contrasenia = generarHash(empleados.contraseniaTexto);
            using (IDbConnection db = new SqlConnection(_cadenaConexion))
            {
                var parametros = new
                {
                    empleados.Id,
                    empleados.Usuario,
                    empleados.Contrasenia
                };
                return db.Execute(
                    "sp_Empleados_ActualizarCredenciales",
                    parametros,
                    commandType: CommandType.StoredProcedure
                    ) > 0;
            }
        }

        // Método que genera el hash de entrada para registrar o validar
        private byte[] generarHash(string texto)
        {
            using (SHA256 sHA256 = SHA256.Create())
            {
                byte[] bytes = System.Text.Encoding.UTF8.GetBytes(texto);
                return sHA256.ComputeHash(bytes);
            }
        }

        // Método para comparar la contraseña ingresada contra el hash obtenido de la base de datos
        private bool compararHash(string contrasenia, byte[] contraseniaObtenida)
        {
            if (string.IsNullOrEmpty(contrasenia) || contraseniaObtenida == null)
            {
                return false;
            }

            byte[] hashIngresado = generarHash(contrasenia);
            return hashIngresado.SequenceEqual(contraseniaObtenida);
        }
    }
}