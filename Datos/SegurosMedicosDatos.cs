using Entidad;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace Datos
{
    public class SegurosMedicosDatos
    {
        Conexion conexionDatos = new Conexion();

        /*----- Consultar -----*/
        public List<SegurosMedicosEntidad> MtdConsultar()
        {
            List<SegurosMedicosEntidad> ListarDatos = new List<SegurosMedicosEntidad>();

            try
            {
                using (SqlConnection conn = conexionDatos.MtdConexionDB())
                {
                    conn.Open();
                    string QuerySelect = @"
                                   SELECT * FROM Tbl_SegurosMedicos ORDER BY CodigoSeguro ASC;
                                                                ";

                    using (SqlCommand cmd = new SqlCommand(QuerySelect, conn))
                    {
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                ListarDatos.Add(new SegurosMedicosEntidad()
                                {
                                    CodigoSeguro = Convert.ToInt32(dr["CodigoSeguro"]),
                                    NombreSeguro = dr["NombreSeguro"].ToString(),
                                    TipoSeguro = dr["TipoSeguro"].ToString(),
                                    PorcentajeCobertura = Convert.ToDecimal(dr["PorcentajeCobertura"]),
                                    Telefono = dr["Telefono"].ToString(),
                                    Direccion = dr["Direccion"].ToString(),
                                    MontoMaximo = Convert.ToDecimal(dr["MontoMaximo"]),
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
        public bool MtdAgregarSegurosMedicos(SegurosMedicosEntidad segurosMedicos)
        {
            try
            {
                using (SqlConnection conn = conexionDatos.MtdConexionDB())
                {
                    conn.Open();
                    string QueryAgregar = @"
                        INSERT INTO Tbl_SegurosMedicos
                        (
                            NombreSeguro,
                            TipoSeguro,
                            PorcentajeCobertura,
                            Telefono,
                            Direccion,
                            MontoMaximo,
                            Estado,
                            UsuarioSistema,
                            FechaSistema,
                            HoraSistema
                        )
                        VALUES
                        (
                            @NombreSeguro,
                            @TipoSeguro,
                            @PorcentajeCobertura,
                            @Telefono,
                            @Direccion,
                            @MontoMaximo,
                            @Estado,
                            @UsuarioSistema,
                            @FechaSistema,
                            @HoraSistema
                        );";

                    using (SqlCommand cmd = new SqlCommand(QueryAgregar, conn))
                    {
                        cmd.Parameters.AddWithValue("@NombreSeguro", segurosMedicos.NombreSeguro);
                        cmd.Parameters.AddWithValue("@TipoSeguro", segurosMedicos.TipoSeguro);
                        cmd.Parameters.AddWithValue("@PorcentajeCobertura", segurosMedicos.PorcentajeCobertura);
                        cmd.Parameters.AddWithValue("@Telefono", segurosMedicos.Telefono);
                        cmd.Parameters.AddWithValue("@Direccion", segurosMedicos.Direccion);
                        cmd.Parameters.AddWithValue("@MontoMaximo", segurosMedicos.MontoMaximo);
                        cmd.Parameters.AddWithValue("@Estado", segurosMedicos.Estado);
                        cmd.Parameters.AddWithValue("@UsuarioSistema", segurosMedicos.UsuarioSistema);
                        cmd.Parameters.AddWithValue("@FechaSistema", segurosMedicos.FechaSistema);
                        cmd.Parameters.AddWithValue("@HoraSistema", segurosMedicos.HoraSistema);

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
        public bool MtdEditarSegurosMedicos(SegurosMedicosEntidad segurosMedicos)
        {
            try
            {
                using (SqlConnection conn = conexionDatos.MtdConexionDB())
                {
                    conn.Open();
                    string QueryEditar = @"
                        UPDATE Tbl_SegurosMedicos
                        SET
                            NombreSeguro        = @NombreSeguro,
                            TipoSeguro          = @TipoSeguro,
                            PorcentajeCobertura = @PorcentajeCobertura,
                            Telefono            = @Telefono,
                            Direccion           = @Direccion,
                            MontoMaximo         = @MontoMaximo,
                            Estado              = @Estado,
                            UsuarioSistema      = @UsuarioSistema,
                            FechaSistema        = @FechaSistema,
                            HoraSistema         = @HoraSistema
                        WHERE CodigoSeguro = @CodigoSeguro;";

                    using (SqlCommand cmd = new SqlCommand(QueryEditar, conn))
                    {
                        cmd.Parameters.AddWithValue("@CodigoSeguro", segurosMedicos.CodigoSeguro);
                        cmd.Parameters.AddWithValue("@NombreSeguro", segurosMedicos.NombreSeguro);
                        cmd.Parameters.AddWithValue("@TipoSeguro", segurosMedicos.TipoSeguro);
                        cmd.Parameters.AddWithValue("@PorcentajeCobertura", segurosMedicos.PorcentajeCobertura);
                        cmd.Parameters.AddWithValue("@Telefono", segurosMedicos.Telefono);
                        cmd.Parameters.AddWithValue("@Direccion", segurosMedicos.Direccion);
                        cmd.Parameters.AddWithValue("@MontoMaximo", segurosMedicos.MontoMaximo);
                        cmd.Parameters.AddWithValue("@Estado", segurosMedicos.Estado);
                        cmd.Parameters.AddWithValue("@UsuarioSistema", segurosMedicos.UsuarioSistema);
                        cmd.Parameters.AddWithValue("@FechaSistema", segurosMedicos.FechaSistema);
                        cmd.Parameters.AddWithValue("@HoraSistema", segurosMedicos.HoraSistema);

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
        public bool MtdEliminarSegurosMedicos(int CodigoSeguro)
        {
            try
            {
                using (SqlConnection conn = conexionDatos.MtdConexionDB())
                {
                    conn.Open();
                    string QueryEliminar = @"
                        DELETE FROM Tbl_SegurosMedicos
                        WHERE CodigoSeguro = @CodigoSeguro;";

                    using (SqlCommand cmd = new SqlCommand(QueryEliminar, conn))
                    {
                        cmd.Parameters.AddWithValue("@CodigoSeguro", CodigoSeguro);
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
        public DataTable MtdBuscar(int CodigoSeguro)
        {
            try
            {
                using (SqlConnection conn = conexionDatos.MtdConexionDB())
                {
                    conn.Open();
                    string QueryBuscar = @"
                        SELECT *
                        FROM Tbl_SegurosMedicos
                        WHERE CodigoSeguro = @CodigoSeguro;";

                    using (SqlCommand cmd = new SqlCommand(QueryBuscar, conn))
                    {
                        cmd.Parameters.AddWithValue("@CodigoSeguro", CodigoSeguro);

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

        /*----- ComboBox Nombre Seguro -----*/
        public List<dynamic> MtdListaSeguros()
        {
            List<dynamic> ListarDatos = new List<dynamic>();

            try
            {
                using (SqlConnection conn = conexionDatos.MtdConexionDB())
                {
                    conn.Open();
                    string QueryListaSeguros = @"
                        SELECT CodigoSeguro, NombreSeguro
                        FROM Tbl_SegurosMedicos
                        WHERE Estado = 1
                        ORDER BY NombreSeguro ASC;";

                    using (SqlCommand cmd = new SqlCommand(QueryListaSeguros, conn))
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

        /*----- ComboBox Tipo Seguro -----*/
        public List<dynamic> MtdComboBoxTipoSeguro()
        {
            List<dynamic> ListarDatos = new List<dynamic>();

            try
            {
                using (SqlConnection conn = conexionDatos.MtdConexionDB())
                {
                    conn.Open();
                    string QueryTipoSeguro = @"
                        SELECT DISTINCT TipoSeguro
                        FROM Tbl_SegurosMedicos
                        WHERE Estado = 1
                        ORDER BY TipoSeguro ASC;";

                    using (SqlCommand cmd = new SqlCommand(QueryTipoSeguro, conn))
                    {
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                ListarDatos.Add(new
                                {
                                    Value = dr["TipoSeguro"],
                                    Text = dr["TipoSeguro"].ToString()
                                });
                            }
                        }
                    }
                }
                return ListarDatos;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al cargar tipos de seguro: " + ex.Message);
            }
        }

        /*----- Obtener PorcentajeCobertura por TipoSeguro -----*/
        public decimal MtdPorcentajeCobertura(string TipoSeguro)
        {
            try
            {
                using (SqlConnection conn = conexionDatos.MtdConexionDB())
                {
                    conn.Open();
                    string Query = @"
                        SELECT TOP 1 PorcentajeCobertura
                        FROM Tbl_SegurosMedicos
                        WHERE TipoSeguro = @TipoSeguro
                        AND Estado = 1;";

                    using (SqlCommand cmd = new SqlCommand(Query, conn))
                    {
                        cmd.Parameters.AddWithValue("@TipoSeguro", TipoSeguro);
                        object resultado = cmd.ExecuteScalar();
                        return resultado != null ? Convert.ToDecimal(resultado) : 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener porcentaje: " + ex.Message);
            }
        }

        /*----- Obtener MontoMaximo por TipoSeguro -----*/
        public decimal MtdMontoMaximoPorTipo(string TipoSeguro)
        {
            try
            {
                using (SqlConnection conn = conexionDatos.MtdConexionDB())
                {
                    conn.Open();
                    string Query = @"
                        SELECT TOP 1 MontoMaximo
                        FROM Tbl_SegurosMedicos
                        WHERE TipoSeguro = @TipoSeguro
                        AND Estado = 1;";

                    using (SqlCommand cmd = new SqlCommand(Query, conn))
                    {
                        cmd.Parameters.AddWithValue("@TipoSeguro", TipoSeguro);
                        object resultado = cmd.ExecuteScalar();
                        return resultado != null ? Convert.ToDecimal(resultado) : 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener monto máximo: " + ex.Message);
            }
        }
    }
}