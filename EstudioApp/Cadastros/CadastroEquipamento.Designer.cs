namespace EstudioApp.Cadastros
{
    partial class CadastroEquipamento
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
            txtMarca = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            cboStatus = new ReaLTaiizor.Controls.MaterialComboBox();
            lblValorLocacao = new ReaLTaiizor.Controls.MaterialLabel();
            nudValorLocacao = new NumericUpDown();
            tabPageCadastro.SuspendLayout();
            tabControlCadastro.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudValorLocacao).BeginInit();
            SuspendLayout();
            // 
            // tabPageCadastro
            // 
            tabPageCadastro.Controls.Add(nudValorLocacao);
            tabPageCadastro.Controls.Add(lblValorLocacao);
            tabPageCadastro.Controls.Add(cboStatus);
            tabPageCadastro.Controls.Add(txtMarca);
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
            txtNome.Hint = "Equipamento (ex.: Microfone condensador)";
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
            // txtMarca
            // 
            txtMarca.AnimateReadOnly = false;
            txtMarca.AutoCompleteMode = AutoCompleteMode.None;
            txtMarca.AutoCompleteSource = AutoCompleteSource.None;
            txtMarca.BackgroundImageLayout = ImageLayout.None;
            txtMarca.CharacterCasing = CharacterCasing.Normal;
            txtMarca.Depth = 0;
            txtMarca.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtMarca.HideSelection = true;
            txtMarca.Hint = "Marca";
            txtMarca.LeadingIcon = null;
            txtMarca.Location = new Point(21, 89);
            txtMarca.Margin = new Padding(3, 4, 3, 4);
            txtMarca.MaxLength = 32767;
            txtMarca.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtMarca.Name = "txtMarca";
            txtMarca.PasswordChar = '\0';
            txtMarca.PrefixSuffixText = null;
            txtMarca.ReadOnly = false;
            txtMarca.RightToLeft = RightToLeft.No;
            txtMarca.SelectedText = "";
            txtMarca.SelectionLength = 0;
            txtMarca.SelectionStart = 0;
            txtMarca.ShortcutsEnabled = true;
            txtMarca.Size = new Size(300, 60);
            txtMarca.TabIndex = 1;
            txtMarca.TabStop = false;
            txtMarca.TextAlign = HorizontalAlignment.Left;
            txtMarca.TrailingIcon = null;
            txtMarca.UseSystemPasswordChar = false;
            // 
            // cboStatus
            // 
            cboStatus.AutoResize = false;
            cboStatus.BackColor = Color.FromArgb(255, 255, 255);
            cboStatus.Depth = 0;
            cboStatus.DrawMode = DrawMode.OwnerDrawVariable;
            cboStatus.DropDownHeight = 218;
            cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatus.DropDownWidth = 121;
            cboStatus.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold, GraphicsUnit.Pixel);
            cboStatus.ForeColor = Color.FromArgb(222, 0, 0, 0);
            cboStatus.FormattingEnabled = true;
            cboStatus.Hint = "Status";
            cboStatus.IntegralHeight = false;
            cboStatus.ItemHeight = 54;
            cboStatus.Items.AddRange(new object[] { "Disponível", "Em manutenção", "Indisponível" });
            cboStatus.Location = new Point(336, 89);
            cboStatus.Margin = new Padding(3, 4, 3, 4);
            cboStatus.MaxDropDownItems = 4;
            cboStatus.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            cboStatus.Name = "cboStatus";
            cboStatus.Size = new Size(284, 60);
            cboStatus.StartIndex = 0;
            cboStatus.TabIndex = 2;
            // 
            // lblValorLocacao
            // 
            lblValorLocacao.AutoSize = true;
            lblValorLocacao.Depth = 0;
            lblValorLocacao.Font = new Font("Roboto", 17.5F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblValorLocacao.Location = new Point(21, 171);
            lblValorLocacao.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            lblValorLocacao.Name = "lblValorLocacao";
            lblValorLocacao.Size = new Size(250, 24);
            lblValorLocacao.TabIndex = 4;
            lblValorLocacao.Text = "Valor de locação por sessão (R$)";
            // 
            // nudValorLocacao
            // 
            nudValorLocacao.Location = new Point(21, 200);
            nudValorLocacao.DecimalPlaces = 2;
            nudValorLocacao.Increment = 5M;
            nudValorLocacao.Margin = new Padding(3, 4, 3, 4);
            nudValorLocacao.Maximum = 100000M;
            nudValorLocacao.Minimum = 0M;
            nudValorLocacao.Name = "nudValorLocacao";
            nudValorLocacao.Size = new Size(160, 27);
            nudValorLocacao.TabIndex = 3;
            nudValorLocacao.TextAlign = HorizontalAlignment.Center;
            nudValorLocacao.ThousandsSeparator = true;
            nudValorLocacao.Value = 0M;
            // 
            // CadastroEquipamento
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(653, 711);
            Location = new Point(0, 0);
            Margin = new Padding(3, 5, 3, 5);
            MinimumSize = new Size(653, 711);
            Name = "CadastroEquipamento";
            Padding = new Padding(3, 78, 3, 5);
            Text = "Cadastro de Equipamento";
            tabPageCadastro.ResumeLayout(false);
            tabPageCadastro.PerformLayout();
            tabControlCadastro.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)nudValorLocacao).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtNome;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtMarca;
        private ReaLTaiizor.Controls.MaterialComboBox cboStatus;
        private ReaLTaiizor.Controls.MaterialLabel lblValorLocacao;
        private NumericUpDown nudValorLocacao;
    }
}