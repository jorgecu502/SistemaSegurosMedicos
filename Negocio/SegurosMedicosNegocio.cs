using Datos;
using Entidad;
using System;
using System.Collections.Generic;
using System.Data;

namespace Negocio
{
    public class SegurosMedicosNegocio
    {
        SegurosMedicosDatos segurosMedicosDatos = new SegurosMedicosDatos();

        /*----- Consultar -----*/
        public List<SegurosMedicosEntidad> MtdConsultar()
        {
            return segurosMedicosDatos.MtdConsultar();
        }

        /*----- Agregar -----*/
        public bool MtdAgregarSegurosMedicos(SegurosMedicosEntidad segurosMedicos)
        {
            segurosMedicos.PorcentajeCobertura = MtdCalcularPorcentajeCobertura(segurosMedicos.TipoSeguro);
            return segurosMedicosDatos.MtdAgregarSegurosMedicos(segurosMedicos);
        }

        /*----- Editar -----*/
        public bool MtdEditarSegurosMedicos(SegurosMedicosEntidad segurosMedicos)
        {
            segurosMedicos.PorcentajeCobertura = MtdCalcularPorcentajeCobertura(segurosMedicos.TipoSeguro);
            return segurosMedicosDatos.MtdEditarSegurosMedicos(segurosMedicos);
        }

        /*----- Eliminar -----*/
        public bool MtdEliminarSegurosMedicos(int CodigoSeguro)
        {
            return segurosMedicosDatos.MtdEliminarSegurosMedicos(CodigoSeguro);
        }

        /*----- Buscar -----*/
        public List<SegurosMedicosEntidad> MtdBuscar(int CodigoSeguro)
        {
            DataTable dt = segurosMedicosDatos.MtdBuscar(CodigoSeguro);
            List<SegurosMedicosEntidad> lista = new List<SegurosMedicosEntidad>();

            foreach (DataRow row in dt.Rows)
            {
                lista.Add(new SegurosMedicosEntidad
                {
                    CodigoSeguro = Convert.ToInt32(row["CodigoSeguro"]),
                    NombreSeguro = row["NombreSeguro"].ToString(),
                    TipoSeguro = row["TipoSeguro"].ToString(),
                    PorcentajeCobertura = Convert.ToDecimal(row["PorcentajeCobertura"]),
                    Telefono = row["Telefono"].ToString(),
                    Direccion = row["Direccion"].ToString(),
                    MontoMaximo = Convert.ToDecimal(row["MontoMaximo"]),
                    Estado = Convert.ToBoolean(row["Estado"]),
                    UsuarioSistema = row["UsuarioSistema"].ToString(),
                    FechaSistema = Convert.ToDateTime(row["FechaSistema"]),
                    HoraSistema = TimeSpan.Parse(row["HoraSistema"].ToString())
                });
            }
            return lista;
        }

        /*----- ComboBox Nombre Seguro -----*/
        public List<dynamic> MtdListaSeguros()
        {
            return segurosMedicosDatos.MtdListaSeguros();
        }

        /*----- ComboBox Tipo Seguro -----*/
        public List<dynamic> MtdComboBoxTipoSeguro()
        {
            return segurosMedicosDatos.MtdComboBoxTipoSeguro();
        }

        /*----- Porcentaje Cobertura desde BD -----*/
        public decimal MtdPorcentajeCobertura(string TipoSeguro)
        {
            return segurosMedicosDatos.MtdPorcentajeCobertura(TipoSeguro);
        }

        /*----- MontoMaximo desde BD -----*/
        public decimal MtdMontoMaximoPorTipo(string TipoSeguro)
        {
            return segurosMedicosDatos.MtdMontoMaximoPorTipo(TipoSeguro);
        }

        /*----- Calcular Porcentaje (método lógica del proyecto) -----*/
        public decimal MtdCalcularPorcentajeCobertura(string TipoSeguro)
        {
            switch (TipoSeguro)
            {
                case "Básico": return 0.50m;
                case "Intermedio": return 0.70m;
                case "Premium": return 0.90m;
                default: return 0.00m;
            }
        }
    }
}