namespace EstudioApp.Cadastros
{
    partial class CadastroSalaEstudio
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
            lblValorHora = new ReaLTaiizor.Controls.MaterialLabel();
            nudValorHora = new NumericUpDown();
            lblCapacidade = new ReaLTaiizor.Controls.MaterialLabel();
            nudCapacidade = new NumericUpDown();
            tabPageCadastro.SuspendLayout();
            tabControlCadastro.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudValorHora).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudCapacidade).BeginInit();
            SuspendLayout();
            // 
            // tabPageCadastro
            // 
            tabPageCadastro.Controls.Add(nudCapacidade);
            tabPageCadastro.Controls.Add(lblCapacidade);
            tabPageCadastro.Controls.Add(nudValorHora);
            tabPageCadastro.Controls.Add(lblValorHora);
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
            txtNome.Hint = "Nome da Sala (ex.: Sala A - Gravação)";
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
            // lblValorHora
            // 
            lblValorHora.AutoSize = true;
            lblValorHora.Depth = 0;
            lblValorHora.Font = new Font("Roboto", 17.5F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblValorHora.Location = new Point(21, 99);
            lblValorHora.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            lblValorHora.Name = "lblValorHora";
            lblValorHora.Size = new Size(160, 24);
            lblValorHora.TabIndex = 3;
            lblValorHora.Text = "Valor por Hora (R$)";
            // 
            // nudValorHora
            // 
            nudValorHora.Location = new Point(21, 128);
            nudValorHora.DecimalPlaces = 2;
            nudValorHora.Increment = 5M;
            nudValorHora.Margin = new Padding(3, 4, 3, 4);
            nudValorHora.Maximum = 100000M;
            nudValorHora.Minimum = 0M;
            nudValorHora.Name = "nudValorHora";
            nudValorHora.Size = new Size(160, 27);
            nudValorHora.TabIndex = 1;
            nudValorHora.TextAlign = HorizontalAlignment.Center;
            nudValorHora.ThousandsSeparator = true;
            nudValorHora.Value = 0M;
            // 
            // lblCapacidade
            // 
            lblCapacidade.AutoSize = true;
            lblCapacidade.Depth = 0;
            lblCapacidade.Font = new Font("Roboto", 17.5F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblCapacidade.Location = new Point(230, 99);
            lblCapacidade.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            lblCapacidade.Name = "lblCapacidade";
            lblCapacidade.Size = new Size(168, 24);
            lblCapacidade.TabIndex = 4;
            lblCapacidade.Text = "Capacidade (músicos)";
            // 
            // nudCapacidade
            // 
            nudCapacidade.Location = new Point(230, 128);
            nudCapacidade.Margin = new Padding(3, 4, 3, 4);
            nudCapacidade.Maximum = 100M;
            nudCapacidade.Minimum = 1M;
            nudCapacidade.Name = "nudCapacidade";
            nudCapacidade.Size = new Size(168, 27);
            nudCapacidade.TabIndex = 2;
            nudCapacidade.TextAlign = HorizontalAlignment.Center;
            nudCapacidade.Value = 1M;
            // 
            // CadastroSalaEstudio
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(653, 711);
            Location = new Point(0, 0);
            Margin = new Padding(3, 5, 3, 5);
            MinimumSize = new Size(653, 711);
            Name = "CadastroSalaEstudio";
            Padding = new Padding(3, 78, 3, 5);
            Text = "Cadastro de Sala de Estúdio";
            tabPageCadastro.ResumeLayout(false);
            tabPageCadastro.PerformLayout();
            tabControlCadastro.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)nudValorHora).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudCapacidade).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtNome;
        private ReaLTaiizor.Controls.MaterialLabel lblValorHora;
        private NumericUpDown nudValorHora;
        private ReaLTaiizor.Controls.MaterialLabel lblCapacidade;
        private NumericUpDown nudCapacidade;
    }
}