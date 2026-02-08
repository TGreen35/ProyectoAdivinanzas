namespace ProyectoAdivinanzas
{
    partial class Form1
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
            botonAd = new Button();
            textBox1 = new TextBox();
            label1 = new Label();
            pista1 = new Label();
            pista2 = new Label();
            button1 = new Button();
            button2 = new Button();
            respuesta = new TextBox();
            total = new Button();
            textBox2 = new TextBox();
            label2 = new Label();
            SuspendLayout();
            // 
            // botonAd
            // 
            botonAd.Location = new Point(47, 235);
            botonAd.Name = "botonAd";
            botonAd.Size = new Size(156, 31);
            botonAd.TabIndex = 0;
            botonAd.Text = "Adivinar";
            botonAd.UseVisualStyleBackColor = true;
            botonAd.Click += botonad_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(47, 67);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(74, 23);
            textBox1.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(137, 9);
            label1.Name = "label1";
            label1.Size = new Size(154, 15);
            label1.TabIndex = 3;
            label1.Text = "Adivina el numero (1 al 100)";
            label1.Click += label1_Click;
            // 
            // pista1
            // 
            pista1.AutoSize = true;
            pista1.Location = new Point(47, 101);
            pista1.Name = "pista1";
            pista1.Size = new Size(41, 15);
            pista1.TabIndex = 4;
            pista1.Text = "Pista 1";
            pista1.Click += pista1_Click;
            // 
            // pista2
            // 
            pista2.AutoSize = true;
            pista2.Location = new Point(47, 159);
            pista2.Name = "pista2";
            pista2.Size = new Size(41, 15);
            pista2.TabIndex = 5;
            pista2.Text = "Pista 2";
            // 
            // button1
            // 
            button1.Location = new Point(47, 119);
            button1.Name = "button1";
            button1.Size = new Size(74, 28);
            button1.TabIndex = 6;
            button1.Text = "Pista 1";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(47, 177);
            button2.Name = "button2";
            button2.Size = new Size(74, 23);
            button2.TabIndex = 7;
            button2.Text = "Pista 2";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // respuesta
            // 
            respuesta.Enabled = false;
            respuesta.Location = new Point(47, 206);
            respuesta.Name = "respuesta";
            respuesta.Size = new Size(319, 23);
            respuesta.TabIndex = 8;
            // 
            // total
            // 
            total.Location = new Point(47, 309);
            total.Name = "total";
            total.Size = new Size(156, 25);
            total.TabIndex = 9;
            total.Text = "Total";
            total.UseVisualStyleBackColor = true;
            total.Click += total_Click;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(234, 309);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(132, 23);
            textBox2.TabIndex = 10;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(47, 291);
            label2.Name = "label2";
            label2.Size = new Size(252, 15);
            label2.TabIndex = 11;
            label2.Text = "Sumatoria del intervalo de la pista 1 y la pista 2";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(434, 461);
            Controls.Add(label2);
            Controls.Add(textBox2);
            Controls.Add(total);
            Controls.Add(respuesta);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(pista2);
            Controls.Add(pista1);
            Controls.Add(label1);
            Controls.Add(textBox1);
            Controls.Add(botonAd);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button botonAd;
        private TextBox textBox1;
        private Label label1;
        private Label pista1;
        private Label pista2;
        private Button button1;
        private Button button2;
        private TextBox respuesta;
        private Button total;
        private TextBox textBox2;
        private Label label2;
    }
}
