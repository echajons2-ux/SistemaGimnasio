using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Entidad;
using Negocio;

namespace Presentacion
{
    public partial class RentaVehiculosForm : Form
    {
        InscripcionNegocio inscripcionNegocio = new InscripcionNegocio();
        public RentaVehiculosForm()
        {
            InitializeComponent();
        }  
        private void RentaVehiculosForm_Load(object sender, EventArgs e)
        {
            MtdConsultarInscripcion();
            MtdEstadoFilaSelecionada(false);
        }

        /*  ---------------- Consultar ---------------   */

        // Consultar datos de la tabla e imprimir en DataGridView
        private void MtdConsultarInscripcion()
        {
            try
            {
                dgvInscripcionGim.DataSource = inscripcionNegocio.MtdConsultarInscripcion();
                dgvInscripcionGim.ClearSelection();
                dgvInscripcionGim.CurrentCell = null;
                MtdActualizarTotalRegistros();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        // Contar lineas del DataGridView
        private void MtdActualizarTotalRegistros()
        {
            int total = dgvInscripcionGim.Rows.Count;
            lblTotalRegistros.Text = $"Cantidad registros: {total}";
        }

        /*  ----- BOTON NUEVO Y CANCELAR  ----- */

        // Evento: Valida si hay fila seleccionada del DataGridView
        private void MtdEstadoFilaSelecionada(bool Estado)
        {
            // Nombre botones Forms
            btnEditar.Enabled = Estado;
            btnEliminar.Enabled = Estado;
            btnCancelar.Enabled = Estado;
            btnImprimir.Enabled = Estado;
            btnNuevo.Enabled = !Estado;
            btnGuardar.Enabled = false;

            // ---> CAMBIAR: Controles forms

            txtCodigoInscripcion.Enabled = Estado;
            cboxCodigoCliente.Enabled = Estado;
            cboxCodigoEntrenador.Enabled = Estado;
            cboxTipoMembresia.Enabled = Estado;
            dtpFechaInicio.Enabled = Estado;
            nudCantidadMeses.Enabled = Estado;
            nudCostoMensual.Enabled = Estado;
            nudCostoTotal.Enabled = Estado;
            nudDescuento.Enabled = Estado;
            nudSubtotal.Enabled = Estado;
            nudImpuesto.Enabled = Estado;
            nudTotalPagar.Enabled = Estado;


        }

        // Evento: Valida si dieron clic en el boton Nuevo
        private void MtdEstadoBotonNuevo()
        {
            // Nombre botones Forms
            btnEditar.Enabled = false;
            btnEliminar.Enabled = false;
            btnCancelar.Enabled = true;
            btnNuevo.Enabled = false;
            btnGuardar.Enabled = true;

            // ---> CAMBIAR: Controles forms

            txtCodigoInscripcion.Enabled = false;
            cboxCodigoCliente.Enabled = true;
            cboxCodigoEntrenador.Enabled = true;
            cboxTipoMembresia.Enabled = true;
            dtpFechaInicio.Enabled = true;
            nudCantidadMeses.Enabled = true;
            nudCostoMensual.Enabled = true;
            nudCostoTotal.Enabled = true;
            nudDescuento.Enabled = true;
            nudSubtotal.Enabled = true;
            nudImpuesto.Enabled = true;
            nudTotalPagar.Enabled = true;
        }

        // Evento: Limpiar los controles del forms y DataGridView
        private void MtdLimpiarControlesForm()
        {
            // ---> CAMBIAR: Controles forms


            txtCodigoInscripcion.Clear();
            cboxCodigoCliente.SelectedIndex = -1; ;
            cboxCodigoEntrenador.SelectedIndex = -1;
            cboxTipoMembresia.SelectedIndex = -1;
            dtpFechaInicio.Value = DateTime.Today;
            nudCantidadMeses.Value = 0;
            nudCostoMensual.Value = 0;
            nudCostoTotal.Value = 0;
            nudDescuento.Value = 0;
            nudSubtotal.Value = 0;
            nudImpuesto.Value = 0;
            nudTotalPagar.Value = 0;


            // ---> CAMBIAR: Nombre del DataGridView
            dgvInscripcionGim.ClearSelection();
            dgvInscripcionGim.CurrentCell = null;

            foreach (DataGridViewRow row in dgvInscripcionGim.Rows)
            {
                row.Cells["Seleccionar"].Value = false;
                row.DefaultCellStyle.BackColor = Color.White;
            }
        }
        private void btnNuevo_Click(object sender, EventArgs e)
        {
            MtdLimpiarControlesForm();
            MtdEstadoBotonNuevo();
            // ---> CAMBIAR: Nombre Control del forms
            cboxCodigoCliente.Focus();
        }
        
        private void btnCancelar_Click(object sender, EventArgs e)
        {
             MtdLimpiarControlesForm();
             MtdEstadoFilaSelecionada(false);
        }

      

        /*  ----- DATAGRIDVIEW Y SELECCIONAR   ----- */

        // Cargar datos de la fila a los controles del form
        private void MtdCargarDatosFilaEnControlesForm(int filaSeleccionada)
        {
            // ---> CAMBIAR: Nombres por Controles del forms <----- //
            var Inscripcion = (InscripcionEntidad)dgvInscripcionGim.Rows[filaSeleccionada].DataBoundItem;


            txtCodigoInscripcion.Text = Inscripcion.CodigoInscripcion.ToString();
            cboxCodigoCliente.SelectedItem = Inscripcion.CodigoCliente; 
            cboxCodigoEntrenador.SelectedItem = Inscripcion.CodigoEntrenador;
            cboxTipoMembresia.SelectedItem = Inscripcion.CodigoTipoMembresia;
            dtpFechaInicio.Value = Inscripcion.FechaInicio;
            nudCantidadMeses.Value = Inscripcion.Meses;
            nudCostoMensual.Value = Inscripcion.CostoMensual;
            nudCostoTotal.Value = Inscripcion.CostoTotal;
            nudDescuento.Value = Inscripcion.Descuento;
            nudSubtotal.Value = Inscripcion.SubTotal;
            nudImpuesto.Value = Inscripcion.Impuesto;
            nudTotalPagar.Value = Inscripcion.TotalPagar;
            
            txtBuscarNombre.Clear();
        }

        // Activar fila seleccionada
        private int? filaActiva = null;
        private void MtdActivarFilaSeleccionada(int filaSeleccionada)
        {
            // ---> CAMBIAR: Nombre del DataGridView <----- //
            if (filaActiva.HasValue)
            {
                dgvInscripcionGim.Rows[filaActiva.Value].Cells["Seleccionar"].Value = false;
                dgvInscripcionGim.Rows[filaActiva.Value].DefaultCellStyle.BackColor = Color.White;
            }

            filaActiva = filaSeleccionada;

            dgvInscripcionGim.Rows[filaSeleccionada].Cells["Seleccionar"].Value = true;
            dgvInscripcionGim.Rows[filaSeleccionada].DefaultCellStyle.BackColor = Color.FromArgb(220, 235, 255);

            MtdCargarDatosFilaEnControlesForm(filaSeleccionada);
            MtdEstadoFilaSelecionada(true);
        }

        // Desactivar fila seleccionada
        private void MtdDesactivaFilaSeleccionada()
        {
            // ---> CAMBIAR: Nombre del DataGridView <----- //
            if (filaActiva.HasValue)
            {
                dgvInscripcionGim.Rows[filaActiva.Value].Cells["Seleccionar"].Value = false;
                dgvInscripcionGim.Rows[filaActiva.Value].DefaultCellStyle.BackColor = Color.White;
            }

            filaActiva = null;

            MtdLimpiarControlesForm();
            MtdEstadoFilaSelecionada(false);
        }

      







        /*  ---------------- Agregar ---------------   */


    }
}
