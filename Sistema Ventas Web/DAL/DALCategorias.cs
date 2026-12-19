using Sistema_Ventas_Web.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using Dapper;

namespace Sistema_Ventas_Web.DAL
{
    public class DALCategorias
    {
        private readonly string _cadenaConexion = ConfigurationManager.ConnectionStrings["ConexionSQL"].ConnectionString;

        public List<MCategorias> Listar()
        {
            using (IDbConnection con = new SqlConnection(_cadenaConexion))
            {
                return con.Query<MCategorias>(
                    "sp_Categorias_Listar",
                    commandType: CommandType.StoredProcedure
                ).ToList();
            }
        }

        public bool Registrar(MCategorias categoria)
        {
            using (IDbConnection con = new SqlConnection(_cadenaConexion))
            {
                var parametros = new
                {
                    categoria.Nombre
                };

                return con.Execute(
                    "sp_Categorias_Registrar",
                    parametros,
                    commandType: CommandType.StoredProcedure
                ) > 0;
            }
        }

        public bool Editar(MCategorias categoria)
        {
            using (IDbConnection con = new SqlConnection(_cadenaConexion))
            {
                var parametros = new
                {
                    categoria.Id,
                    categoria.Nombre
                };

                return con.Execute(
                    "sp_Categorias_Editar",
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
                    "sp_Categorias_Eliminar",
                    new { Id = id },
                    commandType: CommandType.StoredProcedure
                ) > 0;
            }
        }
    }
}