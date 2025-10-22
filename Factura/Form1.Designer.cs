namespace Factura
{
    partial class FacturadorISTLC
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            txtCedula = new TextBox();
            txtNombres = new TextBox();
            txtDireccion = new TextBox();
            txtTelefono = new TextBox();
            txtMail = new TextBox();
            btnGrabarCliente = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Location = new Point(45, 39);
            label1.Name = "label1";
            label1.Size = new Size(100, 23);
            label1.TabIndex = 0;
            label1.Text = "Cedula:";
            label1.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label2
            // 
            label2.Location = new Point(45, 72);
            label2.Name = "label2";
            label2.Size = new Size(100, 23);
            label2.TabIndex = 1;
            label2.Text = "Nombres:";
            label2.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label3
            // 
            label3.Location = new Point(45, 111);
            label3.Name = "label3";
            label3.Size = new Size(100, 23);
            label3.TabIndex = 2;
            label3.Text = "Dirección:";
            label3.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label4
            // 
            label4.Location = new Point(45, 151);
            label4.Name = "label4";
            label4.Size = new Size(100, 23);
            label4.TabIndex = 3;
            label4.Text = "Teléfono:";
            label4.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label5
            // 
            label5.Location = new Point(45, 193);
            label5.Name = "label5";
            label5.Size = new Size(100, 23);
            label5.TabIndex = 4;
            label5.Text = "Mail:";
            label5.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtCedula
            // 
            txtCedula.Location = new Point(151, 39);
            txtCedula.MaxLength = 10;
            txtCedula.Name = "txtCedula";
            txtCedula.Size = new Size(100, 23);
            txtCedula.TabIndex = 0;
            // 
            // txtNombres
            // 
            txtNombres.Location = new Point(151, 72);
            txtNombres.Name = "txtNombres";
            txtNombres.Size = new Size(397, 23);
            txtNombres.TabIndex = 1;
            // 
            // txtDireccion
            // 
            txtDireccion.Location = new Point(151, 112);
            txtDireccion.Name = "txtDireccion";
            txtDireccion.Size = new Size(397, 23);
            txtDireccion.TabIndex = 2;
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(151, 151);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(100, 23);
            txtTelefono.TabIndex = 3;
            // 
            // txtMail
            // 
            txtMail.Location = new Point(151, 194);
            txtMail.Name = "txtMail";
            txtMail.Size = new Size(397, 23);
            txtMail.TabIndex = 4;
            // 
            // btnGrabarCliente
            // 
            btnGrabarCliente.Location = new Point(250, 248);
            btnGrabarCliente.Name = "btnGrabarCliente";
            btnGrabarCliente.Size = new Size(119, 30);
            btnGrabarCliente.TabIndex = 5;
            btnGrabarCliente.Text = "Grabar Cliente";
            btnGrabarCliente.UseVisualStyleBackColor = true;
            btnGrabarCliente.Click += btnGrabarCliente_Click;
            // 
            // FacturadorISTLC
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(583, 342);
            Controls.Add(btnGrabarCliente);
            Controls.Add(txtMail);
            Controls.Add(txtTelefono);
            Controls.Add(txtDireccion);
            Controls.Add(txtNombres);
            Controls.Add(txtCedula);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FacturadorISTLC";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Facturador ISTLC";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txtCedula;
        private TextBox txtNombres;
        private TextBox txtDireccion;
        private TextBox txtTelefono;
        private TextBox txtMail;
        private Button btnGrabarCliente;
    }
}
