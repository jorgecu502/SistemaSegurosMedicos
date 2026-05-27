using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidad
{
    public class SegurosMedicosEntidad
    {
        [Key]
        public int CodigoSeguro { get; set; }

        [Required]
        public string NombreSeguro { get; set; }

        [Required]
        public string TipoSeguro { get; set; }

        public decimal PorcentajeCobertura { get; set; }

        [Required]
        public string Telefono { get; set; }

        [Required]
        public string Direccion { get; set; }

        [Required]
        public decimal MontoMaximo { get; set; }

        public bool Estado { get; set; }

        public string UsuarioSistema { get; set; }
        public DateTime FechaSistema { get; set; }
        public TimeSpan HoraSistema { get; set; }
    }
}
