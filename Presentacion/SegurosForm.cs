using ClosedXML.Excel;
using Entidad;
using Negocio;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace Presentacion
{
    public partial class SegurosForm : Form
    {
        // Instanciar
        SegurosMedicosNegocio segurosMedicosNegocio = new SegurosMedicosNegocio();

        public SegurosForm()
        {
            InitializeComponent();
        }

        private void SegurosForm_Load(object sender, EventArgs e)
        {
            MtdConsultar();
            MtdEstadoFilaSeleccionada(false);

            // Cargar ComboBoxes al iniciar
            MtdComboBoxNombreSeguro();
            MtdComboBoxTipoSeguro();
        }


        /*  ----- Consultar -----   */

        private void MtdConsultar()
        {
            try
            {
                dgvSegurosMedicos.DataSource = segurosMedicosNegocio.MtdConsultar();
                dgvSegurosMedicos.ClearSelection();
                dgvSegurosMedicos.CurrentCell = null;
                MtdActualizarTotalRegistros();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MtdActualizarTotalRegistros()
        {
            int total = dgvSegurosMedicos.Rows.Count;
            lblTotalRegistros.Text = $"Cantidad registros: {total}";
        }


        /*  ----- BOTON NUEVO Y CANCELAR -----  */

        private void MtdEstadoFilaSeleccionada(bool Estado)
        {
            btnEditar.Enabled = Estado;
            btnEliminar.Enabled = Estado;
            btnCancelar.Enabled = Estado;
            btnNuevo.Enabled = !Estado;
            btnGuardar.Enabled = false;

            // Controles del form
            txtCodigoSeguro.Enabled = false;
            cboxNombreSeguro.Enabled = Estado;
            cboxTipoSeguro.Enabled = Estado;
            txtPorcentajeCobertura.Enabled = false; // Siempre deshabilitado, se calcula solo
            nudCostoMaximo.Enabled = Estado;
            txtTelefono.Enabled = Estado;
            txtDireccion.Enabled = Estado;
            chkActivo.Enabled = Estado;
            chkInactivo.Enabled = Estado;
        }

        private void MtdEstadoBotonNuevo()
        {
            btnEditar.Enabled = false;
            btnEliminar.Enabled = false;
            btnCancelar.Enabled = true;
            btnNuevo.Enabled = false;
            btnGuardar.Enabled = true;

            // Controles habilitados al dar Nuevo
            txtCodigoSeguro.Enabled = false; // Lo genera la BD
            cboxNombreSeguro.Enabled = true;
            cboxTipoSeguro.Enabled = true;
            txtPorcentajeCobertura.Enabled = false; // Se calcula solo
            nudCostoMaximo.Enabled = true;
            txtTelefono.Enabled = true;
            txtDireccion.Enabled = true;
            chkActivo.Enabled = true;
            chkInactivo.Enabled = true;
        }

        private void MtdLimpiarControlesForm()
        {
            txtCodigoSeguro.Clear();
            txtPorcentajeCobertura.Clear();
            txtTelefono.Clear();
            txtDireccion.Clear();

            cboxNombreSeguro.SelectedIndex = -1;
            cboxTipoSeguro.SelectedIndex = -1;

            nudCostoMaximo.Value = 0;

            chkActivo.Checked = false;
            chkInactivo.Checked = false;

            dgvSegurosMedicos.ClearSelection();
            dgvSegurosMedicos.CurrentCell = null;

            foreach (DataGridViewRow row in dgvSegurosMedicos.Rows)
            {
                row.Cells["Seleccionar"].Value = false;
                row.DefaultCellStyle.BackColor = Color.White;
            }
        }

        // Boton Nuevo
        private void btnNuevo_Click(object sender, EventArgs e)
        {
            MtdLimpiarControlesForm();
            MtdEstadoBotonNuevo();
            cboxNombreSeguro.Focus();
        }

        // Boton Cancelar
        private void btnCancelar_Click(object sender, EventArgs e)
        {
            MtdLimpiarControlesForm();
            MtdEstadoFilaSeleccionada(false);
        }


        /*  ----- VALIDAR DATOS -----  */

        private bool MtdValidaDatos()
        {
            if (cboxNombreSeguro.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione un Nombre de Seguro.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboxNombreSeguro.Focus();
                return false;
            }

            if (cboxTipoSeguro.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione un Tipo de Seguro.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboxTipoSeguro.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtTelefono.Text))
            {
                MessageBox.Show("Ingrese un Teléfono.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTelefono.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtDireccion.Text))
            {
                MessageBox.Show("Ingrese una Dirección.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDireccion.Focus();
                return false;
            }

            if (nudCostoMaximo.Value <= 0)
            {
                MessageBox.Show("Ingrese un Monto Máximo válido.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nudCostoMaximo.Focus();
                return false;
            }

            if (!chkActivo.Checked && !chkInactivo.Checked)
            {
                MessageBox.Show("Seleccione un Estado (Activo o Inactivo).", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }


        /*  ----- GUARDAR -----  */
        private void btnGuardar_Click_1(object sender, EventArgs e)
        {
            if (MtdValidaDatos() == false)
                return;

            try
            {
                decimal porcentaje = 0;
                if (!string.IsNullOrWhiteSpace(txtPorcentajeCobertura.Text))
                {
                    porcentaje = Convert.ToDecimal(txtPorcentajeCobertura.Text);
                }

                SegurosMedicosEntidad seguro = new SegurosMedicosEntidad
                {
                    NombreSeguro = cboxNombreSeguro.Text,
                    TipoSeguro = cboxTipoSeguro.Text,
                    PorcentajeCobertura = porcentaje,
                    Telefono = txtTelefono.Text,
                    Direccion = txtDireccion.Text,
                    MontoMaximo = nudCostoMaximo.Value,
                    Estado = chkActivo.Checked,
                    UsuarioSistema = "admin",
                    FechaSistema = DateTime.Now,
                    HoraSistema = DateTime.Now.TimeOfDay
                };

                segurosMedicosNegocio.MtdAgregarSegurosMedicos(seguro);
                MessageBox.Show("Seguro médico agregado correctamente.", "Confirmación", MessageBoxButtons.OK, MessageBoxIcon.Information);
                MtdLimpiarControlesForm();
                MtdConsultar();
                MtdEstadoFilaSeleccionada(false);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    


        /*  ----- EDITAR -----  */

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCodigoSeguro.Text))
            {
                MessageBox.Show("Seleccione un registro para editar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MtdValidaDatos() == false)
                return;

            try
            {
                decimal porcentaje = 0;
                if (!string.IsNullOrWhiteSpace(txtPorcentajeCobertura.Text))
                {
                    porcentaje = Convert.ToDecimal(txtPorcentajeCobertura.Text);
                }

                SegurosMedicosEntidad seguro = new SegurosMedicosEntidad
                {
                    CodigoSeguro = Convert.ToInt32(txtCodigoSeguro.Text),
                    NombreSeguro = cboxNombreSeguro.Text,
                    TipoSeguro = cboxTipoSeguro.Text,
                    PorcentajeCobertura = porcentaje,
                    Telefono = txtTelefono.Text,
                    Direccion = txtDireccion.Text,
                    MontoMaximo = nudCostoMaximo.Value,
                    Estado = chkActivo.Checked,
                    UsuarioSistema = "admin",
                    FechaSistema = DateTime.Now,
                    HoraSistema = DateTime.Now.TimeOfDay
                };


                segurosMedicosNegocio.MtdEditarSegurosMedicos(seguro);
                MessageBox.Show("Seguro médico actualizado correctamente.", "Confirmación", MessageBoxButtons.OK, MessageBoxIcon.Information);
                MtdLimpiarControlesForm();
                MtdConsultar();
                MtdEstadoFilaSeleccionada(false);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        /*  ----- ELIMINAR -----  */

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCodigoSeguro.Text))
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
                int codigoSeguro = Convert.ToInt32(txtCodigoSeguro.Text);
                bool resultado = segurosMedicosNegocio.MtdEliminarSegurosMedicos(codigoSeguro);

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


        /*  ----- DATAGRIDVIEW Y SELECCIONAR -----  */

        private void MtdCargarDatosFilaEnControlesForm(int filaSeleccionada)
        {
            var seguro = (SegurosMedicosEntidad)dgvSegurosMedicos.Rows[filaSeleccionada].DataBoundItem;

            txtCodigoSeguro.Text = seguro.CodigoSeguro.ToString();
            txtPorcentajeCobertura.Text = seguro.PorcentajeCobertura.ToString("0.00");
            txtTelefono.Text = seguro.Telefono;
            txtDireccion.Text = seguro.Direccion;
            nudCostoMaximo.Value = seguro.MontoMaximo;

            chkActivo.Checked = seguro.Estado == true;
            chkInactivo.Checked = seguro.Estado == false;

            foreach (var item in cboxNombreSeguro.Items)
            {
                var value = item.GetType().GetProperty("Value").GetValue(item, null);
                if (Convert.ToInt32(value) == seguro.CodigoSeguro)
                {
                    cboxNombreSeguro.SelectedItem = item;
                    break;
                }
            }

            foreach (var item in cboxTipoSeguro.Items)
            {
                var value = item.GetType().GetProperty("Value").GetValue(item, null);
                if (value.ToString() == seguro.TipoSeguro)
                {
                    cboxTipoSeguro.SelectedItem = item;
                    break;
                }
            }
        }

        private int? filaActiva = null;

        private void MtdActivarFilaSeleccionada(int filaSeleccionada)
        {
            if (filaActiva.HasValue)
            {
                dgvSegurosMedicos.Rows[filaActiva.Value].Cells["Seleccionar"].Value = false;
                dgvSegurosMedicos.Rows[filaActiva.Value].DefaultCellStyle.BackColor = Color.White;
            }

            filaActiva = filaSeleccionada;

            dgvSegurosMedicos.Rows[filaSeleccionada].Cells["Seleccionar"].Value = true;
            dgvSegurosMedicos.Rows[filaSeleccionada].DefaultCellStyle.BackColor = Color.FromArgb(220, 235, 255);

            MtdCargarDatosFilaEnControlesForm(filaSeleccionada);
            MtdEstadoFilaSeleccionada(true);
        }

        private void MtdDesactivarFilaSeleccionada()
        {
            if (filaActiva.HasValue)
            {
                dgvSegurosMedicos.Rows[filaActiva.Value].Cells["Seleccionar"].Value = false;
                dgvSegurosMedicos.Rows[filaActiva.Value].DefaultCellStyle.BackColor = Color.White;
            }

            filaActiva = null;
            MtdLimpiarControlesForm();
            MtdEstadoFilaSeleccionada(false);
        }


        private void dgvSegurosMedicos_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (dgvSegurosMedicos.Columns[e.ColumnIndex].Name != "Seleccionar")
                return;

            dgvSegurosMedicos.CommitEdit(DataGridViewDataErrorContexts.Commit);

            if (!chkSeleccionar.Checked)
                return;

            bool seleccionado = Convert.ToBoolean(
                dgvSegurosMedicos.Rows[e.RowIndex].Cells["Seleccionar"].Value ?? false);

            if (seleccionado)
                MtdDesactivarFilaSeleccionada();
            else
                MtdActivarFilaSeleccionada(e.RowIndex);

        }



        private void chkSeleccionar_CheckedChanged_1(object sender, EventArgs e)
        {
            dgvSegurosMedicos.Columns["Seleccionar"].ReadOnly = !chkSeleccionar.Checked;
            btnEditar.Enabled = chkSeleccionar.Checked;
            MtdDesactivarFilaSeleccionada();
        }



        /*  ----- COMBOBOXES -----  */

        private void MtdComboBoxNombreSeguro()
        {
            var Lista = segurosMedicosNegocio.MtdListaSeguros();
            cboxNombreSeguro.Items.Clear();

            foreach (var seguro in Lista)
            {
                cboxNombreSeguro.Items.Add(seguro);
            }
            cboxNombreSeguro.DisplayMember = "Text";
            cboxNombreSeguro.ValueMember = "Value";
        }

        private void MtdComboBoxTipoSeguro()
        {
            var Lista = segurosMedicosNegocio.MtdComboBoxTipoSeguro();
            cboxTipoSeguro.Items.Clear();

            foreach (var tipo in Lista)
            {
                cboxTipoSeguro.Items.Add(tipo);
            }
            cboxTipoSeguro.DisplayMember = "Text";
            cboxTipoSeguro.ValueMember = "Value";
        }


        /*  ----- EVENTO COMBOBOX TIPO SEGURO -----  */

        private void cboxTipoSeguro_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboxTipoSeguro.SelectedIndex == -1)
                return;

            if (!cboxTipoSeguro.Enabled)
                return;

            try
            {
                var varTipoSeguro = (dynamic)cboxTipoSeguro.SelectedItem;
                string TipoSeguro = varTipoSeguro.GetType()
                                   .GetProperty("Value")
                                   .GetValue(varTipoSeguro, null).ToString();

                decimal porcentaje = segurosMedicosNegocio.MtdPorcentajeCobertura(TipoSeguro);
                txtPorcentajeCobertura.Text = porcentaje.ToString("0.00");

                decimal montoMaximo = segurosMedicosNegocio.MtdMontoMaximoPorTipo(TipoSeguro);
                nudCostoMaximo.Value = montoMaximo;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        /*  ----- CHECKBOXES ESTADO -----  */

        private void chkActivo_CheckedChanged_1(object sender, EventArgs e)
        {
            if (chkActivo.Checked)
                chkInactivo.Checked = false;

        }

        private void chkInactivo_CheckedChanged_1(object sender, EventArgs e)
        {
            if (chkInactivo.Checked)
                chkActivo.Checked = false;

        }
      


        /*  ----- BUSCAR -----  */

        private void btnBuscar_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtBuscarNombre.Text))
                {
                    MtdConsultar();
                    return;
                }

                List<SegurosMedicosEntidad> lista = segurosMedicosNegocio.MtdBuscar(
                    Convert.ToInt32(txtBuscarNombre.Text));

                dgvSegurosMedicos.DataSource = lista;
                MtdLimpiarControlesForm();
                MtdEstadoFilaSeleccionada(false);
                MtdActualizarTotalRegistros();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        /*  ----- CERRAR -----  */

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

        /*  ----- CERRAR FORMULARIO -----  */
        private void BtnCerrarr_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtPorcentajeCobertura_TextChanged(object sender, EventArgs e)
        {

        }

        private void printDocument1_PrintPage(object sender, PrintPageEventArgs e)
        {
            Font tituloFont = new Font("Arial", 16, FontStyle.Bold);
            Font textFont = new Font("Arial", 11);
            Brush brush = Brushes.Black;

            float y = 40;
            float margenizquierdo = 50;

            e.Graphics.DrawString("DATOS DEL ENVIO DE SEGUROS MEDICOS", textFont, brush, margenizquierdo, y); y += 40;

            e.Graphics.DrawString($"CodigoSeguro: {txtCodigoSeguro.Text}", textFont, brush, margenizquierdo, y); y += 25;
            e.Graphics.DrawString($"NombreSeguro: {cboxNombreSeguro.SelectedItem}", textFont, brush, margenizquierdo, y); y += 25;
            e.Graphics.DrawString($"TipoSeguro: {cboxTipoSeguro.SelectedItem}", textFont, brush, margenizquierdo, y); y += 25;
            e.Graphics.DrawString($"PorcentajeCobertura: {txtPorcentajeCobertura.Text}", textFont, brush, margenizquierdo, y); y += 25;
            e.Graphics.DrawString($"Telefono: {txtTelefono.Text}", textFont, brush, margenizquierdo, y); y += 25;
            e.Graphics.DrawString($"Direccion: {txtDireccion.Text}", textFont, brush, margenizquierdo, y); y += 25;
            e.Graphics.DrawString($"MontoMaximo: {nudCostoMaximo.Value}", textFont, brush, margenizquierdo, y); y += 25;
            e.Graphics.DrawString($"Estado: {(chkActivo.Checked ? "Activo" : "Inactivo")}", textFont, brush, margenizquierdo, y); y += 25;
            e.Graphics.DrawString($"UsuarioSistema: admin", textFont, brush, margenizquierdo, y); y += 25;
            e.Graphics.DrawString($"FechaSistema: {DateTime.Now:d}", textFont, brush, margenizquierdo, y); y += 25;
            e.Graphics.DrawString($"HoraSistema: {DateTime.Now:hh:mm tt}", textFont, brush, margenizquierdo, y); y += 25;
            e.Graphics.DrawString($"Total Registros: {lblTotalRegistros.Text}", textFont, brush, margenizquierdo, y); y += 25;
        }

        private void btnImprimir_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCodigoSeguro.Text))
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

        private void btnExportar_Click(object sender, EventArgs e)
        { // ---> CAMBIAR: Nombre a DataGridView
            if (dgvSegurosMedicos.Rows.Count == 0)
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
                    FileName = "Listado_ControlCitas.xlsx"
                };

                if (saveFile.ShowDialog() != DialogResult.OK)
                    return;

                // ---> CAMBIAR: Nombre a pestaña de excel (hoja)
                using (XLWorkbook wb = new XLWorkbook())
                {
                    var ws = wb.Worksheets.Add("ControlCitas");

                    int colIndex = 1;

                    //  Encabezados 
                    foreach (DataGridViewColumn col in dgvSegurosMedicos.Columns)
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

                    foreach (DataGridViewRow row in dgvSegurosMedicos.Rows)
                    {
                        colIndex = 1;

                        foreach (DataGridViewColumn col in dgvSegurosMedicos.Columns)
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