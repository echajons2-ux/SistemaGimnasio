using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entidad;

namespace Datos
{
    public class InscripcionDatos
    {
        Conexion conexionDatos = new Conexion(); // Instanciar

        /* --------------- CONSULTAR --------------- */
        public List<InscripcionEntidad> MtdConsultarInscripciones()
        {
            List<InscripcionEntidad> lista = new List<InscripcionEntidad>();

            try
            {
                using (SqlConnection conn = conexionDatos.MtdConexionDB())
                {
                    conn.Open();

                    string queryListarInscripcion = @"SELECT * FROM Tbl_Inscripcion ORDER BY CodigoInscripcion ASC";

                    using (SqlCommand cmd = new SqlCommand(queryListarInscripcion, conn))
                    {
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                lista.Add(new InscripcionEntidad()
                                {
                                    CodigoInscripcion = Convert.ToInt32(dr["CodigoInscripcion"]),
                                    CodigoCliente = Convert.ToInt32(dr["CodigoCliente"]),
                                    CodigoTipoMembresia = Convert.ToInt32(dr["CodigoTipoMembresia"]),
                                    CodigoEntrenador = Convert.ToInt32(dr["CodigoEntrenador"]),
                                    Meses = Convert.ToInt32(dr["Meses"]),
                                    FechaInicio = Convert.ToDateTime(dr["FechaInicio"]),
                                    CostoMensual = Convert.ToDecimal(dr["CostoMensual"]),
                                    CostoTotal = Convert.ToDecimal(dr["CostoTotal"]),
                                    Descuento = Convert.ToDecimal(dr["Descuento"]),
                                    SubTotal = Convert.ToDecimal(dr["SubTotal"]),
                                    Impuesto = Convert.ToDecimal(dr["Impuesto"]),
                                    TotalPagar = Convert.ToDecimal(dr["TotalPagar"])
                                });
                            }
                        }
                    }
                }

                return lista;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al listar Inscripciones " + ex.Message);
            }
        }

        /* --------------- AGREGAR --------------- */
        public bool MtdAgregarInscripcion(InscripcionEntidad inscripcion)
        {
            try
            {
                using (SqlConnection conn = conexionDatos.MtdConexionDB())
                {
                    conn.Open();

                    string query = @"INSERT INTO Tbl_Inscripcion
	                                (
		                                CodigoCliente,
		                                CodigoTipoMembresia,
		                                CodigoEntrenador,
		                                Meses,
		                                FechaInicio,
		                                CostoMensual,
		                                CostoTotal,
		                                Descuento,
		                                SubTotal,
		                                Impuesto,
		                                TotalPagar
	                                )
	                                VALUES
	                                (
		                                @CodigoCliente,
		                                @CodigoTipoMembresia,
		                                @CodigoEntrenador,
		                                @Meses,
		                                @FechaInicio,
		                                @CostoMensual,
		                                @CostoTotal,
		                                @Descuento,
		                                @SubTotal,
		                                @Impuesto,
		                                @TotalPagar
	                                );";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@CodigoCliente", inscripcion.CodigoCliente);
                        cmd.Parameters.AddWithValue("@CodigoTipoMembresia", inscripcion.CodigoTipoMembresia);
                        cmd.Parameters.AddWithValue("@CodigoEntrenador", inscripcion.CodigoEntrenador);
                        cmd.Parameters.AddWithValue("@Meses", inscripcion.Meses);
                        cmd.Parameters.AddWithValue("@FechaInicio", inscripcion.FechaInicio);
                        cmd.Parameters.AddWithValue("@CostoMensual", inscripcion.CostoMensual);
                        cmd.Parameters.AddWithValue("@CostoTotal", inscripcion.CostoTotal);
                        cmd.Parameters.AddWithValue("@Descuento", inscripcion.Descuento);
                        cmd.Parameters.AddWithValue("@SubTotal", inscripcion.SubTotal);
                        cmd.Parameters.AddWithValue("@Impuesto", inscripcion.Impuesto);
                        cmd.Parameters.AddWithValue("@TotalPagar", inscripcion.TotalPagar);

                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al agregar Inscripción", ex);
            }
        }

        /* --------------- EDITAR --------------- */
        public bool MtdEditarInscripcion(InscripcionEntidad inscripcion)
        {
            try
            {
                using (SqlConnection conn = conexionDatos.MtdConexionDB())
                {
                    conn.Open();

                    string query = @"SET
		                                CodigoCliente = @CodigoCliente,
		                                CodigoTipoMembresia = @CodigoTipoMembresia,
		                                CodigoEntrenador = @CodigoEntrenador,
		                                Meses = @Meses,
		                                FechaInicio = @FechaInicio,
		                                CostoMensual = @CostoMensual,
		                                CostoTotal = @CostoTotal,
		                                Descuento = @Descuento,
		                                SubTotal = @SubTotal,
		                                Impuesto = @Impuesto,
		                                TotalPagar = @TotalPagar
	                                WHERE CodigoInscripcion = @CodigoInscripcion;";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@CodigoInscripcion", inscripcion.CodigoInscripcion);
                        cmd.Parameters.AddWithValue("@CodigoCliente", inscripcion.CodigoCliente);
                        cmd.Parameters.AddWithValue("@CodigoTipoMembresia", inscripcion.CodigoTipoMembresia);
                        cmd.Parameters.AddWithValue("@CodigoEntrenador", inscripcion.CodigoEntrenador);
                        cmd.Parameters.AddWithValue("@Meses", inscripcion.Meses);
                        cmd.Parameters.AddWithValue("@FechaInicio", inscripcion.FechaInicio);
                        cmd.Parameters.AddWithValue("@CostoMensual", inscripcion.CostoMensual);
                        cmd.Parameters.AddWithValue("@CostoTotal", inscripcion.CostoTotal);
                        cmd.Parameters.AddWithValue("@Descuento", inscripcion.Descuento);
                        cmd.Parameters.AddWithValue("@SubTotal", inscripcion.SubTotal);
                        cmd.Parameters.AddWithValue("@Impuesto", inscripcion.Impuesto);
                        cmd.Parameters.AddWithValue("@TotalPagar", inscripcion.TotalPagar);

                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al editar Inscripción", ex);
            }
        }

        /* --------------- ELIMINAR --------------- */
        public bool MtdEliminarInscripcion(int CodigoInscripcion)
        {
            try
            {
                using (SqlConnection conn = conexionDatos.MtdConexionDB())
                {
                    conn.Open();

                    string query = @"DELETE FROM Tbl_Inscripcion
	                                   WHERE CodigoInscripcion = @CodigoInscripcion;";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@CodigoInscripcion", CodigoInscripcion);

                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al eliminar Inscripción", ex);
            }
        }

        /* --------------- BUSCAR --------------- */
        public DataTable MtdBuscarInscripcion(int CodigoInscripcion)
        {
            try
            {
                using (SqlConnection conn = conexionDatos.MtdConexionDB())
                {
                    conn.Open();

                    string query = @"SELECT *
                                     FROM Tbl_Inscripcion
                                     WHERE CodigoInscripcion=@CodigoInscripcion";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@CodigoInscripcion", CodigoInscripcion);

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        return dt;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al buscar Inscripción " + ex.Message);
            }
        }
    }
}
