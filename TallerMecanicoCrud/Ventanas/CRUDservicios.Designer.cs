namespace TallerMecanicoCrud
{
    partial class CRUDservicios
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            tabControl1 = new TabControl();
            tbAgregar = new TabPage();
            btnAgregarServicio = new Button();
            txtDescripcionServicioAgregar = new TextBox();
            label8 = new Label();
            txtHorasEstimadasAgregar = new TextBox();
            label5 = new Label();
            txtCostoBaseServicioAgregar = new TextBox();
            label4 = new Label();
            txtNombreServicioAgregar = new TextBox();
            label3 = new Label();
            txtClaveServicioAgregar = new TextBox();
            label2 = new Label();
            label1 = new Label();
            tbEliminar = new TabPage();
            btnEliminarServicio = new Button();
            txtClaveServicioEliminar = new TextBox();
            label10 = new Label();
            label9 = new Label();
            dgvEliminarServicio = new DataGridView();
            tbModificar = new TabPage();
            txtDescripcionServicioModificar = new TextBox();
            label14 = new Label();
            txtHorasEstimadasServicioModificar = new TextBox();
            label6 = new Label();
            txtCostoBaseServicioModificar = new TextBox();
            label7 = new Label();
            txtNombreServicioModificar = new TextBox();
            label12 = new Label();
            txtClaveServicioModificar = new TextBox();
            label13 = new Label();
            btnModificarServicio = new Button();
            dgvModificarServicio = new DataGridView();
            label11 = new Label();
            contextMenuStrip1 = new ContextMenuStrip(components);
            btnSalir = new Button();
            tabControl1.SuspendLayout();
            tbAgregar.SuspendLayout();
            tbEliminar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEliminarServicio).BeginInit();
            tbModificar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvModificarServicio).BeginInit();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tbAgregar);
            tabControl1.Controls.Add(tbEliminar);
            tabControl1.Controls.Add(tbModificar);
            tabControl1.Location = new Point(12, 1);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1466, 701);
            tabControl1.TabIndex = 8;
            // 
            // tbAgregar
            // 
            tbAgregar.Controls.Add(btnAgregarServicio);
            tbAgregar.Controls.Add(txtDescripcionServicioAgregar);
            tbAgregar.Controls.Add(label8);
            tbAgregar.Controls.Add(txtHorasEstimadasAgregar);
            tbAgregar.Controls.Add(label5);
            tbAgregar.Controls.Add(txtCostoBaseServicioAgregar);
            tbAgregar.Controls.Add(label4);
            tbAgregar.Controls.Add(txtNombreServicioAgregar);
            tbAgregar.Controls.Add(label3);
            tbAgregar.Controls.Add(txtClaveServicioAgregar);
            tbAgregar.Controls.Add(label2);
            tbAgregar.Controls.Add(label1);
            tbAgregar.Location = new Point(4, 29);
            tbAgregar.Name = "tbAgregar";
            tbAgregar.Size = new Size(1458, 668);
            tbAgregar.TabIndex = 0;
            tbAgregar.Text = "Agregar";
            tbAgregar.UseVisualStyleBackColor = true;
            // 
            // btnAgregarServicio
            // 
            btnAgregarServicio.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAgregarServicio.Location = new Point(456, 506);
            btnAgregarServicio.Name = "btnAgregarServicio";
            btnAgregarServicio.Size = new Size(174, 69);
            btnAgregarServicio.TabIndex = 16;
            btnAgregarServicio.Text = "Agregar";
            btnAgregarServicio.UseVisualStyleBackColor = true;
            btnAgregarServicio.Click += btnAgregarServicio_Click;
            // 
            // txtDescripcionServicioAgregar
            // 
            txtDescripcionServicioAgregar.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtDescripcionServicioAgregar.Location = new Point(335, 315);
            txtDescripcionServicioAgregar.Multiline = true;
            txtDescripcionServicioAgregar.Name = "txtDescripcionServicioAgregar";
            txtDescripcionServicioAgregar.Size = new Size(372, 146);
            txtDescripcionServicioAgregar.TabIndex = 15;
            txtDescripcionServicioAgregar.TextAlign = HorizontalAlignment.Center;
            // 
            // label8
            // 
            label8.BackColor = Color.Silver;
            label8.Enabled = false;
            label8.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.Location = new Point(335, 258);
            label8.Name = "label8";
            label8.Size = new Size(146, 31);
            label8.TabIndex = 14;
            label8.Text = "Descripcion";
            label8.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtHorasEstimadasAgregar
            // 
            txtHorasEstimadasAgregar.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtHorasEstimadasAgregar.Location = new Point(784, 206);
            txtHorasEstimadasAgregar.Name = "txtHorasEstimadasAgregar";
            txtHorasEstimadasAgregar.Size = new Size(307, 30);
            txtHorasEstimadasAgregar.TabIndex = 9;
            txtHorasEstimadasAgregar.TextAlign = HorizontalAlignment.Center;
            // 
            // label5
            // 
            label5.BackColor = Color.Silver;
            label5.Enabled = false;
            label5.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(620, 205);
            label5.Name = "label5";
            label5.Size = new Size(146, 31);
            label5.TabIndex = 8;
            label5.Text = "Horas Estimadas";
            label5.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtCostoBaseServicioAgregar
            // 
            txtCostoBaseServicioAgregar.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtCostoBaseServicioAgregar.Location = new Point(784, 140);
            txtCostoBaseServicioAgregar.Name = "txtCostoBaseServicioAgregar";
            txtCostoBaseServicioAgregar.Size = new Size(307, 30);
            txtCostoBaseServicioAgregar.TabIndex = 7;
            txtCostoBaseServicioAgregar.TextAlign = HorizontalAlignment.Center;
            // 
            // label4
            // 
            label4.BackColor = Color.Silver;
            label4.Enabled = false;
            label4.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(620, 139);
            label4.Name = "label4";
            label4.Size = new Size(146, 31);
            label4.TabIndex = 6;
            label4.Text = "Costo Base";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtNombreServicioAgregar
            // 
            txtNombreServicioAgregar.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNombreServicioAgregar.Location = new Point(259, 203);
            txtNombreServicioAgregar.Name = "txtNombreServicioAgregar";
            txtNombreServicioAgregar.Size = new Size(307, 30);
            txtNombreServicioAgregar.TabIndex = 5;
            txtNombreServicioAgregar.TextAlign = HorizontalAlignment.Center;
            // 
            // label3
            // 
            label3.BackColor = Color.Silver;
            label3.Enabled = false;
            label3.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ControlText;
            label3.Location = new Point(95, 202);
            label3.Name = "label3";
            label3.Size = new Size(146, 31);
            label3.TabIndex = 4;
            label3.Text = "Nombre";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtClaveServicioAgregar
            // 
            txtClaveServicioAgregar.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtClaveServicioAgregar.Location = new Point(259, 139);
            txtClaveServicioAgregar.Name = "txtClaveServicioAgregar";
            txtClaveServicioAgregar.Size = new Size(307, 30);
            txtClaveServicioAgregar.TabIndex = 3;
            txtClaveServicioAgregar.TextAlign = HorizontalAlignment.Center;
            // 
            // label2
            // 
            label2.BackColor = Color.Silver;
            label2.Enabled = false;
            label2.FlatStyle = FlatStyle.Flat;
            label2.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ControlText;
            label2.Location = new Point(95, 138);
            label2.Name = "label2";
            label2.Size = new Size(146, 31);
            label2.TabIndex = 2;
            label2.Text = "Clave Servicio";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            label1.Font = new Font("Algerian", 28.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(211, 36);
            label1.Name = "label1";
            label1.Size = new Size(618, 61);
            label1.TabIndex = 1;
            label1.Text = "Agregar Servicio";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // tbEliminar
            // 
            tbEliminar.Controls.Add(btnEliminarServicio);
            tbEliminar.Controls.Add(txtClaveServicioEliminar);
            tbEliminar.Controls.Add(label10);
            tbEliminar.Controls.Add(label9);
            tbEliminar.Controls.Add(dgvEliminarServicio);
            tbEliminar.Location = new Point(4, 29);
            tbEliminar.Name = "tbEliminar";
            tbEliminar.Size = new Size(1458, 668);
            tbEliminar.TabIndex = 1;
            tbEliminar.Text = "Eliminar";
            tbEliminar.UseVisualStyleBackColor = true;
            // 
            // btnEliminarServicio
            // 
            btnEliminarServicio.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnEliminarServicio.Location = new Point(472, 468);
            btnEliminarServicio.Name = "btnEliminarServicio";
            btnEliminarServicio.Size = new Size(174, 69);
            btnEliminarServicio.TabIndex = 17;
            btnEliminarServicio.Text = "Eliminar";
            btnEliminarServicio.UseVisualStyleBackColor = true;
            btnEliminarServicio.Click += btnEliminarServicio_Click;
            // 
            // txtClaveServicioEliminar
            // 
            txtClaveServicioEliminar.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtClaveServicioEliminar.Location = new Point(235, 97);
            txtClaveServicioEliminar.Name = "txtClaveServicioEliminar";
            txtClaveServicioEliminar.ReadOnly = true;
            txtClaveServicioEliminar.Size = new Size(307, 30);
            txtClaveServicioEliminar.TabIndex = 5;
            txtClaveServicioEliminar.TextAlign = HorizontalAlignment.Center;
            // 
            // label10
            // 
            label10.BackColor = Color.Silver;
            label10.BorderStyle = BorderStyle.FixedSingle;
            label10.Enabled = false;
            label10.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label10.Location = new Point(71, 96);
            label10.Name = "label10";
            label10.Size = new Size(146, 31);
            label10.TabIndex = 4;
            label10.Text = "Clave Servicio";
            label10.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label9
            // 
            label9.Font = new Font("Algerian", 28.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.Location = new Point(224, 16);
            label9.Name = "label9";
            label9.Size = new Size(618, 61);
            label9.TabIndex = 2;
            label9.Text = "Eliminar Servicio";
            label9.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // dgvEliminarServicio
            // 
            dgvEliminarServicio.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEliminarServicio.Location = new Point(51, 154);
            dgvEliminarServicio.Name = "dgvEliminarServicio";
            dgvEliminarServicio.RowHeadersWidth = 51;
            dgvEliminarServicio.Size = new Size(1005, 290);
            dgvEliminarServicio.TabIndex = 0;
            dgvEliminarServicio.CellClick += dgvEliminarServicio_CellClick;
            // 
            // tbModificar
            // 
            tbModificar.Controls.Add(txtDescripcionServicioModificar);
            tbModificar.Controls.Add(label14);
            tbModificar.Controls.Add(txtHorasEstimadasServicioModificar);
            tbModificar.Controls.Add(label6);
            tbModificar.Controls.Add(txtCostoBaseServicioModificar);
            tbModificar.Controls.Add(label7);
            tbModificar.Controls.Add(txtNombreServicioModificar);
            tbModificar.Controls.Add(label12);
            tbModificar.Controls.Add(txtClaveServicioModificar);
            tbModificar.Controls.Add(label13);
            tbModificar.Controls.Add(btnModificarServicio);
            tbModificar.Controls.Add(dgvModificarServicio);
            tbModificar.Controls.Add(label11);
            tbModificar.Location = new Point(4, 29);
            tbModificar.Name = "tbModificar";
            tbModificar.Size = new Size(1458, 668);
            tbModificar.TabIndex = 2;
            tbModificar.Text = "Modificar";
            tbModificar.UseVisualStyleBackColor = true;
            // 
            // txtDescripcionServicioModificar
            // 
            txtDescripcionServicioModificar.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtDescripcionServicioModificar.Location = new Point(915, 441);
            txtDescripcionServicioModificar.Multiline = true;
            txtDescripcionServicioModificar.Name = "txtDescripcionServicioModificar";
            txtDescripcionServicioModificar.Size = new Size(372, 146);
            txtDescripcionServicioModificar.TabIndex = 28;
            txtDescripcionServicioModificar.TextAlign = HorizontalAlignment.Center;
            // 
            // label14
            // 
            label14.BackColor = Color.Silver;
            label14.Enabled = false;
            label14.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label14.Location = new Point(860, 395);
            label14.Name = "label14";
            label14.Size = new Size(146, 31);
            label14.TabIndex = 27;
            label14.Text = "Descripcion";
            label14.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtHorasEstimadasServicioModificar
            // 
            txtHorasEstimadasServicioModificar.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtHorasEstimadasServicioModificar.Location = new Point(1024, 329);
            txtHorasEstimadasServicioModificar.Name = "txtHorasEstimadasServicioModificar";
            txtHorasEstimadasServicioModificar.Size = new Size(307, 30);
            txtHorasEstimadasServicioModificar.TabIndex = 26;
            txtHorasEstimadasServicioModificar.TextAlign = HorizontalAlignment.Center;
            // 
            // label6
            // 
            label6.BackColor = Color.Silver;
            label6.Enabled = false;
            label6.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(860, 328);
            label6.Name = "label6";
            label6.Size = new Size(146, 31);
            label6.TabIndex = 25;
            label6.Text = "Horas Estimadas";
            label6.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtCostoBaseServicioModificar
            // 
            txtCostoBaseServicioModificar.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtCostoBaseServicioModificar.Location = new Point(1024, 263);
            txtCostoBaseServicioModificar.Name = "txtCostoBaseServicioModificar";
            txtCostoBaseServicioModificar.Size = new Size(307, 30);
            txtCostoBaseServicioModificar.TabIndex = 24;
            txtCostoBaseServicioModificar.TextAlign = HorizontalAlignment.Center;
            // 
            // label7
            // 
            label7.BackColor = Color.Silver;
            label7.Enabled = false;
            label7.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(860, 262);
            label7.Name = "label7";
            label7.Size = new Size(146, 31);
            label7.TabIndex = 23;
            label7.Text = "Costo Base";
            label7.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtNombreServicioModificar
            // 
            txtNombreServicioModificar.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNombreServicioModificar.Location = new Point(1024, 197);
            txtNombreServicioModificar.Name = "txtNombreServicioModificar";
            txtNombreServicioModificar.Size = new Size(307, 30);
            txtNombreServicioModificar.TabIndex = 22;
            txtNombreServicioModificar.TextAlign = HorizontalAlignment.Center;
            // 
            // label12
            // 
            label12.BackColor = Color.Silver;
            label12.Enabled = false;
            label12.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label12.ForeColor = SystemColors.ControlText;
            label12.Location = new Point(860, 196);
            label12.Name = "label12";
            label12.Size = new Size(146, 31);
            label12.TabIndex = 21;
            label12.Text = "Nombre";
            label12.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtClaveServicioModificar
            // 
            txtClaveServicioModificar.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtClaveServicioModificar.Location = new Point(1024, 133);
            txtClaveServicioModificar.Name = "txtClaveServicioModificar";
            txtClaveServicioModificar.ReadOnly = true;
            txtClaveServicioModificar.Size = new Size(307, 30);
            txtClaveServicioModificar.TabIndex = 20;
            txtClaveServicioModificar.TextAlign = HorizontalAlignment.Center;
            // 
            // label13
            // 
            label13.BackColor = Color.Silver;
            label13.Enabled = false;
            label13.FlatStyle = FlatStyle.Flat;
            label13.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label13.ForeColor = SystemColors.ControlText;
            label13.Location = new Point(860, 132);
            label13.Name = "label13";
            label13.Size = new Size(146, 31);
            label13.TabIndex = 19;
            label13.Text = "Clave Servicio";
            label13.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnModificarServicio
            // 
            btnModificarServicio.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnModificarServicio.Location = new Point(592, 595);
            btnModificarServicio.Name = "btnModificarServicio";
            btnModificarServicio.Size = new Size(200, 69);
            btnModificarServicio.TabIndex = 18;
            btnModificarServicio.Text = "Confirmar Cambios";
            btnModificarServicio.UseVisualStyleBackColor = true;
            btnModificarServicio.Click += btnModificarServicio_Click;
            // 
            // dgvModificarServicio
            // 
            dgvModificarServicio.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvModificarServicio.Location = new Point(5, 127);
            dgvModificarServicio.Name = "dgvModificarServicio";
            dgvModificarServicio.RowHeadersWidth = 51;
            dgvModificarServicio.Size = new Size(814, 436);
            dgvModificarServicio.TabIndex = 4;
            dgvModificarServicio.CellClick += dgvModificarServicio_CellClick;
            // 
            // label11
            // 
            label11.Font = new Font("Algerian", 28.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label11.Location = new Point(355, 22);
            label11.Name = "label11";
            label11.Size = new Size(618, 61);
            label11.TabIndex = 3;
            label11.Text = "Modificar Servicio";
            label11.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(20, 20);
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // btnSalir
            // 
            btnSalir.BackColor = Color.Red;
            btnSalir.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSalir.ForeColor = Color.White;
            btnSalir.Location = new Point(21, 733);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(186, 47);
            btnSalir.TabIndex = 9;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = false;
            btnSalir.Click += btnSalir_Click;
            // 
            // CRUDservicios
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1575, 782);
            Controls.Add(btnSalir);
            Controls.Add(tabControl1);
            Name = "CRUDservicios";
            Text = "CRUDservicios";
            Load += CRUDservicios_Load;
            tabControl1.ResumeLayout(false);
            tbAgregar.ResumeLayout(false);
            tbAgregar.PerformLayout();
            tbEliminar.ResumeLayout(false);
            tbEliminar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEliminarServicio).EndInit();
            tbModificar.ResumeLayout(false);
            tbModificar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvModificarServicio).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tbAgregar;
        private Button btnAgregarServicio;
        private TextBox txtDescripcionServicioAgregar;
        private Label label8;
        private TextBox txtHorasEstimadasAgregar;
        private Label label5;
        private TextBox txtCostoBaseServicioAgregar;
        private Label label4;
        private TextBox txtNombreServicioAgregar;
        private Label label3;
        private TextBox txtClaveServicioAgregar;
        private Label label2;
        private Label label1;
        private TabPage tbEliminar;
        private Button btnEliminarServicio;
        private TextBox txtClaveServicioEliminar;
        private Label label10;
        private Label label9;
        private DataGridView dgvEliminarServicio;
        private TabPage tbModificar;
        private Button btnModificarServicio;
        private DataGridView dgvModificarServicio;
        private Label label11;
        private ContextMenuStrip contextMenuStrip1;
        private TextBox txtHorasEstimadasServicioModificar;
        private Label label6;
        private TextBox txtCostoBaseServicioModificar;
        private Label label7;
        private TextBox txtNombreServicioModificar;
        private Label label12;
        private TextBox txtClaveServicioModificar;
        private Label label13;
        private TextBox txtDescripcionServicioModificar;
        private Label label14;
        private Button btnSalir;
    }
}