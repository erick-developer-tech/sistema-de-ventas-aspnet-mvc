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
    public class DALMetodosPago
    {
        private readonly string _cadenaConexion = ConfigurationManager.ConnectionStrings["ConexionSQL"].ConnectionString;

        public List<MMetodosPago> Listar()
        {
            using (IDbConnection con = new SqlConnection(_cadenaConexion))
            {
                return con.Query<MMetodosPago>(
                    "sp_MetodoPago_Listar",
                    commandType: CommandType.StoredProcedure
                ).ToList();
            }
        }

        public bool Registrar(MMetodosPago metodo)
        {
            using (IDbConnection con = new SqlConnection(_cadenaConexion))
            {
                var parametros = new
                {
                    metodo.Metodo
                };

                return con.Execute(
                    "sp_MetodoPago_Registrar",
                    parametros,
                    commandType: CommandType.StoredProcedure
                ) > 0;
            }
        }

        public bool Editar(MMetodosPago metodo)
        {
            using (IDbConnection con = new SqlConnection(_cadenaConexion))
            {
                var parametros = new
                {
                    metodo.Id,
                    metodo.Metodo
                };

                return con.Execute(
                    "sp_MetodoPago_Editar",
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
                    "sp_MetodoPago_Eliminar",
                    new { Id = id },
                    commandType: CommandType.StoredProcedure
                ) > 0;
            }
        }
    }
}