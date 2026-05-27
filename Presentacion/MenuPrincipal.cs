using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Presentacion
{
    public partial class MenuPrincipal : Form
    {
        public MenuPrincipal()
        {
            InitializeComponent();
        }

        //evento para ingresar a seguros
        private void btnSeguros_Click(object sender, EventArgs e)
        {
           SegurosForm segurosForm = new SegurosForm();
            segurosForm.Show();
        }

        //evento para ingresar a Facturas
        private void btnFacturas_Click(object sender, EventArgs e)
        {
            FacturasForm facturasForm = new FacturasForm();
            facturasForm.Show();
        }

        //evento para cerrar el programa
        private void BtnCerrarr_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
