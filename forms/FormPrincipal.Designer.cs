namespace PED_PROYECTO_CATEDRA_GA181200.forms
{
    partial class FormPrincipal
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
            splitContainer1 = new SplitContainer();
            menuStrip1 = new MenuStrip();
            toolStripMenuItem1 = new ToolStripMenuItem();
            toolStripMenuItem2 = new ToolStripMenuItem();
            crearNuevoUsuarioToolStripMenuItem = new ToolStripMenuItem();
            editarInformacionUsuarioToolStripMenuItem = new ToolStripMenuItem();
            consultarInformacionUsarioToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem3 = new ToolStripMenuItem();
            consultaDeEstadoDeCuentaToolStripMenuItem = new ToolStripMenuItem();
            consultaDeEstadoDePedidoToolStripMenuItem = new ToolStripMenuItem();
            consultaDeNuevosRegistrosToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem4 = new ToolStripMenuItem();
            informacionDeReportesToolStripMenuItem = new ToolStripMenuItem();
            generarReporteToolStripMenuItem = new ToolStripMenuItem();
            panel1 = new Panel();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 0);
            splitContainer1.Margin = new Padding(2);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(label1);
            splitContainer1.Panel1.Controls.Add(menuStrip1);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(panel1);
            splitContainer1.Size = new Size(962, 424);
            splitContainer1.SplitterDistance = 221;
            splitContainer1.SplitterWidth = 3;
            splitContainer1.TabIndex = 0;
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(24, 24);
            menuStrip1.Items.AddRange(new ToolStripItem[] { toolStripMenuItem1 });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(4, 1, 0, 1);
            menuStrip1.Size = new Size(221, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // toolStripMenuItem1
            // 
            toolStripMenuItem1.DropDownItems.AddRange(new ToolStripItem[] { toolStripMenuItem2, toolStripMenuItem3, toolStripMenuItem4 });
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            toolStripMenuItem1.Size = new Size(67, 22);
            toolStripMenuItem1.Text = "Acciones";
            toolStripMenuItem1.Click += toolStripMenuItem1_Click;
            // 
            // toolStripMenuItem2
            // 
            toolStripMenuItem2.DropDownItems.AddRange(new ToolStripItem[] { crearNuevoUsuarioToolStripMenuItem, editarInformacionUsuarioToolStripMenuItem, consultarInformacionUsarioToolStripMenuItem });
            toolStripMenuItem2.Name = "toolStripMenuItem2";
            toolStripMenuItem2.Size = new Size(180, 22);
            toolStripMenuItem2.Text = "Usuario";
            // 
            // crearNuevoUsuarioToolStripMenuItem
            // 
            crearNuevoUsuarioToolStripMenuItem.Name = "crearNuevoUsuarioToolStripMenuItem";
            crearNuevoUsuarioToolStripMenuItem.Size = new Size(228, 22);
            crearNuevoUsuarioToolStripMenuItem.Text = "Crear nuevo usuario";
            crearNuevoUsuarioToolStripMenuItem.Click += crearNuevoUsuarioToolStripMenuItem_Click;
            // 
            // editarInformacionUsuarioToolStripMenuItem
            // 
            editarInformacionUsuarioToolStripMenuItem.Name = "editarInformacionUsuarioToolStripMenuItem";
            editarInformacionUsuarioToolStripMenuItem.Size = new Size(228, 22);
            editarInformacionUsuarioToolStripMenuItem.Text = "Editar informacion usuario";
            editarInformacionUsuarioToolStripMenuItem.Click += editarInformacionUsuarioToolStripMenuItem_Click;
            // 
            // consultarInformacionUsarioToolStripMenuItem
            // 
            consultarInformacionUsarioToolStripMenuItem.Name = "consultarInformacionUsarioToolStripMenuItem";
            consultarInformacionUsarioToolStripMenuItem.Size = new Size(228, 22);
            consultarInformacionUsarioToolStripMenuItem.Text = "Consultar informacion usario";
            consultarInformacionUsarioToolStripMenuItem.Click += consultarInformacionUsarioToolStripMenuItem_Click;
            // 
            // toolStripMenuItem3
            // 
            toolStripMenuItem3.DropDownItems.AddRange(new ToolStripItem[] { consultaDeEstadoDeCuentaToolStripMenuItem, consultaDeEstadoDePedidoToolStripMenuItem, consultaDeNuevosRegistrosToolStripMenuItem });
            toolStripMenuItem3.Name = "toolStripMenuItem3";
            toolStripMenuItem3.Size = new Size(180, 22);
            toolStripMenuItem3.Text = "Consultas";
            // 
            // consultaDeEstadoDeCuentaToolStripMenuItem
            // 
            consultaDeEstadoDeCuentaToolStripMenuItem.Name = "consultaDeEstadoDeCuentaToolStripMenuItem";
            consultaDeEstadoDeCuentaToolStripMenuItem.Size = new Size(231, 22);
            consultaDeEstadoDeCuentaToolStripMenuItem.Text = "Consulta de estado de cuenta";
            // 
            // consultaDeEstadoDePedidoToolStripMenuItem
            // 
            consultaDeEstadoDePedidoToolStripMenuItem.Name = "consultaDeEstadoDePedidoToolStripMenuItem";
            consultaDeEstadoDePedidoToolStripMenuItem.Size = new Size(231, 22);
            consultaDeEstadoDePedidoToolStripMenuItem.Text = "Consulta de estado de pedido";
            // 
            // consultaDeNuevosRegistrosToolStripMenuItem
            // 
            consultaDeNuevosRegistrosToolStripMenuItem.Name = "consultaDeNuevosRegistrosToolStripMenuItem";
            consultaDeNuevosRegistrosToolStripMenuItem.Size = new Size(231, 22);
            consultaDeNuevosRegistrosToolStripMenuItem.Text = "Consulta de nuevos registros";
            // 
            // toolStripMenuItem4
            // 
            toolStripMenuItem4.DropDownItems.AddRange(new ToolStripItem[] { informacionDeReportesToolStripMenuItem, generarReporteToolStripMenuItem });
            toolStripMenuItem4.Name = "toolStripMenuItem4";
            toolStripMenuItem4.Size = new Size(180, 22);
            toolStripMenuItem4.Text = "Reportes";
            toolStripMenuItem4.Click += toolStripMenuItem4_Click;
            // 
            // informacionDeReportesToolStripMenuItem
            // 
            informacionDeReportesToolStripMenuItem.Name = "informacionDeReportesToolStripMenuItem";
            informacionDeReportesToolStripMenuItem.Size = new Size(204, 22);
            informacionDeReportesToolStripMenuItem.Text = "Informacion de Reportes";
            // 
            // generarReporteToolStripMenuItem
            // 
            generarReporteToolStripMenuItem.Name = "generarReporteToolStripMenuItem";
            generarReporteToolStripMenuItem.Size = new Size(204, 22);
            generarReporteToolStripMenuItem.Text = "Generar Reporte";
            // 
            // panel1
            // 
            panel1.Location = new Point(-1, 0);
            panel1.Margin = new Padding(2);
            panel1.Name = "panel1";
            panel1.Size = new Size(739, 424);
            panel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(21, 385);
            label1.Name = "label1";
            label1.Size = new Size(168, 15);
            label1.TabIndex = 1;
            label1.Text = "Sistema de control de usuarios";
            // 
            // FormPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(962, 424);
            Controls.Add(splitContainer1);
            MainMenuStrip = menuStrip1;
            Margin = new Padding(2);
            Name = "FormPrincipal";
            Text = "Sistema de registro de usuarios";
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel1.PerformLayout();
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private SplitContainer splitContainer1;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem toolStripMenuItem1;
        private ToolStripMenuItem toolStripMenuItem2;
        private ToolStripMenuItem toolStripMenuItem3;
        private ToolStripMenuItem toolStripMenuItem4;
        private ToolStripMenuItem crearNuevoUsuarioToolStripMenuItem;
        private ToolStripMenuItem editarInformacionUsuarioToolStripMenuItem;
        private ToolStripMenuItem consultarInformacionUsarioToolStripMenuItem;
        private ToolStripMenuItem consultaDeEstadoDeCuentaToolStripMenuItem;
        private ToolStripMenuItem consultaDeEstadoDePedidoToolStripMenuItem;
        private ToolStripMenuItem consultaDeNuevosRegistrosToolStripMenuItem;
        private ToolStripMenuItem informacionDeReportesToolStripMenuItem;
        private ToolStripMenuItem generarReporteToolStripMenuItem;
        private Panel panel1;
        private Label label1;
    }
}