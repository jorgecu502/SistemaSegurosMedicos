using Datos;
using Entidad;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio
{
    public class DetalleFacturasNegocio
    {
        DetalleFacturasDatos detalleFacturasDatos = new DetalleFacturasDatos();

        /*----- Consultar -----*/
        public List<DetalleFacturasEntidad> MtdConsultar()
        {
            return detalleFacturasDatos.MtdConsultar();
        }

        /*----- Agregar -----*/
        public bool MtdAgregarDetalleFactura(DetalleFacturasEntidad detalle)
        {
            return detalleFacturasDatos.MtdAgregarDetalleFactura(detalle);
        }

        /*----- Editar -----*/
        public bool MtdEditarDetalleFactura(DetalleFacturasEntidad detalle)
        {

            return detalleFacturasDatos.MtdEditarDetalleFactura(detalle);
        }

        /*----- Eliminar -----*/
        public bool MtdEliminarDetalleFactura(int CodigoDetalle)
        {
            return detalleFacturasDatos.MtdEliminarDetalleFactura(CodigoDetalle);
        }

        /*----- Buscar -----*/
        public List<DetalleFacturasEntidad> MtdBuscar(int CodigoDetalle)
        {
            DataTable dt = detalleFacturasDatos.MtdBuscar(CodigoDetalle);
            List<DetalleFacturasEntidad> lista = new List<DetalleFacturasEntidad>();

            foreach (DataRow row in dt.Rows)
            {
                lista.Add(new DetalleFacturasEntidad
                {
                    CodigoDetalle = Convert.ToInt32(row["CodigoDetalle"]),
                    CodigoFactura = Convert.ToInt32(row["CodigoFactura"]),
                    TipoConcepto = row["TipoConcepto"].ToString(),
                    CodigoReferencia = Convert.ToInt32(row["CodigoReferencia"]),
                    Cantidad = Convert.ToInt32(row["Cantidad"]),
                    PrecioUnitario = Convert.ToDecimal(row["PrecioUnitario"]),
                    SubTotal = Convert.ToDecimal(row["SubTotal"]),
                    Impuesto = Convert.ToDecimal(row["Impuesto"]),
                    TotalDetalle = Convert.ToDecimal(row["TotalDetalle"]),
                    Estado = Convert.ToBoolean(row["Estado"]),
                    UsuarioSistema = row["UsuarioSistema"].ToString(),
                    FechaSistema = Convert.ToDateTime(row["FechaSistema"]),
                    HoraSistema = TimeSpan.Parse(row["HoraSistema"].ToString())
                });
            }
            return lista;
        }

        /*----- ComboBox Facturas -----*/
        public List<dynamic> MtdComboBoxFactura()
        {
            return detalleFacturasDatos.MtdComboBoxFactura();
        }

        /*----- Metodos de calculo -----*/
        const double PorcentajeImpuesto = 0.12;

        // SubTotal 
        public double MtdCalcularSubTotal(int Cantidad, double PrecioUnitario)
        {
            return Cantidad * PrecioUnitario;
        }

        // Impuesto 
        public double MtdCalcularImpuesto(double SubTotal)
        {
            return SubTotal * PorcentajeImpuesto;
        }

        // TotalDetalle 
        public double MtdCalcularTotalDetalle(double SubTotal, double Impuesto)
        {
            return SubTotal + Impuesto;
        }


    }
}
