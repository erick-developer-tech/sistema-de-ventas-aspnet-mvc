using Dapper;
using Sistema_Ventas_Web.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace Sistema_Ventas_Web.DAL
{
    public class DALProveedores
    {
        private readonly string _cadenaConexion = ConfigurationManager.ConnectionStrings["ConexionSQL"].ConnectionString;

        public List<MProveedores> Listar()
        {
            using (IDbConnection con = new SqlConnection(_cadenaConexion))
            {
                return con.Query<MProveedores>(
                    "sp_Proveedores_Listar",
                    commandType: CommandType.StoredProcedure
                ).ToList();
            }
        }

        public bool Registrar(MProveedores proveedor)
        {
            using (IDbConnection con = new SqlConnection(_cadenaConexion))
            {
                // Solo enviamos los 5 parámetros que espera sp_Proveedores_Registrar
                var parametros = new
                {
                    proveedor.RazonSocial,
                    proveedor.Nombre,
                    proveedor.Apellidos,
                    proveedor.Telefono,
                    proveedor.Correo
                };

                return con.Execute(
                    "sp_Proveedores_Registrar",
                    parametros,
                    commandType: CommandType.StoredProcedure
                ) > 0;
            }
        }

        public bool Editar(MProveedores proveedor)
        {
            using (IDbConnection con = new SqlConnection(_cadenaConexion))
            {
                var parametros = new
                {
                    proveedor.Id,
                    proveedor.RazonSocial,
                    proveedor.Nombre,
                    proveedor.Apellidos,
                    proveedor.Telefono,
                    proveedor.Correo
                };

                return con.Execute(
                    "sp_Proveedores_Editar",
                    parametros,
                    commandType: CommandType.StoredProcedure
                ) > 0;
            }
        }

        public bool Eliminar(int id)
        {
            using (IDbConnection con = new SqlConnection(_cadenaConexion))
            {
                return con.Execute(
                    "sp_Proveedores_Eliminar",
                    new { Id = id },
                    commandType: CommandType.StoredProcedure
                ) > 0;
            }
        }
    }
}