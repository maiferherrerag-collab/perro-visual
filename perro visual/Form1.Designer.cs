namespace perro_visual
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
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.trackServo0 = new System.Windows.Forms.TrackBar();
            this.trackServo1 = new System.Windows.Forms.TrackBar();
            this.trackServo2 = new System.Windows.Forms.TrackBar();
            this.trackServo3 = new System.Windows.Forms.TrackBar();
            this.trackServo4 = new System.Windows.Forms.TrackBar();
            this.trackServo5 = new System.Windows.Forms.TrackBar();
            this.trackBar7 = new System.Windows.Forms.TrackBar();
            this.trackBar8 = new System.Windows.Forms.TrackBar();
            this.trackBar9 = new System.Windows.Forms.TrackBar();
            this.trackBar10 = new System.Windows.Forms.TrackBar();
            this.trackBar11 = new System.Windows.Forms.TrackBar();
            this.trackBar12 = new System.Windows.Forms.TrackBar();
            ((System.ComponentModel.ISupportInitialize)(this.trackServo0)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackServo1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackServo2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackServo3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackServo4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackServo5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar7)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar8)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar9)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar10)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar11)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar12)).BeginInit();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(12, 251);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(150, 23);
            this.button1.TabIndex = 0;
            this.button1.Text = "cconectar";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(12, 309);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(150, 23);
            this.button2.TabIndex = 1;
            this.button2.Text = "centar todos";
            this.button2.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(12, 280);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(150, 23);
            this.button3.TabIndex = 2;
            this.button3.Text = "guardar config";
            this.button3.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(49, 345);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(90, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "texto: direccion ip";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(145, 338);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(100, 20);
            this.textBox1.TabIndex = 4;
            this.textBox1.Text = "192.168.1.59";
            this.textBox1.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(49, 382);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(113, 13);
            this.label2.TabIndex = 5;
            this.label2.Text = "estado: desconectado";
            // 
            // trackServo0
            // 
            this.trackServo0.Location = new System.Drawing.Point(292, 12);
            this.trackServo0.Maximum = 180;
            this.trackServo0.Name = "trackServo0";
            this.trackServo0.Size = new System.Drawing.Size(197, 45);
            this.trackServo0.TabIndex = 6;
            this.trackServo0.TickFrequency = 30;
            this.trackServo0.Value = 90;
            // 
            // trackServo1
            // 
            this.trackServo1.Location = new System.Drawing.Point(292, 47);
            this.trackServo1.Maximum = 180;
            this.trackServo1.Name = "trackServo1";
            this.trackServo1.Size = new System.Drawing.Size(197, 45);
            this.trackServo1.TabIndex = 7;
            this.trackServo1.TickFrequency = 30;
            this.trackServo1.Value = 90;
            // 
            // trackServo2
            // 
            this.trackServo2.Location = new System.Drawing.Point(292, 81);
            this.trackServo2.Maximum = 180;
            this.trackServo2.Name = "trackServo2";
            this.trackServo2.Size = new System.Drawing.Size(197, 45);
            this.trackServo2.TabIndex = 8;
            this.trackServo2.Value = 90;
            // 
            // trackServo3
            // 
            this.trackServo3.Location = new System.Drawing.Point(558, 12);
            this.trackServo3.Maximum = 180;
            this.trackServo3.Name = "trackServo3";
            this.trackServo3.Size = new System.Drawing.Size(197, 45);
            this.trackServo3.TabIndex = 9;
            this.trackServo3.TickFrequency = 30;
            this.trackServo3.Value = 90;
            // 
            // trackServo4
            // 
            this.trackServo4.Location = new System.Drawing.Point(558, 47);
            this.trackServo4.Maximum = 180;
            this.trackServo4.Name = "trackServo4";
            this.trackServo4.Size = new System.Drawing.Size(197, 45);
            this.trackServo4.TabIndex = 10;
            this.trackServo4.TickFrequency = 30;
            this.trackServo4.Value = 90;
            // 
            // trackServo5
            // 
            this.trackServo5.Location = new System.Drawing.Point(558, 81);
            this.trackServo5.Maximum = 180;
            this.trackServo5.Name = "trackServo5";
            this.trackServo5.Size = new System.Drawing.Size(197, 45);
            this.trackServo5.TabIndex = 11;
            this.trackServo5.TickFrequency = 30;
            this.trackServo5.Value = 90;
            // 
            // trackBar7
            // 
            this.trackBar7.Location = new System.Drawing.Point(292, 191);
            this.trackBar7.Name = "trackBar7";
            this.trackBar7.Size = new System.Drawing.Size(197, 45);
            this.trackBar7.TabIndex = 12;
            // 
            // trackBar8
            // 
            this.trackBar8.Location = new System.Drawing.Point(292, 223);
            this.trackBar8.Name = "trackBar8";
            this.trackBar8.Size = new System.Drawing.Size(197, 45);
            this.trackBar8.TabIndex = 13;
            // 
            // trackBar9
            // 
            this.trackBar9.Location = new System.Drawing.Point(292, 258);
            this.trackBar9.Name = "trackBar9";
            this.trackBar9.Size = new System.Drawing.Size(197, 45);
            this.trackBar9.TabIndex = 14;
            // 
            // trackBar10
            // 
            this.trackBar10.Location = new System.Drawing.Point(558, 191);
            this.trackBar10.Name = "trackBar10";
            this.trackBar10.Size = new System.Drawing.Size(197, 45);
            this.trackBar10.TabIndex = 15;
            // 
            // trackBar11
            // 
            this.trackBar11.Location = new System.Drawing.Point(558, 228);
            this.trackBar11.Name = "trackBar11";
            this.trackBar11.Size = new System.Drawing.Size(197, 45);
            this.trackBar11.TabIndex = 16;
            // 
            // trackBar12
            // 
            this.trackBar12.Location = new System.Drawing.Point(558, 260);
            this.trackBar12.Name = "trackBar12";
            this.trackBar12.Size = new System.Drawing.Size(197, 45);
            this.trackBar12.TabIndex = 17;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.trackBar12);
            this.Controls.Add(this.trackBar11);
            this.Controls.Add(this.trackBar10);
            this.Controls.Add(this.trackBar9);
            this.Controls.Add(this.trackBar8);
            this.Controls.Add(this.trackBar7);
            this.Controls.Add(this.trackServo5);
            this.Controls.Add(this.trackServo4);
            this.Controls.Add(this.trackServo3);
            this.Controls.Add(this.trackServo2);
            this.Controls.Add(this.trackServo1);
            this.Controls.Add(this.trackServo0);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.trackServo0)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackServo1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackServo2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackServo3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackServo4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackServo5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar7)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar8)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar9)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar10)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar11)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar12)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TrackBar trackServo0;
        private System.Windows.Forms.TrackBar trackServo1;
        private System.Windows.Forms.TrackBar trackServo2;
        private System.Windows.Forms.TrackBar trackServo3;
        private System.Windows.Forms.TrackBar trackServo4;
        private System.Windows.Forms.TrackBar trackServo5;
        private System.Windows.Forms.TrackBar trackBar7;
        private System.Windows.Forms.TrackBar trackBar8;
        private System.Windows.Forms.TrackBar trackBar9;
        private System.Windows.Forms.TrackBar trackBar10;
        private System.Windows.Forms.TrackBar trackBar11;
        private System.Windows.Forms.TrackBar trackBar12;
    }
}

