namespace EstudioApp.Cadastros
{
    partial class CadastroBanda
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
            txtNome = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            cboCliente = new ReaLTaiizor.Controls.MaterialComboBox();
            cboEstiloMusical = new ReaLTaiizor.Controls.MaterialComboBox();
            lblAnoFormacao = new ReaLTaiizor.Controls.MaterialLabel();
            nudAnoFormacao = new NumericUpDown();
            tabPageCadastro.SuspendLayout();
            tabControlCadastro.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudAnoFormacao).BeginInit();
            SuspendLayout();
            // 
            // tabPageCadastro
            // 
            tabPageCadastro.Controls.Add(nudAnoFormacao);
            tabPageCadastro.Controls.Add(lblAnoFormacao);
            tabPageCadastro.Controls.Add(cboEstiloMusical);
            tabPageCadastro.Controls.Add(cboCliente);
            tabPageCadastro.Controls.Add(txtNome);
            tabPageCadastro.Location = new Point(4, 29);
            tabPageCadastro.Margin = new Padding(3, 5, 3, 5);
            tabPageCadastro.Padding = new Padding(3, 5, 3, 5);
            tabPageCadastro.Size = new Size(639, 595);
            // 
            // tabControlCadastro
            // 
            tabControlCadastro.Margin = new Padding(3, 5, 3, 5);
            tabControlCadastro.Size = new Size(647, 628);
            // 
            // txtNome
            // 
            txtNome.AnimateReadOnly = false;
            txtNome.AutoCompleteMode = AutoCompleteMode.None;
            txtNome.AutoCompleteSource = AutoCompleteSource.None;
            txtNome.BackgroundImageLayout = ImageLayout.None;
            txtNome.CharacterCasing = CharacterCasing.Normal;
            txtNome.Depth = 0;
            txtNome.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtNome.HideSelection = true;
            txtNome.Hint = "Nome da Banda";
            txtNome.LeadingIcon = null;
            txtNome.Location = new Point(116, 21);
            txtNome.Margin = new Padding(3, 4, 3, 4);
            txtNome.MaxLength = 32767;
            txtNome.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtNome.Name = "txtNome";
            txtNome.PasswordChar = '\0';
            txtNome.PrefixSuffixText = null;
            txtNome.ReadOnly = false;
            txtNome.RightToLeft = RightToLeft.No;
            txtNome.SelectedText = "";
            txtNome.SelectionLength = 0;
            txtNome.SelectionStart = 0;
            txtNome.ShortcutsEnabled = true;
            txtNome.Size = new Size(504, 60);
            txtNome.TabIndex = 0;
            txtNome.TabStop = false;
            txtNome.TextAlign = HorizontalAlignment.Left;
            txtNome.TrailingIcon = null;
            txtNome.UseSystemPasswordChar = false;
            // 
            // cboCliente
            // 
            cboCliente.AutoResize = false;
            cboCliente.BackColor = Color.FromArgb(255, 255, 255);
            cboCliente.Depth = 0;
            cboCliente.DrawMode = DrawMode.OwnerDrawVariable;
            cboCliente.DropDownHeight = 218;
            cboCliente.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCliente.DropDownWidth = 121;
            cboCliente.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold, GraphicsUnit.Pixel);
            cboCliente.ForeColor = Color.FromArgb(222, 0, 0, 0);
            cboCliente.FormattingEnabled = true;
            cboCliente.Hint = "Cliente (Responsável)";
            cboCliente.IntegralHeight = false;
            cboCliente.ItemHeight = 54;
            cboCliente.Location = new Point(21, 89);
            cboCliente.Margin = new Padding(3, 4, 3, 4);
            cboCliente.MaxDropDownItems = 4;
            cboCliente.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            cboCliente.Name = "cboCliente";
            cboCliente.Size = new Size(300, 60);
            cboCliente.StartIndex = 0;
            cboCliente.TabIndex = 1;
            // 
            // cboEstiloMusical
            // 
            cboEstiloMusical.AutoResize = false;
            cboEstiloMusical.BackColor = Color.FromArgb(255, 255, 255);
            cboEstiloMusical.Depth = 0;
            cboEstiloMusical.DrawMode = DrawMode.OwnerDrawVariable;
            cboEstiloMusical.DropDownHeight = 218;
            cboEstiloMusical.DropDownStyle = ComboBoxStyle.DropDownList;
            cboEstiloMusical.DropDownWidth = 121;
            cboEstiloMusical.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold, GraphicsUnit.Pixel);
            cboEstiloMusical.ForeColor = Color.FromArgb(222, 0, 0, 0);
            cboEstiloMusical.FormattingEnabled = true;
            cboEstiloMusical.Hint = "Estilo Musical";
            cboEstiloMusical.IntegralHeight = false;
            cboEstiloMusical.ItemHeight = 54;
            cboEstiloMusical.Location = new Point(336, 89);
            cboEstiloMusical.Margin = new Padding(3, 4, 3, 4);
            cboEstiloMusical.MaxDropDownItems = 4;
            cboEstiloMusical.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            cboEstiloMusical.Name = "cboEstiloMusical";
            cboEstiloMusical.Size = new Size(284, 60);
            cboEstiloMusical.StartIndex = 0;
            cboEstiloMusical.TabIndex = 2;
            // 
            // lblAnoFormacao
            // 
            lblAnoFormacao.AutoSize = true;
            lblAnoFormacao.Depth = 0;
            lblAnoFormacao.Font = new Font("Roboto", 17.5F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblAnoFormacao.Location = new Point(21, 171);
            lblAnoFormacao.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            lblAnoFormacao.Name = "lblAnoFormacao";
            lblAnoFormacao.Size = new Size(135, 24);
            lblAnoFormacao.TabIndex = 4;
            lblAnoFormacao.Text = "Ano de Formação";
            // 
            // nudAnoFormacao
            // 
            nudAnoFormacao.Location = new Point(21, 200);
            nudAnoFormacao.Margin = new Padding(3, 4, 3, 4);
            nudAnoFormacao.Maximum = 2100M;
            nudAnoFormacao.Minimum = 1900M;
            nudAnoFormacao.Name = "nudAnoFormacao";
            nudAnoFormacao.Size = new Size(137, 27);
            nudAnoFormacao.TabIndex = 3;
            nudAnoFormacao.TextAlign = HorizontalAlignment.Center;
            nudAnoFormacao.Value = 2020M;
            // 
            // CadastroBanda
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(653, 711);
            Location = new Point(0, 0);
            Margin = new Padding(3, 5, 3, 5);
            MinimumSize = new Size(653, 711);
            Name = "CadastroBanda";
            Padding = new Padding(3, 78, 3, 5);
            Text = "Cadastro de Banda";
            tabPageCadastro.ResumeLayout(false);
            tabPageCadastro.PerformLayout();
            tabControlCadastro.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)nudAnoFormacao).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtNome;
        private ReaLTaiizor.Controls.MaterialComboBox cboCliente;
        private ReaLTaiizor.Controls.MaterialComboBox cboEstiloMusical;
        private ReaLTaiizor.Controls.MaterialLabel lblAnoFormacao;
        private NumericUpDown nudAnoFormacao;
    }
}