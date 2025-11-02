namespace PryRoldanBoletosFerroviarios
{
    partial class frmBoletoFerroviarios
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmBoletoFerroviarios));
            lblTitulo = new Label();
            lblKm = new Label();
            mtbKm = new MaskedTextBox();
            lblDias = new Label();
            mtbDias = new MaskedTextBox();
            btnCancelar = new Button();
            btnAceptar = new Button();
            lblResultados = new Label();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Verdana", 12F);
            lblTitulo.Location = new Point(45, 31);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(213, 25);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Compra De Pasajes ";
            // 
            // lblKm
            // 
            lblKm.AutoSize = true;
            lblKm.Font = new Font("Verdana", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblKm.Location = new Point(15, 101);
            lblKm.Name = "lblKm";
            lblKm.Size = new Size(133, 20);
            lblKm.TabIndex = 1;
            lblKm.Text = "Distancia(Km)";
            // 
            // mtbKm
            // 
            mtbKm.Location = new Point(177, 101);
            mtbKm.Mask = "999";
            mtbKm.Name = "mtbKm";
            mtbKm.Size = new Size(125, 27);
            mtbKm.TabIndex = 2;
            // 
            // lblDias
            // 
            lblDias.AutoSize = true;
            lblDias.Font = new Font("Verdana", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDias.Location = new Point(15, 146);
            lblDias.Name = "lblDias";
            lblDias.Size = new Size(156, 20);
            lblDias.TabIndex = 3;
            lblDias.Text = "Días de estancia ";
            // 
            // mtbDias
            // 
            mtbDias.Location = new Point(177, 146);
            mtbDias.Mask = "99 ";
            mtbDias.Name = "mtbDias";
            mtbDias.Size = new Size(125, 27);
            mtbDias.TabIndex = 4;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(154, 220);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(94, 29);
            btnCancelar.TabIndex = 5;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // btnAceptar
            // 
            btnAceptar.Location = new Point(254, 220);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(94, 29);
            btnAceptar.TabIndex = 6;
            btnAceptar.Text = "Aceptar";
            btnAceptar.UseVisualStyleBackColor = true;
            btnAceptar.Click += btnAceptar_Click;
            // 
            // lblResultados
            // 
            lblResultados.AutoSize = true;
            lblResultados.Location = new Point(15, 291);
            lblResultados.Name = "lblResultados";
            lblResultados.Size = new Size(0, 20);
            lblResultados.TabIndex = 7;
            // 
            // frmBoletoFerroviarios
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(410, 373);
            Controls.Add(lblResultados);
            Controls.Add(btnAceptar);
            Controls.Add(btnCancelar);
            Controls.Add(mtbDias);
            Controls.Add(lblDias);
            Controls.Add(mtbKm);
            Controls.Add(lblKm);
            Controls.Add(lblTitulo);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "frmBoletoFerroviarios";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Compra De Pasajes";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private Label lblKm;
        private MaskedTextBox mtbKm;
        private Label lblDias;
        private MaskedTextBox mtbDias;
        private Button btnCancelar;
        private Button btnAceptar;
        private Label lblResultados;
    }
}
