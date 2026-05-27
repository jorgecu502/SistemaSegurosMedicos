using Entidad;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace Datos
{
    public class FacturasDatos
    {
        Conexion conexionDatos = new Conexion();

        /*----- Consultar -----*/
        public List<FacturasEntidad> MtdConsultar()
        {
            List<FacturasEntidad> ListarDatos = new List<FacturasEntidad>();

            try
            {
                using (SqlConnection conn = conexionDatos.MtdConexionDB())
                {
                    conn.Open();
                    string QuerySelect = @"SELECT * 
                                          FROM Tbl_Facturas 
                                          ORDER BY CodigoFactura ASC;";

                    using (SqlCommand cmd = new SqlCommand(QuerySelect, conn))
                    {
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                ListarDatos.Add(new FacturasEntidad()
                                {
                                    CodigoFactura = Convert.ToInt32(dr["CodigoFactura"]),
                                    CodigoAtencion = Convert.ToInt32(dr["CodigoAtencion"]),
                                    CodigoSeguro = Convert.ToInt32(dr["CodigoSeguro"]),
                                    FechaFactura = Convert.ToDateTime(dr["FechaFactura"]),
                                    SubTotal = Convert.ToDecimal(dr["SubTotal"]),
                                    DescuentoSeguro = Convert.ToDecimal(dr["DescuentoSeguro"]),
                                    Impuesto = Convert.ToDecimal(dr["Impuesto"]),
                                    TotalPagar = Convert.ToDecimal(dr["TotalPagar"]),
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
        public bool MtdAgregarFactura(FacturasEntidad factura)
        {
            try
            {
                using (SqlConnection conn = conexionDatos.MtdConexionDB())
                {
                    conn.Open();
                    string QueryAgregar = @"
                        INSERT INTO Tbl_Facturas
                        (
                            CodigoAtencion,
                            CodigoSeguro,
                            FechaFactura,
                            SubTotal,
                            DescuentoSeguro,
                            Impuesto,
                            TotalPagar,
                            Estado,
                            UsuarioSistema,
                            FechaSistema,
                            HoraSistema
                        )
                        VALUES
                        (
                            @CodigoAtencion,
                            @CodigoSeguro,
                            @FechaFactura,
                            @SubTotal,
                            @DescuentoSeguro,
                            @Impuesto,
                            @TotalPagar,
                            @Estado,
                            @UsuarioSistema,
                            @FechaSistema,
                            @HoraSistema
                        );";

                    using (SqlCommand cmd = new SqlCommand(QueryAgregar, conn))
                    {
                        cmd.Parameters.AddWithValue("@CodigoAtencion", factura.CodigoAtencion);
                        cmd.Parameters.AddWithValue("@CodigoSeguro", factura.CodigoSeguro);
                        cmd.Parameters.AddWithValue("@FechaFactura", factura.FechaFactura);
                        cmd.Parameters.AddWithValue("@SubTotal", factura.SubTotal);
                        cmd.Parameters.AddWithValue("@DescuentoSeguro", factura.DescuentoSeguro);
                        cmd.Parameters.AddWithValue("@Impuesto", factura.Impuesto);
                        cmd.Parameters.AddWithValue("@TotalPagar", factura.TotalPagar);
                        cmd.Parameters.AddWithValue("@Estado", factura.Estado);
                        cmd.Parameters.AddWithValue("@UsuarioSistema", factura.UsuarioSistema);
                        cmd.Parameters.AddWithValue("@FechaSistema", factura.FechaSistema);
                        cmd.Parameters.AddWithValue("@HoraSistema", factura.HoraSistema);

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
        public bool MtdEditarFactura(FacturasEntidad factura)
        {
            try
            {
                using (SqlConnection conn = conexionDatos.MtdConexionDB())
                {
                    conn.Open();
                    string QueryEditar = @"
                        UPDATE Tbl_Facturas
                        SET
                            CodigoAtencion  = @CodigoAtencion,
                            CodigoSeguro    = @CodigoSeguro,
                            FechaFactura    = @FechaFactura,
                            SubTotal        = @SubTotal,
                            DescuentoSeguro = @DescuentoSeguro,
                            Impuesto        = @Impuesto,
                            TotalPagar      = @TotalPagar,
                            Estado          = @Estado,
                            UsuarioSistema  = @UsuarioSistema,
                            FechaSistema    = @FechaSistema,
                            HoraSistema     = @HoraSistema
                        WHERE CodigoFactura = @CodigoFactura;";

                    using (SqlCommand cmd = new SqlCommand(QueryEditar, conn))
                    {
                        cmd.Parameters.AddWithValue("@CodigoFactura", factura.CodigoFactura);
                        cmd.Parameters.AddWithValue("@CodigoAtencion", factura.CodigoAtencion);
                        cmd.Parameters.AddWithValue("@CodigoSeguro", factura.CodigoSeguro);
                        cmd.Parameters.AddWithValue("@FechaFactura", factura.FechaFactura);
                        cmd.Parameters.AddWithValue("@SubTotal", factura.SubTotal);
                        cmd.Parameters.AddWithValue("@DescuentoSeguro", factura.DescuentoSeguro);
                        cmd.Parameters.AddWithValue("@Impuesto", factura.Impuesto);
                        cmd.Parameters.AddWithValue("@TotalPagar", factura.TotalPagar);
                        cmd.Parameters.AddWithValue("@Estado", factura.Estado);
                        cmd.Parameters.AddWithValue("@UsuarioSistema", factura.UsuarioSistema);
                        cmd.Parameters.AddWithValue("@FechaSistema", factura.FechaSistema);
                        cmd.Parameters.AddWithValue("@HoraSistema", factura.HoraSistema);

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
        public bool MtdEliminarFactura(int CodigoFactura)
        {
            try
            {
                using (SqlConnection conn = conexionDatos.MtdConexionDB())
                {
                    conn.Open();
                    string QueryEliminar = @"
                        DELETE FROM Tbl_Facturas
                        WHERE CodigoFactura = @CodigoFactura;";

                    using (SqlCommand cmd = new SqlCommand(QueryEliminar, conn))
                    {
                        cmd.Parameters.AddWithValue("@CodigoFactura", CodigoFactura);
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
        public DataTable MtdBuscar(int CodigoFactura)
        {
            try
            {
                using (SqlConnection conn = conexionDatos.MtdConexionDB())
                {
                    conn.Open();
                    string QueryBuscar = @"
                        SELECT *
                        FROM Tbl_Facturas
                        WHERE CodigoFactura = @CodigoFactura;";

                    using (SqlCommand cmd = new SqlCommand(QueryBuscar, conn))
                    {
                        cmd.Parameters.AddWithValue("@CodigoFactura", CodigoFactura);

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

        /*----- ComboBox CodigoAtencion -----*/
        public List<dynamic> MtdComboBoxAtencion()
        {
            List<dynamic> ListarDatos = new List<dynamic>();

            try
            {
                using (SqlConnection conn = conexionDatos.MtdConexionDB())
                {
                    conn.Open();
                    string QueryAtencion = @"
                        SELECT CodigoAtencion 
                        FROM Tbl_AtencionesPacientes;";

                    using (SqlCommand cmd = new SqlCommand(QueryAtencion, conn))
                    {
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                ListarDatos.Add(new
                                {
                                    Value = dr["CodigoAtencion"],
                                    Text = $"{dr["CodigoAtencion"]} - {dr["CodigoAtencion"]}"
                                });
                            }
                        }
                    }
                }
                return ListarDatos;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al cargar atenciones: " + ex.Message);
            }
        }

        /*----- ComboBox CodigoSeguro -----*/
        public List<dynamic> MtdComboBoxSeguro()
        {
            List<dynamic> ListarDatos = new List<dynamic>();

            try
            {
                using (SqlConnection conn = conexionDatos.MtdConexionDB())
                {
                    conn.Open();
                    string QuerySeguro = @"
                        SELECT CodigoSeguro, NombreSeguro
                        FROM Tbl_SegurosMedicos;";

                    using (SqlCommand cmd = new SqlCommand(QuerySeguro, conn))
                    {
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                ListarDatos.Add(new
                                {
                                    Value = dr["CodigoSeguro"],
                                    Text = $"{dr["CodigoSeguro"]} - {dr["NombreSeguro"]}"
                                });
                            }
                        }
                    }
                }
                return ListarDatos;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al cargar seguros: " + ex.Message);
            }
        }

        /*----- Obtener PorcentajeCobertura por CodigoSeguro -----*/
        public decimal MtdObtenerPorcentajeCobertura(int CodigoSeguro)
        {
            try
            {
                using (SqlConnection conn = conexionDatos.MtdConexionDB())
                {
                    conn.Open();
                    string Query = @"
                        SELECT PorcentajeCobertura
                        FROM Tbl_SegurosMedicos
                        WHERE CodigoSeguro = @CodigoSeguro;";

                    using (SqlCommand cmd = new SqlCommand(Query, conn))
                    {
                        cmd.Parameters.AddWithValue("@CodigoSeguro", CodigoSeguro);
                        object resultado = cmd.ExecuteScalar();
                        return resultado != null ? Convert.ToDecimal(resultado) : 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener porcentaje cobertura: " + ex.Message);
            }
        }

        /*----- Lista Facturas para DetalleFacturas y Pagos -----*/
        public List<dynamic> MtdListaFacturas()
        {
            List<dynamic> ListarDatos = new List<dynamic>();

            try
            {
                using (SqlConnection conn = conexionDatos.MtdConexionDB())
                {
                    conn.Open();
                    string QueryFacturas = @"
                        SELECT CodigoFactura, FechaFactura
                        FROM Tbl_Facturas;";

                    using (SqlCommand cmd = new SqlCommand(QueryFacturas, conn))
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

        /*----- Obtener TotalPagar para Pagos -----*/
        public decimal MtdObtenerTotalPagar(int CodigoFactura)
        {
            try
            {
                using (SqlConnection conn = conexionDatos.MtdConexionDB())
                {
                    conn.Open();
                    string Query = @"
                        SELECT TotalPagar
                        FROM Tbl_Facturas
                        WHERE CodigoFactura = @CodigoFactura;";

                    using (SqlCommand cmd = new SqlCommand(Query, conn))
                    {
                        cmd.Parameters.AddWithValue("@CodigoFactura", CodigoFactura);
                        object resultado = cmd.ExecuteScalar();
                        return resultado != null ? Convert.ToDecimal(resultado) : 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener TotalPagar: " + ex.Message);
            }
        }

        /*----- Obtener FechaFactura para calcular Mora en Pagos -----*/
        public DateTime MtdObtenerFechaFactura(int CodigoFactura)
        {
            try
            {
                using (SqlConnection conn = conexionDatos.MtdConexionDB())
                {
                    conn.Open();
                    string Query = @"
                        SELECT FechaFactura
                        FROM Tbl_Facturas
                        WHERE CodigoFactura = @CodigoFactura;";

                    using (SqlCommand cmd = new SqlCommand(Query, conn))
                    {
                        cmd.Parameters.AddWithValue("@CodigoFactura", CodigoFactura);
                        object resultado = cmd.ExecuteScalar();
                        return resultado != null ? Convert.ToDateTime(resultado) : DateTime.Today;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener FechaFactura: " + ex.Message);
            }
        }
    }
}