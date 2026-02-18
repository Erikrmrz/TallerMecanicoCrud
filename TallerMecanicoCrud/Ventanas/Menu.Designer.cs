namespace TallerMecanicoCrud
{
    partial class Menu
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
            label1 = new Label();
            btnCrudRefacciones = new Button();
            btnCrudServicios = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.BackColor = Color.Silver;
            label1.Font = new Font("Algerian", 28.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(71, 38);
            label1.Name = "label1";
            label1.Size = new Size(618, 61);
            label1.TabIndex = 1;
            label1.Text = "Menu";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnCrudRefacciones
            // 
            btnCrudRefacciones.BackColor = Color.Silver;
            btnCrudRefacciones.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCrudRefacciones.Location = new Point(71, 175);
            btnCrudRefacciones.Name = "btnCrudRefacciones";
            btnCrudRefacciones.Size = new Size(267, 50);
            btnCrudRefacciones.TabIndex = 2;
            btnCrudRefacciones.Text = "CRUD Refacciones";
            btnCrudRefacciones.UseVisualStyleBackColor = false;
            btnCrudRefacciones.Click += btnCrudRefacciones_Click;
            // 
            // btnCrudServicios
            // 
            btnCrudServicios.BackColor = Color.Silver;
            btnCrudServicios.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCrudServicios.Location = new Point(422, 175);
            btnCrudServicios.Name = "btnCrudServicios";
            btnCrudServicios.Size = new Size(267, 50);
            btnCrudServicios.TabIndex = 3;
            btnCrudServicios.Text = "CRUD Servicios";
            btnCrudServicios.UseVisualStyleBackColor = false;
            btnCrudServicios.Click += btnCrudServicios_Click;
            // 
            // Menu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(766, 419);
            Controls.Add(btnCrudServicios);
            Controls.Add(btnCrudRefacciones);
            Controls.Add(label1);
            Name = "Menu";
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private Button btnCrudRefacciones;
        private Button btnCrudServicios;
    }
}