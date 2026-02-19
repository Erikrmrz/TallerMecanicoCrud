using TallerMecanicoCrud.Clases;
using TallerMecanicoCrud.Dao;
namespace TallerMecanicoCrud
{
    public partial class CRUDrefacciones : Form
    {
        public CRUDrefacciones()
        {
            InitializeComponent();
        }

        clsDao dao = new clsDao();
        private void CRUDrefacciones_Load_1(object sender, EventArgs e)
        {
            ActualizarTabla();
        }

        private void ActualizarTabla()
        {
            dgvEliminar.DataSource = dao.ConsultarRefacciones();
            dgvModificar.DataSource = dao.ConsultarRefacciones();
        }
        private void LimpiarCampos()
        {
            txtCodigoAgregar.Clear();
            txtNombreAgregar.Clear();
            txtMarcaAgregar.Clear();
            txtPrecioAgregar.Clear();
            txtStockActualAgregar.Clear();
            txtStockMinimoAgregar.Clear();
            txtProveedorAgregar.Clear();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (txtCodigoAgregar.Text == "" || txtNombreAgregar.Text == "" || txtPrecioAgregar.Text == "" ||
                txtStockActualAgregar.Text == "" || txtStockMinimoAgregar.Text == "")
            {
                MessageBox.Show("Todos los campos deben de estar llenos para agregar una refaccion");
                return;
            }
            decimal precio;
            int stockA, stockM;

            if (!decimal.TryParse(txtPrecioAgregar.Text, out precio))
            {
                MessageBox.Show("El precio tiene que ser un numero.");
                return;
            }

            if (!int.TryParse(txtStockActualAgregar.Text, out stockA) || !int.TryParse(txtStockMinimoAgregar.Text, out stockM))
            {
                MessageBox.Show("Asegurese que el stock sea un numero y no tenga decimales.");
                return;
            }


            clsRefacciones refa = new clsRefacciones
            {
                codigoRefaccion = txtCodigoAgregar.Text,
                nombre = txtNombreAgregar.Text,
                marca = txtMarcaAgregar.Text,
                precioUnitario = precio,
                stockActual = stockA,
                stockMinimo = stockM,
                proveedor = txtProveedorAgregar.Text
            };

            if (dao.InsertarRefaccion(refa))
            {
                MessageBox.Show("Refacción guardada.");
                LimpiarCampos();
                ActualizarTabla();
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (txtCodigoEliminar.Text == "")
            {
                MessageBox.Show("Escribe el codigo de la refaccion a eliminar.");
                return;
            }
            DialogResult confirmacion = MessageBox.Show("Estas seguro de que deseas eliminar el servicio? "
                + txtCodigoEliminar.Text + "?", "Confirmar Eliminacion",
                                                      MessageBoxButtons.YesNo,
                                                      MessageBoxIcon.Warning);
            if (confirmacion == DialogResult.Yes)
            {
                if (dao.EliminarRefaccion(txtCodigoEliminar.Text))
                {
                    MessageBox.Show("Refaccion eliminada con éxito.");
                    txtCodigoEliminar.Clear();
                    ActualizarTabla();
                }
                else
                {
                    MessageBox.Show("No se pudo eliminar la refaccion. Verifique que el codigo exista.");
                }
            }
        }


        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (txtCodigoRefModificar.Text == "")
            {
                MessageBox.Show("Selecciona una refaccion para modificar.");
                return;
            }

            decimal precio;
            if (!decimal.TryParse(txtPrecioUnitarioModificar.Text, out precio))
            {
                MessageBox.Show("Revisa el formato del precio.");
                return;
            }


            clsRefacciones refa = new clsRefacciones
            {
                codigoRefaccion = txtCodigoRefModificar.Text,
                nombre = txtNombreRefModificar.Text,
                marca = txtMarcaModificar.Text,
                precioUnitario = precio,
                stockActual = int.Parse(txtStockActualModificar.Text),
                stockMinimo = int.Parse(txtStockMinimoModificar.Text),
                proveedor = txtProveedorModificar.Text
            };

            if (dao.ModificarRefaccion(refa))
            {
                MessageBox.Show("Registro actualizado correctamente.");
                ActualizarTabla();
            }
            else
            {
                MessageBox.Show("Error no se pudo modificar la refaccion.");
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvModificar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvModificar.Rows[e.RowIndex];
                txtCodigoRefModificar.Text = fila.Cells["codigoRefaccion"].Value.ToString();
                txtNombreRefModificar.Text = fila.Cells["nombre"].Value.ToString();
                txtMarcaModificar.Text = fila.Cells["marca"].Value.ToString();
                txtPrecioUnitarioModificar.Text = fila.Cells["precioUnitario"].Value.ToString();
                txtProveedorModificar.Text = fila.Cells["proveedor"].Value.ToString();
                txtStockActualModificar.Text = fila.Cells["stockActual"].Value.ToString();
                txtStockMinimoModificar.Text = fila.Cells["stockMinimo"].Value.ToString();
            }
        }

        private void dgvEliminar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvModificar.Rows[e.RowIndex];
                txtCodigoEliminar.Text = fila.Cells["codigoRefaccion"].Value.ToString();
            }
        }
    
    }
}
