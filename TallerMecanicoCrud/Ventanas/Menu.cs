using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace TallerMecanicoCrud
{
    public partial class Menu : Form
    {
        public Menu()
        {
            InitializeComponent();
        }

        private void btnCrudRefacciones_Click(object sender, EventArgs e)
        {
            CRUDrefacciones crudRefacciones = new CRUDrefacciones();
            crudRefacciones.Show();
        }

        private void btnCrudServicios_Click(object sender, EventArgs e)
        {
            CRUDservicios crudServicios = new CRUDservicios();
            crudServicios.Show();
        }
    }
}
