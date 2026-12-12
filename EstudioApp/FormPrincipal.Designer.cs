namespace EstudioApp
{
    partial class FormPrincipal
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormPrincipal));
            menuStrip1 = new MenuStrip();
            logoToolStripLabel = new ToolStripLabel();
            cadastrosToolStripMenuItem = new ToolStripMenuItem();
            clienteToolStripMenuItem = new ToolStripMenuItem();
            bandaToolStripMenuItem = new ToolStripMenuItem();
            estiloMusicalToolStripMenuItem = new ToolStripMenuItem();
            salaEstudioToolStripMenuItem = new ToolStripMenuItem();
            equipamentoToolStripMenuItem = new ToolStripMenuItem();
            reservasToolStripMenuItem = new ToolStripMenuItem();
            reservaToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(24, 24);
            menuStrip1.Items.AddRange(new ToolStripItem[] { logoToolStripLabel, cadastrosToolStripMenuItem, reservasToolStripMenuItem });
            menuStrip1.Location = new Point(3, 64);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(534, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // logoToolStripLabel
            // 
            logoToolStripLabel.DisplayStyle = ToolStripItemDisplayStyle.Image;
            logoToolStripLabel.Image = (Image)resources.GetObject("logoToolStripLabel.Image");
            logoToolStripLabel.Name = "logoToolStripLabel";
            logoToolStripLabel.Size = new Size(24, 20);
            logoToolStripLabel.ToolTipText = "Estúdio de Gravação e Ensaio";
            // 
            // cadastrosToolStripMenuItem
            // 
            cadastrosToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { clienteToolStripMenuItem, bandaToolStripMenuItem, estiloMusicalToolStripMenuItem, salaEstudioToolStripMenuItem, equipamentoToolStripMenuItem });
            cadastrosToolStripMenuItem.Name = "cadastrosToolStripMenuItem";
            cadastrosToolStripMenuItem.Size = new Size(71, 20);
            cadastrosToolStripMenuItem.Text = "Cadastros";
            // 
            // clienteToolStripMenuItem
            // 
            clienteToolStripMenuItem.Image = (Image)resources.GetObject("clienteToolStripMenuItem.Image");
            clienteToolStripMenuItem.Name = "clienteToolStripMenuItem";
            clienteToolStripMenuItem.Size = new Size(160, 30);
            clienteToolStripMenuItem.Text = "Cliente";
            clienteToolStripMenuItem.Click += clienteToolStripMenuItem_Click;
            // 
            // bandaToolStripMenuItem
            // 
            bandaToolStripMenuItem.Image = (Image)resources.GetObject("bandaToolStripMenuItem.Image");
            bandaToolStripMenuItem.Name = "bandaToolStripMenuItem";
            bandaToolStripMenuItem.Size = new Size(160, 30);
            bandaToolStripMenuItem.Text = "Banda";
            bandaToolStripMenuItem.Click += bandaToolStripMenuItem_Click;
            // 
            // estiloMusicalToolStripMenuItem
            // 
            estiloMusicalToolStripMenuItem.Image = (Image)resources.GetObject("estiloMusicalToolStripMenuItem.Image");
            estiloMusicalToolStripMenuItem.Name = "estiloMusicalToolStripMenuItem";
            estiloMusicalToolStripMenuItem.Size = new Size(160, 30);
            estiloMusicalToolStripMenuItem.Text = "Estilo Musical";
            estiloMusicalToolStripMenuItem.Click += estiloMusicalToolStripMenuItem_Click;
            // 
            // salaEstudioToolStripMenuItem
            // 
            salaEstudioToolStripMenuItem.Image = (Image)resources.GetObject("salaEstudioToolStripMenuItem.Image");
            salaEstudioToolStripMenuItem.Name = "salaEstudioToolStripMenuItem";
            salaEstudioToolStripMenuItem.Size = new Size(160, 30);
            salaEstudioToolStripMenuItem.Text = "Sala de Estúdio";
            salaEstudioToolStripMenuItem.Click += salaEstudioToolStripMenuItem_Click;
            // 
            // equipamentoToolStripMenuItem
            // 
            equipamentoToolStripMenuItem.Image = (Image)resources.GetObject("equipamentoToolStripMenuItem.Image");
            equipamentoToolStripMenuItem.Name = "equipamentoToolStripMenuItem";
            equipamentoToolStripMenuItem.Size = new Size(160, 30);
            equipamentoToolStripMenuItem.Text = "Equipamento";
            equipamentoToolStripMenuItem.Click += equipamentoToolStripMenuItem_Click;
            // 
            // reservasToolStripMenuItem
            // 
            reservasToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { reservaToolStripMenuItem });
            reservasToolStripMenuItem.Name = "reservasToolStripMenuItem";
            reservasToolStripMenuItem.Size = new Size(61, 20);
            reservasToolStripMenuItem.Text = "Reservas";
            // 
            // reservaToolStripMenuItem
            // 
            reservaToolStripMenuItem.Image = (Image)resources.GetObject("reservaToolStripMenuItem.Image");
            reservaToolStripMenuItem.Name = "reservaToolStripMenuItem";
            reservaToolStripMenuItem.Size = new Size(190, 30);
            reservaToolStripMenuItem.Text = "Reserva de Estúdio";
            reservaToolStripMenuItem.Click += reservaToolStripMenuItem_Click;
            // 
            // FormPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(540, 356);
            Controls.Add(menuStrip1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Name = "FormPrincipal";
            Text = "Sistema de Gerenciamento de Estúdio de Gravação e Ensaio";
            WindowState = FormWindowState.Maximized;
            FormClosing += FormPrincipal_FormClosing;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripLabel logoToolStripLabel;
        private ToolStripMenuItem cadastrosToolStripMenuItem;
        private ToolStripMenuItem clienteToolStripMenuItem;
        private ToolStripMenuItem bandaToolStripMenuItem;
        private ToolStripMenuItem estiloMusicalToolStripMenuItem;
        private ToolStripMenuItem salaEstudioToolStripMenuItem;
        private ToolStripMenuItem equipamentoToolStripMenuItem;
        private ToolStripMenuItem reservasToolStripMenuItem;
        private ToolStripMenuItem reservaToolStripMenuItem;
    }
}