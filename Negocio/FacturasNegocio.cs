using Datos;
using Entidad;
using System;
using System.Collections.Generic;
using System.Data;

namespace Negocio
{
    public class FacturasNegocio
    {
        FacturasDatos facturasDatos = new FacturasDatos();

        /*----- Consultar -----*/
        public List<FacturasEntidad> MtdConsultar()
        {
            return facturasDatos.MtdConsultar();
        }

        /*----- Agregar -----*/
        public bool MtdAgregarFactura(FacturasEntidad factura)
        {
            return facturasDatos.MtdAgregarFactura(factura);
        }

        /*----- Editar -----*/
        public bool MtdEditarFactura(FacturasEntidad factura)
        {
            return facturasDatos.MtdEditarFactura(factura);
        }

        /*----- Eliminar -----*/
        public bool MtdEliminarFactura(int CodigoFactura)
        {
            return facturasDatos.MtdEliminarFactura(CodigoFactura);
        }

        /*----- Buscar -----*/
        public List<FacturasEntidad> MtdBuscar(int CodigoFactura)
        {
            DataTable dt = facturasDatos.MtdBuscar(CodigoFactura);
            List<FacturasEntidad> lista = new List<FacturasEntidad>();

            foreach (DataRow row in dt.Rows)
            {
                lista.Add(new FacturasEntidad
                {
                    CodigoFactura = Convert.ToInt32(row["CodigoFactura"]),
                    CodigoAtencion = Convert.ToInt32(row["CodigoAtencion"]),
                    CodigoSeguro = Convert.ToInt32(row["CodigoSeguro"]),
                    FechaFactura = Convert.ToDateTime(row["FechaFactura"]),
                    SubTotal = Convert.ToDecimal(row["SubTotal"]),
                    DescuentoSeguro = Convert.ToDecimal(row["DescuentoSeguro"]),
                    Impuesto = Convert.ToDecimal(row["Impuesto"]),
                    TotalPagar = Convert.ToDecimal(row["TotalPagar"]),
                    Estado = Convert.ToBoolean(row["Estado"]),
                    UsuarioSistema = row["UsuarioSistema"].ToString(),
                    FechaSistema = Convert.ToDateTime(row["FechaSistema"]),
                    HoraSistema = TimeSpan.Parse(row["HoraSistema"].ToString())
                });
            }
            return lista;
        }

        /*----- ComboBox Atenciones -----*/
        public List<dynamic> MtdComboBoxAtencion()
        {
            return facturasDatos.MtdComboBoxAtencion();
        }

        /*----- ComboBox Seguros -----*/
        public List<dynamic> MtdComboBoxSeguro()
        {
            return facturasDatos.MtdComboBoxSeguro();
        }

        /*----- Lista Facturas para otras tablas -----*/
        public List<dynamic> MtdListaFacturas()
        {
            return facturasDatos.MtdListaFacturas();
        }

        /*----- Obtener TotalPagar para Pagos -----*/
        public decimal MtdObtenerTotalPagar(int CodigoFactura)
        {
            return facturasDatos.MtdObtenerTotalPagar(CodigoFactura);
        }

        /*----- Obtener FechaFactura para calcular Mora -----*/
        public DateTime MtdObtenerFechaFactura(int CodigoFactura)
        {
            return facturasDatos.MtdObtenerFechaFactura(CodigoFactura);
        }

        /*----- Metodos de calculo segun proyecto -----*/

        // DescuentoSeguro
        public decimal MtdCalcularDescuentoSeguro(decimal SubTotal, int CodigoSeguro)
        {
            decimal porcentaje = facturasDatos.MtdObtenerPorcentajeCobertura(CodigoSeguro);
            return SubTotal * porcentaje;
        }

        // Impuesto 
        public decimal MtdCalcularImpuesto(decimal SubTotal, decimal DescuentoSeguro)
        {
            return (SubTotal - DescuentoSeguro) * 0.12m;
        }

        // TotalPagar 
        public decimal MtdCalcularTotalPagar(decimal SubTotal, decimal DescuentoSeguro, decimal Impuesto)
        {
            return SubTotal - DescuentoSeguro + Impuesto;
        }
    }
}