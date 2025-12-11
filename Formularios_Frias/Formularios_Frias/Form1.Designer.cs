namespace Formularios_Frias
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
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.formulariosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.algoritmoDDAToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.algoritmoBresenhamToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.algoritmoPuntoMedioToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.algoritmosDeRellenoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.floodAndFillToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.scanlineToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.boundaryFillToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.algoritmosDeRecorteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cohenSutherlandToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sutherlandHodgmanToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.curvasParametricasToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.brezierToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.splinesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.SystemColors.HotTrack;
            this.menuStrip1.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.formulariosToolStripMenuItem,
            this.algoritmosDeRellenoToolStripMenuItem,
            this.algoritmosDeRecorteToolStripMenuItem,
            this.curvasParametricasToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1263, 36);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // formulariosToolStripMenuItem
            // 
            this.formulariosToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.algoritmoDDAToolStripMenuItem,
            this.algoritmoBresenhamToolStripMenuItem,
            this.algoritmoPuntoMedioToolStripMenuItem});
            this.formulariosToolStripMenuItem.Name = "formulariosToolStripMenuItem";
            this.formulariosToolStripMenuItem.Size = new System.Drawing.Size(122, 29);
            this.formulariosToolStripMenuItem.Text = "Formularios";
            // 
            // algoritmoDDAToolStripMenuItem
            // 
            this.algoritmoDDAToolStripMenuItem.Name = "algoritmoDDAToolStripMenuItem";
            this.algoritmoDDAToolStripMenuItem.Size = new System.Drawing.Size(303, 34);
            this.algoritmoDDAToolStripMenuItem.Text = "Algoritmo DDA";
            this.algoritmoDDAToolStripMenuItem.Click += new System.EventHandler(this.algoritmoDDAToolStripMenuItem_Click);
            // 
            // algoritmoBresenhamToolStripMenuItem
            // 
            this.algoritmoBresenhamToolStripMenuItem.Name = "algoritmoBresenhamToolStripMenuItem";
            this.algoritmoBresenhamToolStripMenuItem.Size = new System.Drawing.Size(303, 34);
            this.algoritmoBresenhamToolStripMenuItem.Text = "Algoritmo Bresenham";
            this.algoritmoBresenhamToolStripMenuItem.Click += new System.EventHandler(this.algoritmoBresenhamToolStripMenuItem_Click);
            // 
            // algoritmoPuntoMedioToolStripMenuItem
            // 
            this.algoritmoPuntoMedioToolStripMenuItem.Name = "algoritmoPuntoMedioToolStripMenuItem";
            this.algoritmoPuntoMedioToolStripMenuItem.Size = new System.Drawing.Size(303, 34);
            this.algoritmoPuntoMedioToolStripMenuItem.Text = "Algoritmo Punto Medio";
            this.algoritmoPuntoMedioToolStripMenuItem.Click += new System.EventHandler(this.algoritmoPuntoMedioToolStripMenuItem_Click);
            // 
            // algoritmosDeRellenoToolStripMenuItem
            // 
            this.algoritmosDeRellenoToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.floodAndFillToolStripMenuItem,
            this.scanlineToolStripMenuItem,
            this.boundaryFillToolStripMenuItem});
            this.algoritmosDeRellenoToolStripMenuItem.Name = "algoritmosDeRellenoToolStripMenuItem";
            this.algoritmosDeRellenoToolStripMenuItem.Size = new System.Drawing.Size(200, 29);
            this.algoritmosDeRellenoToolStripMenuItem.Text = "Algoritmos de relleno";
            // 
            // floodAndFillToolStripMenuItem
            // 
            this.floodAndFillToolStripMenuItem.Name = "floodAndFillToolStripMenuItem";
            this.floodAndFillToolStripMenuItem.Size = new System.Drawing.Size(270, 34);
            this.floodAndFillToolStripMenuItem.Text = "Flood and Fill";
            this.floodAndFillToolStripMenuItem.Click += new System.EventHandler(this.floodAndFillToolStripMenuItem_Click);
            // 
            // scanlineToolStripMenuItem
            // 
            this.scanlineToolStripMenuItem.Name = "scanlineToolStripMenuItem";
            this.scanlineToolStripMenuItem.Size = new System.Drawing.Size(270, 34);
            this.scanlineToolStripMenuItem.Text = "Scanline";
            this.scanlineToolStripMenuItem.Click += new System.EventHandler(this.scanlineToolStripMenuItem_Click);
            // 
            // boundaryFillToolStripMenuItem
            // 
            this.boundaryFillToolStripMenuItem.Name = "boundaryFillToolStripMenuItem";
            this.boundaryFillToolStripMenuItem.Size = new System.Drawing.Size(270, 34);
            this.boundaryFillToolStripMenuItem.Text = "Boundary Fill";
            this.boundaryFillToolStripMenuItem.Click += new System.EventHandler(this.boundaryFillToolStripMenuItem_Click);
            // 
            // algoritmosDeRecorteToolStripMenuItem
            // 
            this.algoritmosDeRecorteToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.cohenSutherlandToolStripMenuItem,
            this.sutherlandHodgmanToolStripMenuItem});
            this.algoritmosDeRecorteToolStripMenuItem.Name = "algoritmosDeRecorteToolStripMenuItem";
            this.algoritmosDeRecorteToolStripMenuItem.Size = new System.Drawing.Size(202, 29);
            this.algoritmosDeRecorteToolStripMenuItem.Text = "Algoritmos de recorte";
            // 
            // cohenSutherlandToolStripMenuItem
            // 
            this.cohenSutherlandToolStripMenuItem.Name = "cohenSutherlandToolStripMenuItem";
            this.cohenSutherlandToolStripMenuItem.Size = new System.Drawing.Size(285, 34);
            this.cohenSutherlandToolStripMenuItem.Text = "Cohen Sutherland";
            this.cohenSutherlandToolStripMenuItem.Click += new System.EventHandler(this.cohenSutherlandToolStripMenuItem_Click);
            // 
            // sutherlandHodgmanToolStripMenuItem
            // 
            this.sutherlandHodgmanToolStripMenuItem.Name = "sutherlandHodgmanToolStripMenuItem";
            this.sutherlandHodgmanToolStripMenuItem.Size = new System.Drawing.Size(285, 34);
            this.sutherlandHodgmanToolStripMenuItem.Text = "Sutherland Hodgman";
            this.sutherlandHodgmanToolStripMenuItem.Click += new System.EventHandler(this.sutherlandHodgmanToolStripMenuItem_Click);
            // 
            // curvasParametricasToolStripMenuItem
            // 
            this.curvasParametricasToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.brezierToolStripMenuItem,
            this.splinesToolStripMenuItem});
            this.curvasParametricasToolStripMenuItem.Name = "curvasParametricasToolStripMenuItem";
            this.curvasParametricasToolStripMenuItem.Size = new System.Drawing.Size(185, 29);
            this.curvasParametricasToolStripMenuItem.Text = "Curvas Parametricas";
            // 
            // brezierToolStripMenuItem
            // 
            this.brezierToolStripMenuItem.Name = "brezierToolStripMenuItem";
            this.brezierToolStripMenuItem.Size = new System.Drawing.Size(270, 34);
            this.brezierToolStripMenuItem.Text = "Brezier";
            this.brezierToolStripMenuItem.Click += new System.EventHandler(this.brezierToolStripMenuItem_Click);
            // 
            // splinesToolStripMenuItem
            // 
            this.splinesToolStripMenuItem.Name = "splinesToolStripMenuItem";
            this.splinesToolStripMenuItem.Size = new System.Drawing.Size(270, 34);
            this.splinesToolStripMenuItem.Text = "Splines";
            this.splinesToolStripMenuItem.Click += new System.EventHandler(this.splinesToolStripMenuItem_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Location = new System.Drawing.Point(40, 55);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(1108, 468);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.pictureBox1.TabIndex = 2;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1263, 582);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.menuStrip1);
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.Text = "Form1";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem formulariosToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem algoritmoDDAToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem algoritmoBresenhamToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem algoritmoPuntoMedioToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem algoritmosDeRellenoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem floodAndFillToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem scanlineToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem boundaryFillToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem algoritmosDeRecorteToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cohenSutherlandToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem curvasParametricasToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem brezierToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem sutherlandHodgmanToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem splinesToolStripMenuItem;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}

