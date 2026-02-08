namespace ProyectoAdivinanzas
{
    partial class Form2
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
            btconsulta = new Button();
            btvolver = new Button();
            txtconsulta = new TextBox();
            txtresultadoC = new TextBox();
            SuspendLayout();
            // 
            // btconsulta
            // 
            btconsulta.Location = new Point(234, 51);
            btconsulta.Name = "btconsulta";
            btconsulta.Size = new Size(150, 30);
            btconsulta.TabIndex = 0;
            btconsulta.Text = "Consulta";
            btconsulta.UseVisualStyleBackColor = true;
            btconsulta.Click += btconsulta_Click;
            // 
            // btvolver
            // 
            btvolver.Location = new Point(47, 369);
            btvolver.Name = "btvolver";
            btvolver.Size = new Size(150, 30);
            btvolver.TabIndex = 1;
            btvolver.Text = "Volver";
            btvolver.UseVisualStyleBackColor = true;
            btvolver.Click += btvolver_Click;
            // 
            // txtconsulta
            // 
            txtconsulta.Location = new Point(47, 51);
            txtconsulta.Name = "txtconsulta";
            txtconsulta.Size = new Size(150, 23);
            txtconsulta.TabIndex = 3;
            // 
            // txtresultadoC
            // 
            txtresultadoC.Enabled = false;
            txtresultadoC.Location = new Point(47, 98);
            txtresultadoC.Multiline = true;
            txtresultadoC.Name = "txtresultadoC";
            txtresultadoC.ReadOnly = true;
            txtresultadoC.Size = new Size(169, 164);
            txtresultadoC.TabIndex = 4;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(434, 411);
            Controls.Add(txtresultadoC);
            Controls.Add(txtconsulta);
            Controls.Add(btvolver);
            Controls.Add(btconsulta);
            Name = "Form2";
            Text = "Form2";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btconsulta;
        private Button btvolver;
        private Button btnuevoJ;
        private TextBox txtconsulta;
        private TextBox txtresultadoC;
    }
}