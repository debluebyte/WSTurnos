namespace EncriptaDesencripta
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtEncriptar = new System.Windows.Forms.TextBox();
            this.txtEncriptarResultado = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtDesencriptarResultado = new System.Windows.Forms.TextBox();
            this.txtDesencriptar = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.cmdEncriptar = new System.Windows.Forms.Button();
            this.cmdDesencriptar = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(23, 51);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(87, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Texto a encriptar";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(23, 41);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(104, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Texto a desencriptar";
            // 
            // txtEncriptar
            // 
            this.txtEncriptar.Location = new System.Drawing.Point(127, 44);
            this.txtEncriptar.Multiline = true;
            this.txtEncriptar.Name = "txtEncriptar";
            this.txtEncriptar.Size = new System.Drawing.Size(450, 55);
            this.txtEncriptar.TabIndex = 2;
            // 
            // txtEncriptarResultado
            // 
            this.txtEncriptarResultado.Location = new System.Drawing.Point(127, 115);
            this.txtEncriptarResultado.Multiline = true;
            this.txtEncriptarResultado.Name = "txtEncriptarResultado";
            this.txtEncriptarResultado.Size = new System.Drawing.Size(450, 55);
            this.txtEncriptarResultado.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(23, 115);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(55, 13);
            this.label3.TabIndex = 4;
            this.label3.Text = "Resultado";
            // 
            // txtDesencriptarResultado
            // 
            this.txtDesencriptarResultado.Location = new System.Drawing.Point(127, 112);
            this.txtDesencriptarResultado.Multiline = true;
            this.txtDesencriptarResultado.Name = "txtDesencriptarResultado";
            this.txtDesencriptarResultado.Size = new System.Drawing.Size(450, 55);
            this.txtDesencriptarResultado.TabIndex = 6;
            // 
            // txtDesencriptar
            // 
            this.txtDesencriptar.Location = new System.Drawing.Point(127, 41);
            this.txtDesencriptar.Multiline = true;
            this.txtDesencriptar.Name = "txtDesencriptar";
            this.txtDesencriptar.Size = new System.Drawing.Size(450, 55);
            this.txtDesencriptar.TabIndex = 5;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(66, 112);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(55, 13);
            this.label4.TabIndex = 7;
            this.label4.Text = "Resultado";
            // 
            // cmdEncriptar
            // 
            this.cmdEncriptar.Location = new System.Drawing.Point(583, 41);
            this.cmdEncriptar.Name = "cmdEncriptar";
            this.cmdEncriptar.Size = new System.Drawing.Size(75, 23);
            this.cmdEncriptar.TabIndex = 8;
            this.cmdEncriptar.Text = "Encriptar";
            this.cmdEncriptar.UseVisualStyleBackColor = true;
            this.cmdEncriptar.Click += new System.EventHandler(this.cmdEncriptar_Click);
            // 
            // cmdDesencriptar
            // 
            this.cmdDesencriptar.Location = new System.Drawing.Point(583, 41);
            this.cmdDesencriptar.Name = "cmdDesencriptar";
            this.cmdDesencriptar.Size = new System.Drawing.Size(75, 23);
            this.cmdDesencriptar.TabIndex = 9;
            this.cmdDesencriptar.Text = "Desencriptar";
            this.cmdDesencriptar.UseVisualStyleBackColor = true;
            this.cmdDesencriptar.Click += new System.EventHandler(this.cmdDesencriptar_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.cmdEncriptar);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.txtEncriptarResultado);
            this.groupBox1.Controls.Add(this.txtEncriptar);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Location = new System.Drawing.Point(18, 20);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(717, 197);
            this.groupBox1.TabIndex = 10;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Encriptar";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.cmdDesencriptar);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.txtDesencriptarResultado);
            this.groupBox2.Controls.Add(this.txtDesencriptar);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Location = new System.Drawing.Point(18, 229);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(716, 187);
            this.groupBox2.TabIndex = 11;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Desencriptar";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(759, 430);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Name = "Form1";
            this.Text = "Encripta / Desencripta";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtEncriptar;
        private System.Windows.Forms.TextBox txtEncriptarResultado;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtDesencriptarResultado;
        private System.Windows.Forms.TextBox txtDesencriptar;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button cmdEncriptar;
        private System.Windows.Forms.Button cmdDesencriptar;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
    }
}

