using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidad
{
    public class DetalleFacturasEntidad
    {
        [Key]
        public int CodigoDetalle { get; set; }
        [Required]
        public int CodigoFactura { get; set; }
        [Required]
        public string TipoConcepto { get; set; }
        [Required]
        public int CodigoReferencia { get; set; }
        [Required]
        public int Cantidad { get; set; }
        [Required]
        public decimal PrecioUnitario { get; set; }
        public decimal SubTotal { get; set; }
        public decimal Impuesto { get; set; }
        public decimal TotalDetalle { get; set; }
        public bool Estado { get; set; }
        public string UsuarioSistema { get; set; }
        public DateTime FechaSistema { get; set; }
        public TimeSpan HoraSistema { get; set; }

    }
}
