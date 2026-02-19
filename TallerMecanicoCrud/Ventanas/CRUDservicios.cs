using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using TallerMecanicoCrud.Clases;
using TallerMecanicoCrud.Dao;

namespace TallerMecanicoCrud
{
    public partial class CRUDservicios : Form
    {
        public CRUDservicios()
        {
            InitializeComponent();
        }
        clsDao dao = new clsDao();

        private void CRUDservicios_Load(object sender, EventArgs e)
        {
            actualizarTabla();
        }
        private void actualizarTabla()
        {
            dgvEliminarServicio.DataSource = dao.ConsultarServicios();
            dgvModificarServicio.DataSource = dao.ConsultarServicios();
        }
        private void LimpiarCampos()
        {
            txtClaveServicioAgregar.Clear();
            txtNombreServicioAgregar.Clear();
            txtCostoBaseServicioAgregar.Clear();
            txtHorasEstimadasAgregar.Clear();
            txtDescripcionServicioAgregar.Clear();
        }

        private void btnAgregarServicio_Click(object sender, EventArgs e)
        {
            if (txtClaveServicioAgregar.Text == "" || txtNombreServicioAgregar.Text == "" || txtCostoBaseServicioAgregar.Text == "" ||
                txtHorasEstimadasAgregar.Text == "")
            {
                MessageBox.Show("Todos los campos deben de estar llenos para agregar un servicio");
                return;
            }
            decimal costoBase;
            int horasEstimadas;
            if (!decimal.TryParse(txtCostoBaseServicioAgregar.Text, out costoBase))
            {
                MessageBox.Show("El costo base tiene que ser un numero.");
                return;
            }
            if (!int.TryParse(txtHorasEstimadasAgregar.Text, out horasEstimadas))
            {
                MessageBox.Show("Las horas estimadas tienen que ser un numero entero.");
                return;
            }
            if (horasEstimadas < 0)
            {
                MessageBox.Show("Las horas estimadas no pueden ser negativas.");
                return;
            }
            if (costoBase < 0)
            {
                MessageBox.Show("El costo base no puede ser negativo.");
                return;
            }
            clsServicios Servicio = new clsServicios
            {
                claveServicio = txtClaveServicioAgregar.Text,
                nombreServicio = txtNombreServicioAgregar.Text,
                descripcion = txtDescripcionServicioAgregar.Text,
                costoBase = costoBase,
                tiempoEstimadoHoras = horasEstimadas
            };
            if (dao.InsertarServicio(Servicio))
            {
                MessageBox.Show("Servicio agregado exitosamente.");
                LimpiarCampos();
                actualizarTabla();
            }
        }

        private void btnEliminarServicio_Click(object sender, EventArgs e)
        {
            if (txtClaveServicioEliminar.Text == "")
            {
                MessageBox.Show("Escribe el código de la refacción a eliminar.");
                return;
            }
            DialogResult confirmacion = MessageBox.Show("Estas seguro de que deseas eliminar el servicio? "
                + txtClaveServicioEliminar.Text + "?", "Confirmar Eliminacion",
                                                      MessageBoxButtons.YesNo,
                                                      MessageBoxIcon.Warning);
            if (confirmacion == DialogResult.Yes)
            {
                if (dao.EliminarServicio(txtClaveServicioEliminar.Text))
                {
                    MessageBox.Show("Refaccion eliminada con exito.");
                    txtClaveServicioEliminar.Clear();
                    actualizarTabla();
                }
                else
                {
                    MessageBox.Show("No se pudo eliminar la refacción. Verifique que el codigo exista.");
                }
            }
        }

        private void btnModificarServicio_Click(object sender, EventArgs e)
        {
            if (txtClaveServicioModificar.Text == "")
            {
                MessageBox.Show("Seleccione un servicio a modificar.");
                return;
            }
            decimal costoBase;
            int horasEstimadas;
            if (!decimal.TryParse(txtCostoBaseServicioModificar.Text, out costoBase))
            {
                MessageBox.Show("El costo base tiene que ser un numero.");
                return;
            }
            if (!int.TryParse(txtHorasEstimadasServicioModificar.Text, out horasEstimadas))
            {
                MessageBox.Show("Las horas estimadas tienen que ser un numero entero.");
                return;
            }
            if (horasEstimadas < 0)
            {
                MessageBox.Show("Las horas estimadas no pueden ser negativas.");
                return;
            }
            if (costoBase < 0)
            {
                MessageBox.Show("El costo base no puede ser negativo.");
                return;
            }
            clsServicios Servicio = new clsServicios
            {
                claveServicio = txtClaveServicioModificar.Text,
                nombreServicio = txtNombreServicioModificar.Text,
                descripcion = txtDescripcionServicioModificar.Text,
                costoBase = costoBase,
                tiempoEstimadoHoras = horasEstimadas
            };
            if (dao.ModificarServicio(Servicio))
            {
                MessageBox.Show("Servicio modificado exitosamente.");
                txtClaveServicioModificar.Clear();
                txtNombreServicioModificar.Clear();
                txtDescripcionServicioModificar.Clear();
                txtCostoBaseServicioModificar.Clear();
                txtHorasEstimadasServicioModificar.Clear();
                actualizarTabla();
            }
            else
            {
                MessageBox.Show("Error no se pudo modificar el servicio.");
            }
        }

        private void dgvModificarServicio_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvModificarServicio.Rows[e.RowIndex];
                txtClaveServicioModificar.Text = row.Cells["claveServicio"].Value.ToString();
                txtNombreServicioModificar.Text = row.Cells["nombreServicio"].Value.ToString();
                txtDescripcionServicioModificar.Text = row.Cells["descripcion"].Value.ToString();
                txtCostoBaseServicioModificar.Text = row.Cells["costoBase"].Value.ToString();
                txtHorasEstimadasServicioModificar.Text = row.Cells["tiempoEstimadoHoras"].Value.ToString();
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvEliminarServicio_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvEliminarServicio.Rows[e.RowIndex];
                txtClaveServicioEliminar.Text = fila.Cells["claveServicio"].Value.ToString();
            }
        }
    }
}
