namespace ConversorTemperatura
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
            label1 = new Label();
            txtTemperatura = new TextBox();
            groupBox1 = new GroupBox();
            rbKelvinOrigen = new RadioButton();
            rbFarhrenheitOrigen = new RadioButton();
            rbCelsiusOrigen = new RadioButton();
            groupBox2 = new GroupBox();
            rbKelvinDestino = new RadioButton();
            rbFahrenheitDestino = new RadioButton();
            rbCelciusDestino = new RadioButton();
            btnConvertir = new Button();
            lblResultado = new Label();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(108, 103);
            label1.Name = "label1";
            label1.Size = new Size(119, 15);
            label1.TabIndex = 0;
            label1.Text = "Ingresar Temperatura";
            // 
            // txtTemperatura
            // 
            txtTemperatura.ForeColor = Color.Black;
            txtTemperatura.Location = new Point(249, 103);
            txtTemperatura.Name = "txtTemperatura";
            txtTemperatura.Size = new Size(176, 23);
            txtTemperatura.TabIndex = 1;
            txtTemperatura.Text = "Ingrese temperatura aquí";
            txtTemperatura.TextAlign = HorizontalAlignment.Center;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(rbKelvinOrigen);
            groupBox1.Controls.Add(rbFarhrenheitOrigen);
            groupBox1.Controls.Add(rbCelsiusOrigen);
            groupBox1.Location = new Point(27, 171);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(309, 181);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "\"Unidad Origen\"";
            // 
            // rbKelvinOrigen
            // 
            rbKelvinOrigen.AutoSize = true;
            rbKelvinOrigen.Location = new Point(21, 122);
            rbKelvinOrigen.Name = "rbKelvinOrigen";
            rbKelvinOrigen.Size = new Size(57, 19);
            rbKelvinOrigen.TabIndex = 2;
            rbKelvinOrigen.TabStop = true;
            rbKelvinOrigen.Text = "Kelvin";
            rbKelvinOrigen.UseVisualStyleBackColor = true;
            // 
            // rbFarhrenheitOrigen
            // 
            rbFarhrenheitOrigen.AutoSize = true;
            rbFarhrenheitOrigen.Location = new Point(21, 80);
            rbFarhrenheitOrigen.Name = "rbFarhrenheitOrigen";
            rbFarhrenheitOrigen.Size = new Size(81, 19);
            rbFarhrenheitOrigen.TabIndex = 1;
            rbFarhrenheitOrigen.TabStop = true;
            rbFarhrenheitOrigen.Text = "Fahrenheit";
            rbFarhrenheitOrigen.UseVisualStyleBackColor = true;
            // 
            // rbCelsiusOrigen
            // 
            rbCelsiusOrigen.AutoSize = true;
            rbCelsiusOrigen.Location = new Point(21, 39);
            rbCelsiusOrigen.Name = "rbCelsiusOrigen";
            rbCelsiusOrigen.Size = new Size(63, 19);
            rbCelsiusOrigen.TabIndex = 0;
            rbCelsiusOrigen.TabStop = true;
            rbCelsiusOrigen.Text = "Celcius";
            rbCelsiusOrigen.UseVisualStyleBackColor = true;
            rbCelsiusOrigen.CheckedChanged += rbCelsiusOrigen_CheckedChanged;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(rbKelvinDestino);
            groupBox2.Controls.Add(rbFahrenheitDestino);
            groupBox2.Controls.Add(rbCelciusDestino);
            groupBox2.Location = new Point(504, 171);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(253, 181);
            groupBox2.TabIndex = 3;
            groupBox2.TabStop = false;
            groupBox2.Text = "\"Unidad Destino\"";
            // 
            // rbKelvinDestino
            // 
            rbKelvinDestino.AutoSize = true;
            rbKelvinDestino.Location = new Point(17, 122);
            rbKelvinDestino.Name = "rbKelvinDestino";
            rbKelvinDestino.Size = new Size(57, 19);
            rbKelvinDestino.TabIndex = 5;
            rbKelvinDestino.TabStop = true;
            rbKelvinDestino.Text = "Kelvin";
            rbKelvinDestino.UseVisualStyleBackColor = true;
            // 
            // rbFahrenheitDestino
            // 
            rbFahrenheitDestino.AutoSize = true;
            rbFahrenheitDestino.Location = new Point(17, 80);
            rbFahrenheitDestino.Name = "rbFahrenheitDestino";
            rbFahrenheitDestino.Size = new Size(81, 19);
            rbFahrenheitDestino.TabIndex = 4;
            rbFahrenheitDestino.TabStop = true;
            rbFahrenheitDestino.Text = "Fahrenheit";
            rbFahrenheitDestino.UseVisualStyleBackColor = true;
            // 
            // rbCelciusDestino
            // 
            rbCelciusDestino.AutoSize = true;
            rbCelciusDestino.Location = new Point(17, 39);
            rbCelciusDestino.Name = "rbCelciusDestino";
            rbCelciusDestino.Size = new Size(63, 19);
            rbCelciusDestino.TabIndex = 3;
            rbCelciusDestino.TabStop = true;
            rbCelciusDestino.Text = "Celcius";
            rbCelciusDestino.UseVisualStyleBackColor = true;
            // 
            // btnConvertir
            // 
            btnConvertir.Location = new Point(407, 383);
            btnConvertir.Name = "btnConvertir";
            btnConvertir.Size = new Size(75, 23);
            btnConvertir.TabIndex = 4;
            btnConvertir.Text = "Convertir";
            btnConvertir.UseVisualStyleBackColor = true;
            btnConvertir.Click += btnConvertir_Click;
            // 
            // lblResultado
            // 
            lblResultado.AutoSize = true;
            lblResultado.Location = new Point(515, 386);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(62, 15);
            lblResultado.TabIndex = 5;
            lblResultado.Text = "Resultado:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblResultado);
            Controls.Add(btnConvertir);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(txtTemperatura);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtTemperatura;
        private GroupBox groupBox1;
        private RadioButton rbCelciusDestino;
        private RadioButton rbKelvinOrigen;
        private RadioButton rbFarhrenheitOrigen;
        private RadioButton rbCelsiusOrigen;
        private GroupBox groupBox2;
        private RadioButton rbKelvinDestino;
        private RadioButton rbFahrenheitDestino;
        private Button btnConvertir;
        private Label lblResultado;
    }
}
