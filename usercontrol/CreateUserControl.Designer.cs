namespace PED_PROYECTO_CATEDRA_GA181200.usercontrol
{
    partial class CreateUserControl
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

        #region Código generado por el Diseñador de componentes

        /// <summary> 
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            groupBox1 = new GroupBox();
            label1 = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            label2 = new Label();
            textBox3 = new TextBox();
            label3 = new Label();
            groupBox2 = new GroupBox();
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            tabPage2 = new TabPage();
            textBox5 = new TextBox();
            label5 = new Label();
            textBox6 = new TextBox();
            label6 = new Label();
            textBox7 = new TextBox();
            label7 = new Label();
            textBox8 = new TextBox();
            label8 = new Label();
            textBox9 = new TextBox();
            label9 = new Label();
            label10 = new Label();
            label11 = new Label();
            label12 = new Label();
            dateTimePicker1 = new DateTimePicker();
            dateTimePicker2 = new DateTimePicker();
            label13 = new Label();
            textBox10 = new TextBox();
            textBox11 = new TextBox();
            label14 = new Label();
            label4 = new Label();
            pictureBox1 = new PictureBox();
            openFileDialog1 = new OpenFileDialog();
            pictureBox2 = new PictureBox();
            label15 = new Label();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(textBox3);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(textBox2);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(textBox1);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(3, 20);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1050, 204);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Datos de contacto.";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(18, 51);
            label1.Name = "label1";
            label1.Size = new Size(65, 25);
            label1.TabIndex = 0;
            label1.Text = "Celular";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(195, 45);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(230, 31);
            textBox1.TabIndex = 1;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(195, 137);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(233, 31);
            textBox2.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(18, 137);
            label2.Name = "label2";
            label2.Size = new Size(157, 25);
            label2.TabIndex = 2;
            label2.Text = "Correo electronico";
            // 
            // textBox3
            // 
            textBox3.Location = new Point(629, 42);
            textBox3.Multiline = true;
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(378, 64);
            textBox3.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(484, 48);
            label3.Name = "label3";
            label3.Size = new Size(85, 25);
            label3.TabIndex = 4;
            label3.Text = "Direccion";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(tabControl1);
            groupBox2.Location = new Point(3, 251);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(1050, 395);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Datos personales.";
            groupBox2.Enter += groupBox2_Enter;
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Location = new Point(8, 24);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1045, 365);
            tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(textBox11);
            tabPage1.Controls.Add(label14);
            tabPage1.Controls.Add(textBox10);
            tabPage1.Controls.Add(dateTimePicker2);
            tabPage1.Controls.Add(label13);
            tabPage1.Controls.Add(dateTimePicker1);
            tabPage1.Controls.Add(textBox9);
            tabPage1.Controls.Add(label9);
            tabPage1.Controls.Add(label10);
            tabPage1.Controls.Add(label11);
            tabPage1.Controls.Add(label12);
            tabPage1.Controls.Add(textBox5);
            tabPage1.Controls.Add(label5);
            tabPage1.Controls.Add(textBox6);
            tabPage1.Controls.Add(label6);
            tabPage1.Controls.Add(textBox7);
            tabPage1.Controls.Add(label7);
            tabPage1.Controls.Add(textBox8);
            tabPage1.Controls.Add(label8);
            tabPage1.Location = new Point(4, 34);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(1037, 327);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Datos.";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(pictureBox2);
            tabPage2.Controls.Add(label15);
            tabPage2.Controls.Add(pictureBox1);
            tabPage2.Controls.Add(label4);
            tabPage2.Location = new Point(4, 34);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(1037, 327);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Captura mediante Imagen";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // textBox5
            // 
            textBox5.Location = new Point(183, 205);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(230, 31);
            textBox5.TabIndex = 15;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(6, 211);
            label5.Name = "label5";
            label5.Size = new Size(69, 25);
            label5.TabIndex = 14;
            label5.Text = "Genero";
            // 
            // textBox6
            // 
            textBox6.Location = new Point(183, 146);
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(230, 31);
            textBox6.TabIndex = 13;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(6, 152);
            label6.Name = "label6";
            label6.Size = new Size(86, 25);
            label6.TabIndex = 12;
            label6.Text = "Apellidos";
            // 
            // textBox7
            // 
            textBox7.Location = new Point(183, 88);
            textBox7.Name = "textBox7";
            textBox7.Size = new Size(230, 31);
            textBox7.TabIndex = 11;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(6, 94);
            label7.Name = "label7";
            label7.Size = new Size(86, 25);
            label7.TabIndex = 10;
            label7.Text = "Nombres";
            // 
            // textBox8
            // 
            textBox8.Location = new Point(183, 35);
            textBox8.Name = "textBox8";
            textBox8.Size = new Size(230, 31);
            textBox8.TabIndex = 9;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(6, 41);
            label8.Name = "label8";
            label8.Size = new Size(42, 25);
            label8.TabIndex = 8;
            label8.Text = "DUI";
            // 
            // textBox9
            // 
            textBox9.Location = new Point(686, 205);
            textBox9.Name = "textBox9";
            textBox9.Size = new Size(319, 31);
            textBox9.TabIndex = 23;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(489, 211);
            label9.Name = "label9";
            label9.Size = new Size(127, 25);
            label9.TabIndex = 22;
            label9.Text = "Departamento";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(488, 104);
            label10.Name = "label10";
            label10.Size = new Size(193, 25);
            label10.TabIndex = 20;
            label10.Text = "Direccion de residencia";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(531, 41);
            label11.Name = "label11";
            label11.Size = new Size(0, 25);
            label11.TabIndex = 18;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(6, 262);
            label12.Name = "label12";
            label12.Size = new Size(174, 25);
            label12.TabIndex = 16;
            label12.Text = "Fecha de nacimiento";
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(184, 257);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(232, 31);
            dateTimePicker1.TabIndex = 24;
            // 
            // dateTimePicker2
            // 
            dateTimePicker2.Location = new Point(687, 32);
            dateTimePicker2.Name = "dateTimePicker2";
            dateTimePicker2.Size = new Size(319, 31);
            dateTimePicker2.TabIndex = 26;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(489, 38);
            label13.Name = "label13";
            label13.Size = new Size(167, 25);
            label13.TabIndex = 25;
            label13.Text = "Fecha de expiracion";
            // 
            // textBox10
            // 
            textBox10.Location = new Point(687, 101);
            textBox10.Multiline = true;
            textBox10.Name = "textBox10";
            textBox10.Size = new Size(319, 76);
            textBox10.TabIndex = 27;
            // 
            // textBox11
            // 
            textBox11.Location = new Point(686, 257);
            textBox11.Name = "textBox11";
            textBox11.Size = new Size(319, 31);
            textBox11.TabIndex = 29;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(488, 263);
            label14.Name = "label14";
            label14.Size = new Size(101, 25);
            label14.TabIndex = 28;
            label14.Text = "Codigo ZIP";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(46, 22);
            label4.Name = "label4";
            label4.Size = new Size(167, 25);
            label4.TabIndex = 0;
            label4.Text = "Imagen DUI Frontal";
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(318, 22);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(363, 119);
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // pictureBox2
            // 
            pictureBox2.Location = new Point(318, 192);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(363, 119);
            pictureBox2.TabIndex = 3;
            pictureBox2.TabStop = false;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Location = new Point(46, 192);
            label15.Name = "label15";
            label15.Size = new Size(174, 25);
            label15.TabIndex = 2;
            label15.Text = "Imagen DUI Reverso";
            // 
            // CreateUserControl
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "CreateUserControl";
            Size = new Size(1056, 706);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private TextBox textBox3;
        private Label label3;
        private TextBox textBox2;
        private Label label2;
        private TextBox textBox1;
        private Label label1;
        private GroupBox groupBox2;
        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private DateTimePicker dateTimePicker1;
        private TextBox textBox9;
        private Label label9;
        private Label label10;
        private Label label11;
        private Label label12;
        private TextBox textBox5;
        private Label label5;
        private TextBox textBox6;
        private Label label6;
        private TextBox textBox7;
        private Label label7;
        private TextBox textBox8;
        private Label label8;
        private TextBox textBox11;
        private Label label14;
        private TextBox textBox10;
        private DateTimePicker dateTimePicker2;
        private Label label13;
        private PictureBox pictureBox2;
        private Label label15;
        private PictureBox pictureBox1;
        private Label label4;
        private OpenFileDialog openFileDialog1;
    }
}
