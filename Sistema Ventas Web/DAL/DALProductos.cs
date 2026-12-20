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
    public class DALProductos
    {
        private readonly string _cadenaConexion = ConfigurationManager.ConnectionStrings["ConexionSQL"].ConnectionString;

        public List<MProductos> Listar()
        {
            using (IDbConnection con = new SqlConnection(_cadenaConexion))
            {
                return con.Query<MProductos>(
                    "sp_Productos_Listar",
                    commandType: CommandType.StoredProcedure
                ).ToList();
            }
        }

        public List<MProductos> BuscarPorNombre(string nombre)
        {
            using (IDbConnection con = new SqlConnection(_cadenaConexion))
            {
                return con.Query<MProductos>(
                    "sp_Productos_BuscarPorNombre",
                    new { Nombre = nombre ?? string.Empty },
                    commandType: CommandType.StoredProcedure
                ).ToList();
            }
        }

        public bool Registrar(MProductos producto)
        {
            using (IDbConnection con = new SqlConnection(_cadenaConexion))
            {
                var parametros = new
                {
                    producto.CategoriaId,
                    producto.Nombre,
                    producto.PrecioCosto,
                    producto.PrecioVenta,
                    producto.Stock
                };

                return con.Execute(
                    "sp_Productos_Registrar",
                    parametros,
                    commandType: CommandType.StoredProcedure
                ) > 0;
            }
        }

        public bool Editar(MProductos producto)
        {
            using (IDbConnection con = new SqlConnection(_cadenaConexion))
            {
                var parametros = new
                {
                    producto.Id,
                    producto.CategoriaId,
                    producto.Nombre,
                    producto.PrecioCosto,
                    producto.PrecioVenta,
                    producto.Stock
                };

                return con.Execute(
                    "sp_Productos_Editar",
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
                    "sp_Productos_Eliminar",
                    new { Id = id },
                    commandType: CommandType.StoredProcedure
                ) > 0;
            }
        }
    }
}