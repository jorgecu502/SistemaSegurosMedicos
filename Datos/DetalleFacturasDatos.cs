using Entidad;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datos
{
    public class DetalleFacturasDatos
    {
        Conexion conexionDatos = new Conexion();

        /*----- Consultar -----*/
        public List<DetalleFacturasEntidad> MtdConsultar()
        {
            List<DetalleFacturasEntidad> ListarDatos = new List<DetalleFacturasEntidad>();

            try
            {
                using (SqlConnection conn = conexionDatos.MtdConexionDB())
                {
                    conn.Open();
                    string QuerySelect = @"SELECT * 
                                          FROM Tbl_DetalleFacturas 
                                          ORDER BY CodigoDetalle ASC;";

                    using (SqlCommand cmd = new SqlCommand(QuerySelect, conn))
                    {
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                ListarDatos.Add(new DetalleFacturasEntidad()
                                {
                                    CodigoDetalle = Convert.ToInt32(dr["CodigoDetalle"]),
                                    CodigoFactura = Convert.ToInt32(dr["CodigoFactura"]),
                                    TipoConcepto = dr["TipoConcepto"].ToString(),
                                    CodigoReferencia = Convert.ToInt32(dr["CodigoReferencia"]),
                                    Cantidad = Convert.ToInt32(dr["Cantidad"]),
                                    PrecioUnitario = Convert.ToDecimal(dr["PrecioUnitario"]),
                                    SubTotal = Convert.ToDecimal(dr["SubTotal"]),
                                    Impuesto = Convert.ToDecimal(dr["Impuesto"]),
                                    TotalDetalle = Convert.ToDecimal(dr["TotalDetalle"]),
                                    Estado = Convert.ToBoolean(dr["Estado"]),
                                    UsuarioSistema = dr["UsuarioSistema"].ToString(),
                                    FechaSistema = Convert.ToDateTime(dr["FechaSistema"]),
                                    HoraSistema = TimeSpan.Parse(dr["HoraSistema"].ToString())
                                });
                            }
                        }
                    }
                }
                return ListarDatos;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al mostrar los datos: " + ex.Message);
            }
        }

        /*----- Agregar -----*/
        public bool MtdAgregarDetalleFactura(DetalleFacturasEntidad detalle)
        {
            try
            {
                using (SqlConnection conn = conexionDatos.MtdConexionDB())
                {
                    conn.Open();
                    string QueryAgregar = @"
                        INSERT INTO Tbl_DetalleFacturas
                        (
                            CodigoFactura,
                            TipoConcepto,
                            CodigoReferencia,
                            Cantidad,
                            PrecioUnitario,
                            SubTotal,
                            Impuesto,
                            TotalDetalle,
                            Estado,
                            UsuarioSistema,
                            FechaSistema,
                            HoraSistema
                        )
                        VALUES
                        (
                            @CodigoFactura,
                            @TipoConcepto,
                            @CodigoReferencia,
                            @Cantidad,
                            @PrecioUnitario,
                            @SubTotal,
                            @Impuesto,
                            @TotalDetalle,
                            @Estado,
                            @UsuarioSistema,
                            @FechaSistema,
                            @HoraSistema
                        );";

                    using (SqlCommand cmd = new SqlCommand(QueryAgregar, conn))
                    {
                        cmd.Parameters.AddWithValue("@CodigoFactura", detalle.CodigoFactura);
                        cmd.Parameters.AddWithValue("@TipoConcepto", detalle.TipoConcepto);
                        cmd.Parameters.AddWithValue("@CodigoReferencia", detalle.CodigoReferencia);
                        cmd.Parameters.AddWithValue("@Cantidad", detalle.Cantidad);
                        cmd.Parameters.AddWithValue("@PrecioUnitario", detalle.PrecioUnitario);
                        cmd.Parameters.AddWithValue("@SubTotal", detalle.SubTotal);
                        cmd.Parameters.AddWithValue("@Impuesto", detalle.Impuesto);
                        cmd.Parameters.AddWithValue("@TotalDetalle", detalle.TotalDetalle);
                        cmd.Parameters.AddWithValue("@Estado", detalle.Estado);
                        cmd.Parameters.AddWithValue("@UsuarioSistema", detalle.UsuarioSistema);
                        cmd.Parameters.AddWithValue("@FechaSistema", detalle.FechaSistema);
                        cmd.Parameters.AddWithValue("@HoraSistema", detalle.HoraSistema);

                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al agregar el registro: ", ex);
            }
        }


        /*----- Editar -----*/
        public bool MtdEditarDetalleFactura(DetalleFacturasEntidad detalle)
        {
            try
            {
                using (SqlConnection conn = conexionDatos.MtdConexionDB())
                {
                    conn.Open();
                    string QueryEditar = @"
                        UPDATE Tbl_DetalleFacturas
                        SET
                            CodigoFactura    = @CodigoFactura,
                            TipoConcepto     = @TipoConcepto,
                            CodigoReferencia = @CodigoReferencia,
                            Cantidad         = @Cantidad,
                            PrecioUnitario   = @PrecioUnitario,
                            SubTotal         = @SubTotal,
                            Impuesto         = @Impuesto,
                            TotalDetalle     = @TotalDetalle,
                            Estado           = @Estado,
                            UsuarioSistema   = @UsuarioSistema,
                            FechaSistema     = @FechaSistema,
                            HoraSistema      = @HoraSistema
                        WHERE CodigoDetalle = @CodigoDetalle;";

                    using (SqlCommand cmd = new SqlCommand(QueryEditar, conn))
                    {
                        cmd.Parameters.AddWithValue("@CodigoDetalle", detalle.CodigoDetalle);
                        cmd.Parameters.AddWithValue("@CodigoFactura", detalle.CodigoFactura);
                        cmd.Parameters.AddWithValue("@TipoConcepto", detalle.TipoConcepto);
                        cmd.Parameters.AddWithValue("@CodigoReferencia", detalle.CodigoReferencia);
                        cmd.Parameters.AddWithValue("@Cantidad", detalle.Cantidad);
                        cmd.Parameters.AddWithValue("@PrecioUnitario", detalle.PrecioUnitario);
                        cmd.Parameters.AddWithValue("@SubTotal", detalle.SubTotal);
                        cmd.Parameters.AddWithValue("@Impuesto", detalle.Impuesto);
                        cmd.Parameters.AddWithValue("@TotalDetalle", detalle.TotalDetalle);
                        cmd.Parameters.AddWithValue("@Estado", detalle.Estado);
                        cmd.Parameters.AddWithValue("@UsuarioSistema", detalle.UsuarioSistema);
                        cmd.Parameters.AddWithValue("@FechaSistema", detalle.FechaSistema);
                        cmd.Parameters.AddWithValue("@HoraSistema", detalle.HoraSistema);

                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al editar el registro: ", ex);
            }
        }

        /*----- Eliminar -----*/
        public bool MtdEliminarDetalleFactura(int CodigoDetalle)
        {
            try
            {
                using (SqlConnection conn = conexionDatos.MtdConexionDB())
                {
                    conn.Open();
                    string QueryEliminar = @"
                        DELETE FROM Tbl_DetalleFacturas
                        WHERE CodigoDetalle = @CodigoDetalle;";

                    using (SqlCommand cmd = new SqlCommand(QueryEliminar, conn))
                    {
                        cmd.Parameters.AddWithValue("@CodigoDetalle", CodigoDetalle);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al eliminar el registro: " + ex.Message);
            }
        }

        /*----- Buscar -----*/
        public DataTable MtdBuscar(int CodigoDetalle)
        {
            try
            {
                using (SqlConnection conn = conexionDatos.MtdConexionDB())
                {
                    conn.Open();
                    string QueryBuscar = @"
                         SELECT *
                         FROM Tbl_DetalleFacturas
                         WHERE CodigoDetalle LIKE '%' + @CodigoDetalle + '%';";

                    using (SqlCommand cmd = new SqlCommand(QueryBuscar, conn))
                    {
                        cmd.Parameters.AddWithValue("@CodigoDetalle", CodigoDetalle);

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        return dt;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al buscar el registro: " + ex.Message);
            }
        }

        /*----- ComboBox CodigoFactura -----*/
        // Viene de Tbl_Facturas
        public List<dynamic> MtdComboBoxFactura()
        {
            List<dynamic> ListarDatos = new List<dynamic>();

            try
            {
                using (SqlConnection conn = conexionDatos.MtdConexionDB())
                {
                    conn.Open();
                    string QueryFactura = @"
                        SELECT CodigoFactura, FechaFactura
                        FROM Tbl_Facturas;";

                    using (SqlCommand cmd = new SqlCommand(QueryFactura, conn))
                    {
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                ListarDatos.Add(new
                                {
                                    Value = dr["CodigoFactura"],
                                    Text = $"{dr["CodigoFactura"]} - {Convert.ToDateTime(dr["FechaFactura"]).ToString("dd/MM/yyyy")}"
                                });
                            }
                        }
                    }
                }
                return ListarDatos;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al cargar facturas: " + ex.Message);
            }
        }



    }
}
