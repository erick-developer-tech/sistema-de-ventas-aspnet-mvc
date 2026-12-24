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
    public class DALVentas
    {
        private readonly string _cadenaConexion = ConfigurationManager.ConnectionStrings["ConexionSQL"].ConnectionString;

        public List<MVentas> Listar()
        {
            using (IDbConnection db = new SqlConnection(_cadenaConexion))
            {
                return db.Query<MVentas>(
                    "sp_Ventas_Listar",
                    commandType: CommandType.StoredProcedure
                ).ToList();
            }
        }

        public List<MVentas> BuscarPorFechas(DateTime fechaInicio, DateTime fechaFin)
        {
            using (IDbConnection db = new SqlConnection(_cadenaConexion))
            {
                return db.Query<MVentas>(
                    "sp_Ventas_BuscarPorFechas",
                    new { FechaInicio = fechaInicio.Date, FechaFin = fechaFin.Date },
                    commandType: CommandType.StoredProcedure
                ).ToList();
            }
        }

        public List<MDetalleVentas> ListarDetalles(int ventaId)
        {
            using (IDbConnection db = new SqlConnection(_cadenaConexion))
            {
                return db.Query<MDetalleVentas>(
                    "sp_DetalleVentas_ListarPorVenta",
                    new { VentaId = ventaId },
                    commandType: CommandType.StoredProcedure
                ).ToList();
            }
        }

        public int Registrar(MVentas venta)
        {
            using (IDbConnection db = new SqlConnection(_cadenaConexion))
            {
                db.Open(); // Necesario antes de iniciar la transacción

                using (IDbTransaction transaccion = db.BeginTransaction())
                {
                    try
                    {
                        // Paso A: Insertar la venta y recuperar su Id recién generado
                        var parametrosVenta = new
                        {
                            venta.EmpleadoId,
                            venta.MetodoPagoId,
                            venta.Total
                        };

                        int ventaId = db.QuerySingle<int>(
                            "sp_Ventas_Registrar",
                            parametrosVenta,
                            transaction: transaccion,
                            commandType: CommandType.StoredProcedure
                        );

                        // Paso B: Insertar cada producto y descontar su stock
                        foreach (var detalle in venta.Detalles)
                        {
                            var parametrosDetalle = new
                            {
                                VentaId = ventaId,
                                detalle.ProductoId,
                                detalle.Cantidad,
                                detalle.PrecioVenta,
                                detalle.Subtotal
                            };

                            db.Execute(
                                "sp_DetalleVentas_Registrar",
                                parametrosDetalle,
                                transaction: transaccion,
                                commandType: CommandType.StoredProcedure
                            );
                        }

                        // Paso C: Confirmar todo si no hubo ningún error
                        transaccion.Commit();
                        return ventaId;
                    }
                    catch
                    {
                        // Si algo falla (ej. stock insuficiente), se deshace todo
                        transaccion.Rollback();
                        throw;
                    }
                }
            }
        }

        public bool Eliminar(int id)
        {
            using (IDbConnection db = new SqlConnection(_cadenaConexion))
            {
                return db.Execute(
                    "sp_Ventas_Eliminar",
                    new { Id = id },
                    commandType: CommandType.StoredProcedure
                ) > 0;
            }
        }
    }
}