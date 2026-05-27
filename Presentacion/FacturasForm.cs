using ClosedXML.Excel;
using DocumentFormat.OpenXml.Office2010.PowerPoint;
using Entidad;
using Negocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Presentacion
{
    public partial class FacturasForm : Form
    {
        FacturasNegocio facturasNegocio = new FacturasNegocio();//INSTANCIA

        public FacturasForm()
        {
            InitializeComponent();
        }

        private void FacturasForm_Load(object sender, EventArgs e)
        {
            MtdConsultar();
            MtdEstadoFilaSeleccionada(false);

            // Cargar ComboBoxes al iniciar
            MtdComboBoxAtencion();
            MtdComboBoxSeguro();
        }

        /*----- Consultar -----*/
        private void MtdConsultar()
        {
            try
            {
                dgvFacturas.DataSource = facturasNegocio.MtdConsultar();
                dgvFacturas.ClearSelection();
                dgvFacturas.CurrentCell = null;
                MtdActualizarTotalRegistros();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /*------Actualizar-----*/
        private void MtdActualizarTotalRegistros()
        {
            int total = dgvFacturas.Rows.Count;
            lblTotalRegistros.Text = $"Cantidad registros: {total}";
        }

        /*----- Estado Botones -----*/

        /*----- Estado Botones Fila Seleccionada -----*/
        private void MtdEstadoFilaSeleccionada(bool Estado)
        {
            btnEditar.Enabled = Estado;
            btnEliminar.Enabled = Estado;
            btnCancelar.Enabled = Estado;
            btnImprimir.Enabled = Estado;
            btnNuevo.Enabled = !Estado;
            btnGuardar.Enabled = false;

            txtCodigoFactura.Enabled = false;
            cboxCodigoAtencion.Enabled = Estado;
            cboxCodigoSeguro.Enabled = Estado;
            dtpFechaFactura.Enabled = Estado;
            nudSubTotal.Enabled = Estado;
            nudDescuentoSeguro.Enabled = false;
            nudImpuesto.Enabled = false;
            nudTotalPagar.Enabled = false;
            chkActivo.Enabled = Estado;
            chkInactivo.Enabled = Estado;
        }

        /*----- Estado Botones Nuevo -----*/
        private void MtdEstadoBotonNuevo()
        {
            btnEditar.Enabled = false;
            btnEliminar.Enabled = false;
            btnCancelar.Enabled = true;
            btnNuevo.Enabled = false;
            btnGuardar.Enabled = true;

            txtCodigoFactura.Enabled = false;
            cboxCodigoAtencion.Enabled = true;
            cboxCodigoSeguro.Enabled = true;
            dtpFechaFactura.Enabled = true;
            nudSubTotal.Enabled = true;
            nudDescuentoSeguro.Enabled = false;
            nudImpuesto.Enabled = false;
            nudTotalPagar.Enabled = false;
            chkActivo.Enabled = true;
            chkInactivo.Enabled = true;
        }

        /*----- Limpiar Controles Form -----*/
        private void MtdLimpiarControlesForm()
        {
            txtCodigoFactura.Clear();

            cboxCodigoAtencion.SelectedIndex = -1;
            cboxCodigoSeguro.SelectedIndex = -1;

            dtpFechaFactura.Value = DateTime.Today;
            nudSubTotal.Value = 0;
            nudDescuentoSeguro.Value = 0;
            nudImpuesto.Value = 0;
            nudTotalPagar.Value = 0;

            chkActivo.Checked = false;
            chkInactivo.Checked = false;

            dgvFacturas.ClearSelection();
            dgvFacturas.CurrentCell = null;

            foreach (DataGridViewRow row in dgvFacturas.Rows)
            {
                row.Cells["Seleccionar"].Value = false;
                row.DefaultCellStyle.BackColor = Color.White;
            }
        }

        /*------Boton Nuevo -----*/
        private void btnNuevo_Click(object sender, EventArgs e)
        {
            MtdLimpiarControlesForm();
            MtdEstadoBotonNuevo();
            cboxCodigoAtencion.Focus();
        }

        /*------Boton Cancelar -----*/
        private void btnCancelar_Click(object sender, EventArgs e)
        {
            MtdLimpiarControlesForm();
            MtdEstadoFilaSeleccionada(false);
        }

        /*----- Validar Datos -----*/
        private bool MtdValidaDatos()
        {
            if (cboxCodigoAtencion.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione una Atención.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboxCodigoAtencion.Focus();
                return false;
            }

            if (cboxCodigoSeguro.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione un Seguro Médico.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboxCodigoSeguro.Focus();
                return false;
            }

            if (dtpFechaFactura.Value.Date > DateTime.Today)
            {
                MessageBox.Show("La Fecha de Factura no puede ser mayor a la fecha actual.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpFechaFactura.Focus();
                return false;
            }

            if (nudSubTotal.Value <= 0)
            {
                MessageBox.Show("El SubTotal debe ser mayor a cero.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nudSubTotal.Focus();
                return false;
            }

            if (!chkActivo.Checked && !chkInactivo.Checked)
            {
                MessageBox.Show("Seleccione un Estado (Activo o Inactivo).", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

          

            return true;
        }

        /*----- Boton Guardar -----*/
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (MtdValidaDatos() == false)
                return;

            // Capturar CodigoAtencion del ComboBox
            var SelectedCodigoAtencion = (dynamic)cboxCodigoAtencion.SelectedItem;
            int CodigoAtencion = (int)SelectedCodigoAtencion.GetType()
                                .GetProperty("Value").GetValue(SelectedCodigoAtencion, null);

            // Capturar CodigoSeguro del ComboBox
            var SelectedCodigoSeguro = (dynamic)cboxCodigoSeguro.SelectedItem;
            int CodigoSeguro = (int)SelectedCodigoSeguro.GetType()
                              .GetProperty("Value").GetValue(SelectedCodigoSeguro, null);

            try
            {
                FacturasEntidad factura = new FacturasEntidad
                {
                    CodigoAtencion = CodigoAtencion,
                    CodigoSeguro = CodigoSeguro,
                    FechaFactura = dtpFechaFactura.Value,
                    SubTotal = nudSubTotal.Value,
                    DescuentoSeguro = nudDescuentoSeguro.Value,
                    Impuesto = nudImpuesto.Value,
                    TotalPagar = nudTotalPagar.Value,
                    Estado = chkActivo.Checked,
                    UsuarioSistema = "admin",
                    FechaSistema = DateTime.Now,
                    HoraSistema = DateTime.Now.TimeOfDay
                };

                facturasNegocio.MtdAgregarFactura(factura);
                MessageBox.Show("Factura agregada correctamente.", "Confirmación", MessageBoxButtons.OK, MessageBoxIcon.Information);
                MtdLimpiarControlesForm();
                MtdConsultar();
                MtdEstadoFilaSeleccionada(false);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /*----- Boton Editar -----*/
        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCodigoFactura.Text))
            {
                MessageBox.Show("Seleccione un registro para editar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MtdValidaDatos() == false)
                return;

            // Capturar CodigoAtencion del ComboBox
            var SelectedCodigoAtencion = (dynamic)cboxCodigoAtencion.SelectedItem;
            int CodigoAtencion = (int)SelectedCodigoAtencion.GetType()
                                .GetProperty("Value").GetValue(SelectedCodigoAtencion, null);

            // Capturar CodigoSeguro del ComboBox
            var SelectedCodigoSeguro = (dynamic)cboxCodigoSeguro.SelectedItem;
            int CodigoSeguro = (int)SelectedCodigoSeguro.GetType()
                              .GetProperty("Value").GetValue(SelectedCodigoSeguro, null);

            try
            {
                FacturasEntidad factura = new FacturasEntidad
                {
                    CodigoFactura = Convert.ToInt32(txtCodigoFactura.Text),
                    CodigoAtencion = CodigoAtencion,
                    CodigoSeguro = CodigoSeguro,
                    FechaFactura = dtpFechaFactura.Value,
                    SubTotal = nudSubTotal.Value,
                    DescuentoSeguro = nudDescuentoSeguro.Value,
                    Impuesto = nudImpuesto.Value,
                    TotalPagar = nudTotalPagar.Value,
                    Estado = chkActivo.Checked,
                    UsuarioSistema = "admin",
                    FechaSistema = DateTime.Now,
                    HoraSistema = DateTime.Now.TimeOfDay
                };

                facturasNegocio.MtdEditarFactura(factura);
                MessageBox.Show("Factura actualizada correctamente.", "Confirmación", MessageBoxButtons.OK, MessageBoxIcon.Information);
                MtdLimpiarControlesForm();
                MtdConsultar();
                MtdEstadoFilaSeleccionada(false);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        /*----- Boton Eliminar -----*/
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCodigoFactura.Text))
            {
                MessageBox.Show("Seleccione un registro a eliminar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult respuesta = MessageBox.Show(
                "¿Está seguro que desea eliminar el registro seleccionado?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta != DialogResult.Yes)
                return;

            try
            {
                int codigoFactura = Convert.ToInt32(txtCodigoFactura.Text);
                bool resultado = facturasNegocio.MtdEliminarFactura(codigoFactura);

                if (!resultado)
                {
                    MessageBox.Show("No se pudo eliminar el registro.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show("Registro eliminado correctamente.", "Confirmación", MessageBoxButtons.OK, MessageBoxIcon.Information);
                MtdDesactivarFilaSeleccionada();
                MtdConsultar();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al eliminar", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
        }

        /*-----DataGridView-----*/
        private void MtdCargarDatosFilaEnControlesForm(int filaSeleccionada)
        {
            var factura = (FacturasEntidad)dgvFacturas.Rows[filaSeleccionada].DataBoundItem;

            txtCodigoFactura.Text = factura.CodigoFactura.ToString();
            dtpFechaFactura.Value = factura.FechaFactura;
            nudSubTotal.Value = factura.SubTotal;
            nudDescuentoSeguro.Value = factura.DescuentoSeguro;
            nudImpuesto.Value = factura.Impuesto;
            nudTotalPagar.Value = factura.TotalPagar;

            chkActivo.Checked = factura.Estado == true;
            chkInactivo.Checked = factura.Estado == false;

            // Cargar CodigoAtencion en ComboBox
            foreach (var item in cboxCodigoAtencion.Items)
            {
                var value = item.GetType().GetProperty("Value").GetValue(item, null);
                if (Convert.ToInt32(value) == factura.CodigoAtencion)
                {
                    cboxCodigoAtencion.SelectedItem = item;
                    break;
                }
            }

            // Cargar CodigoSeguro en ComboBox
            foreach (var item in cboxCodigoSeguro.Items)
            {
                var value = item.GetType().GetProperty("Value").GetValue(item, null);
                if (Convert.ToInt32(value) == factura.CodigoSeguro)
                {
                    cboxCodigoSeguro.SelectedItem = item;
                    break;
                }
            }
        }

        //Activa la fila seleccionada
        private int? filaActiva = null;

        /*----Activar Fila Seleccionada-----*/
        private void MtdActivarFilaSeleccionada(int filaSeleccionada)
        {
            if (filaActiva.HasValue)
            {
                dgvFacturas.Rows[filaActiva.Value].Cells["Seleccionar"].Value = false;
                dgvFacturas.Rows[filaActiva.Value].DefaultCellStyle.BackColor = Color.White;
            }

            filaActiva = filaSeleccionada;

            dgvFacturas.Rows[filaSeleccionada].Cells["Seleccionar"].Value = true;
            dgvFacturas.Rows[filaSeleccionada].DefaultCellStyle.BackColor = Color.FromArgb(220, 235, 255);

            MtdCargarDatosFilaEnControlesForm(filaSeleccionada);
            MtdEstadoFilaSeleccionada(true);
        }

        /*----Desactivar Fila Seleccionada-----*/
        private void MtdDesactivarFilaSeleccionada()
        {
            if (filaActiva.HasValue)
            {
                dgvFacturas.Rows[filaActiva.Value].Cells["Seleccionar"].Value = false;
                dgvFacturas.Rows[filaActiva.Value].DefaultCellStyle.BackColor = Color.White;
            }

            filaActiva = null;
            MtdLimpiarControlesForm();
            MtdEstadoFilaSeleccionada(false);
        }

        /*-----Evento Celda Click-----*/
        private void dgvFacturas_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (dgvFacturas.Columns[e.ColumnIndex].Name != "Seleccionar")
                return;

            if (!chkSeleccionar.Checked)
                return;

            bool seleccionado = Convert.ToBoolean(
                dgvFacturas.Rows[e.RowIndex].Cells["Seleccionar"].Value ?? false);

            if (seleccionado)
                MtdDesactivarFilaSeleccionada();
            else
                MtdActivarFilaSeleccionada(e.RowIndex);
        }

        /*---Fila Seleccionada-----*/
        private void chkSeleccionar_CheckedChanged(object sender, EventArgs e)
        {
            dgvFacturas.Columns["Seleccionar"].ReadOnly = !chkSeleccionar.Checked;
            btnEditar.Enabled = chkSeleccionar.Checked;
            MtdDesactivarFilaSeleccionada();
        }

        /*----- Cbox Atencion -----*/
        private void MtdComboBoxAtencion()
        {
            var Lista = facturasNegocio.MtdComboBoxAtencion();
            cboxCodigoAtencion.Items.Clear();

            foreach (var atencion in Lista)
            {
                cboxCodigoAtencion.Items.Add(atencion);
            }
            cboxCodigoAtencion.DisplayMember = "Text";
            cboxCodigoAtencion.ValueMember = "Value";
        }

        /*----- Cbox Seguro -----*/
        private void MtdComboBoxSeguro()
        {
            var Lista = facturasNegocio.MtdComboBoxSeguro();
            cboxCodigoSeguro.Items.Clear();

            foreach (var seguro in Lista)
            {
                cboxCodigoSeguro.Items.Add(seguro);
            }
            cboxCodigoSeguro.DisplayMember = "Text";
            cboxCodigoSeguro.ValueMember = "Value";
        }

        /*----- Evento ComboBox Seguro -----*/
        // Al seleccionar seguro calcula automaticamente
        // DescuentoSeguro, Impuesto y TotalPagar
        private void cboxCodigoSeguro_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (cboxCodigoSeguro.SelectedIndex == -1)
                return;

            if (!cboxCodigoSeguro.Enabled)
                return;

            try
            {
                var SelectedCodigoSeguro = (dynamic)cboxCodigoSeguro.SelectedItem;
                int CodigoSeguro = (int)SelectedCodigoSeguro.GetType()
                                  .GetProperty("Value").GetValue(SelectedCodigoSeguro, null);

                decimal SubTotal = nudSubTotal.Value;
                decimal DescuentoSeguro = facturasNegocio.MtdCalcularDescuentoSeguro(SubTotal, CodigoSeguro);
                decimal Impuesto = facturasNegocio.MtdCalcularImpuesto(SubTotal, DescuentoSeguro);
                decimal TotalPagar = facturasNegocio.MtdCalcularTotalPagar(SubTotal, DescuentoSeguro, Impuesto);

                nudDescuentoSeguro.Value = DescuentoSeguro;
                nudImpuesto.Value = Impuesto;
                nudTotalPagar.Value = TotalPagar;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /*----- Evento SubTotal -----*/
        private void nudSubTotal_ValueChanged(object sender, EventArgs e)
        {
            if (cboxCodigoSeguro.SelectedIndex == -1)
                return;

            try
            {
                var SelectedCodigoSeguro = (dynamic)cboxCodigoSeguro.SelectedItem;
                int CodigoSeguro = (int)SelectedCodigoSeguro.GetType()
                                  .GetProperty("Value").GetValue(SelectedCodigoSeguro, null);

                decimal SubTotal = nudSubTotal.Value;
                decimal DescuentoSeguro = facturasNegocio.MtdCalcularDescuentoSeguro(SubTotal, CodigoSeguro);
                decimal Impuesto = facturasNegocio.MtdCalcularImpuesto(SubTotal, DescuentoSeguro);
                decimal TotalPagar = facturasNegocio.MtdCalcularTotalPagar(SubTotal, DescuentoSeguro, Impuesto);

                nudDescuentoSeguro.Value = DescuentoSeguro;
                nudImpuesto.Value = Impuesto;
                nudTotalPagar.Value = TotalPagar;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        /*----- Evento CheckBox Activo -----*/
        private void chkActivo_CheckedChanged(object sender, EventArgs e)
        {
            if (chkActivo.Checked)
                chkInactivo.Checked = false;
        }

        /*----- Evento CheckBox Inactivo -----*/
        private void chkInactivo_CheckedChanged(object sender, EventArgs e)
        {
            if (chkInactivo.Checked)
                chkActivo.Checked = false;
        }

        /*----- Boton Buscar -----*/
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            try
            {
                List<FacturasEntidad> lista = facturasNegocio.MtdBuscar(
                    Convert.ToInt32(txtBuscarNombre.Text));

                dgvFacturas.DataSource = lista;
                MtdLimpiarControlesForm();
                MtdEstadoFilaSeleccionada(false);
                MtdActualizarTotalRegistros();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /*----- Boton Cerrar -----*/
        private void BtnCerrarr_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        /*----- Boton Limpiar -----*/
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            {
                txtBuscarNombre.Clear();
                MtdConsultar();

                MtdLimpiarControlesForm();
                MtdEstadoFilaSeleccionada(false);
                MtdActualizarTotalRegistros();
            }
        }

        /*-----Imprimir-----*/
        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            Font tituloFont = new Font("Arial", 16, FontStyle.Bold);
            Font textFont = new Font("Arial", 11);
            Brush brush = Brushes.Black;

            float y = 40;
            float margenizquierdo = 50;

            e.Graphics.DrawString("DATOS DEL ENVIO DE PAQUETES", textFont, brush, margenizquierdo, y); y += 40;
            
            e.Graphics.DrawString($"CodigoFactura: {txtCodigoFactura.Text}", textFont, brush, margenizquierdo, y); y += 25;
            e.Graphics.DrawString($"CodigoAtencion: {cboxCodigoAtencion.SelectedItem}", textFont, brush, margenizquierdo, y); y += 25;
            e.Graphics.DrawString($"CodigoSeguro: {cboxCodigoSeguro.SelectedItem}", textFont, brush, margenizquierdo, y); y += 25;
            e.Graphics.DrawString($"FechaFactura: {dtpFechaFactura.Value:d}", textFont, brush, margenizquierdo, y); y += 25;
            e.Graphics.DrawString($"SubTotal: {nudSubTotal.Value}", textFont, brush, margenizquierdo, y); y += 25;
            e.Graphics.DrawString($"DescuentoSeguro: {nudDescuentoSeguro.Value}", textFont, brush, margenizquierdo, y); y += 25;
            e.Graphics.DrawString($"TotalEnvio: {nudImpuesto.Value}", textFont, brush, margenizquierdo, y); y += 25;
            e.Graphics.DrawString($"TotalPagar: {nudTotalPagar.Value}", textFont, brush, margenizquierdo, y); y += 25;
            e.Graphics.DrawString($"Estado: {(chkActivo.Checked ? "Activo" : "Inactivo")}", textFont, brush, margenizquierdo, y); y += 25;
        }

        /*----- Boton Imprimir -----*/
        private void btnImprimir_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCodigoFactura.Text))
            {
                MessageBox.Show("Seleccione un registro a imprimir", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                printDocument1.DefaultPageSettings.Margins = new Margins(20, 20, 20, 20);

                int AltoDocumento = 350;
                int AnchoDocumento = 400;

                printDocument1.DefaultPageSettings.PaperSize = new PaperSize("Documento", AnchoDocumento, AltoDocumento);

                PrintPreviewDialog preview = new PrintPreviewDialog
                {
                    Document = printDocument1,
                    WindowState = FormWindowState.Maximized
                };

                preview.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al imprimir", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /*----- Boton Exportar -----*/
        private void btnExportar_Click(object sender, EventArgs e)
        {
            // ---> CAMBIAR: Nombre a DataGridView
            if (dgvFacturas.Rows.Count == 0)
            {
                MessageBox.Show("No hay registros para exportar", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // ---> CAMBIAR: Nombre al archivo de excel a exportar
                SaveFileDialog saveFile = new SaveFileDialog
                {
                    Filter = "Archivo Excel (*.xlsx)|*.xlsx",
                    FileName = "Listado_Facturas.xlsx"
                };

                if (saveFile.ShowDialog() != DialogResult.OK)
                    return;

                // ---> CAMBIAR: Nombre a pestaña de excel (hoja)
                using (XLWorkbook wb = new XLWorkbook())
                {
                    var ws = wb.Worksheets.Add("ControlCitas");

                    int colIndex = 1;

                    //  Encabezados 
                    foreach (DataGridViewColumn col in dgvFacturas.Columns)
                    {
                        if (col.Visible && col.Name != "Seleccionar")
                        {
                            ws.Cell(1, colIndex).Value = col.HeaderText;
                            ws.Cell(1, colIndex).Style.Font.Bold = true;
                            colIndex++;
                        }
                    }

                    //  Datos DataGridView
                    int rowIndex = 2;

                    foreach (DataGridViewRow row in dgvFacturas.Rows)
                    {
                        colIndex = 1;

                        foreach (DataGridViewColumn col in dgvFacturas.Columns)
                        {
                            if (col.Visible && col.Name != "Seleccionar")
                            {
                                object valorCelda = row.Cells[col.Name].Value;

                                if (valorCelda is DateTime fecha)
                                {
                                    ws.Cell(rowIndex, colIndex).Value = fecha.ToString("dd/MM/yyyy");
                                }
                                else if (valorCelda is bool estado)
                                {
                                    ws.Cell(rowIndex, colIndex).Value = estado ? "Activo" : "Inactivo";
                                }
                                else
                                {
                                    ws.Cell(rowIndex, colIndex).Value = valorCelda?.ToString();
                                }
                                colIndex++;
                            }
                        }

                        rowIndex++;
                    }

                    ws.Columns().AdjustToContents();
                    wb.SaveAs(saveFile.FileName);
                }

                MessageBox.Show("Archivo exportado correctamente.", "Correcto", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al exportar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
