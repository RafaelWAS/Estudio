namespace EstudioApp.Cadastros
{
    partial class CadastroReserva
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
            cboBanda = new ReaLTaiizor.Controls.MaterialComboBox();
            txtCliente = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            cboSalaEstudio = new ReaLTaiizor.Controls.MaterialComboBox();
            txtValorTotal = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            txtQuantidade = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            btnAdicionar = new ReaLTaiizor.Controls.MaterialButton();
            btnRemover = new ReaLTaiizor.Controls.MaterialButton();
            lblData = new ReaLTaiizor.Controls.MaterialLabel();
            dtpData = new System.Windows.Forms.DateTimePicker();
            lblHoraInicio = new ReaLTaiizor.Controls.MaterialLabel();
            dtpHoraInicio = new System.Windows.Forms.DateTimePicker();
            lblHoraFim = new ReaLTaiizor.Controls.MaterialLabel();
            dtpHoraFim = new System.Windows.Forms.DateTimePicker();
            txtDuracao = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            txtValorSala = new ReaLTaiizor.Controls.MaterialTextBoxEdit();
            dataGridViewEquipamentos = new DataGridView();
            groupBox1 = new GroupBox();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            tabPageCadastro.SuspendLayout();
            tabControlCadastro.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewEquipamentos).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // tabPageCadastro
            // 
            tabPageCadastro.Controls.Add(btnRemover);
            tabPageCadastro.Controls.Add(btnAdicionar);
            tabPageCadastro.Controls.Add(txtQuantidade);
            tabPageCadastro.Controls.Add(groupBox1);
            tabPageCadastro.Controls.Add(dataGridViewEquipamentos);
            tabPageCadastro.Controls.Add(txtValorTotal);
            tabPageCadastro.Controls.Add(cboSalaEstudio);
            tabPageCadastro.Controls.Add(txtCliente);
            tabPageCadastro.Controls.Add(cboBanda);
            tabPageCadastro.Location = new Point(4, 29);
            tabPageCadastro.Margin = new Padding(3, 5, 3, 5);
            tabPageCadastro.Padding = new Padding(3, 5, 3, 5);
            tabPageCadastro.Size = new Size(729, 684);
            // 
            // tabControlCadastro
            // 
            tabControlCadastro.Margin = new Padding(3, 5, 3, 5);
            tabControlCadastro.Size = new Size(737, 717);
            // 
            // cboBanda
            // 
            cboBanda.AutoResize = false;
            cboBanda.BackColor = Color.FromArgb(255, 255, 255);
            cboBanda.Depth = 0;
            cboBanda.DrawMode = DrawMode.OwnerDrawVariable;
            cboBanda.DropDownHeight = 218;
            cboBanda.DropDownStyle = ComboBoxStyle.DropDownList;
            cboBanda.DropDownWidth = 121;
            cboBanda.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold, GraphicsUnit.Pixel);
            cboBanda.ForeColor = Color.FromArgb(222, 0, 0, 0);
            cboBanda.FormattingEnabled = true;
            cboBanda.Hint = "Banda";
            cboBanda.IntegralHeight = false;
            cboBanda.ItemHeight = 54;
            cboBanda.Location = new Point(116, 22);
            cboBanda.Margin = new Padding(3, 4, 3, 4);
            cboBanda.MaxDropDownItems = 4;
            cboBanda.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            cboBanda.Name = "cboBanda";
            cboBanda.Size = new Size(314, 60);
            cboBanda.StartIndex = 0;
            cboBanda.TabIndex = 4;
            // 
            // txtCliente
            // 
            txtCliente.AnimateReadOnly = false;
            txtCliente.AutoCompleteMode = AutoCompleteMode.None;
            txtCliente.AutoCompleteSource = AutoCompleteSource.None;
            txtCliente.BackgroundImageLayout = ImageLayout.None;
            txtCliente.CharacterCasing = CharacterCasing.Normal;
            txtCliente.Depth = 0;
            txtCliente.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtCliente.HideSelection = true;
            txtCliente.Hint = "Cliente responsável";
            txtCliente.LeadingIcon = null;
            txtCliente.Location = new Point(448, 21);
            txtCliente.Margin = new Padding(3, 4, 3, 4);
            txtCliente.MaxLength = 32767;
            txtCliente.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtCliente.Name = "txtCliente";
            txtCliente.PasswordChar = '\0';
            txtCliente.PrefixSuffixText = null;
            txtCliente.ReadOnly = true;
            txtCliente.RightToLeft = RightToLeft.No;
            txtCliente.SelectedText = "";
            txtCliente.SelectionLength = 0;
            txtCliente.SelectionStart = 0;
            txtCliente.ShortcutsEnabled = true;
            txtCliente.Size = new Size(259, 60);
            txtCliente.TabIndex = 5;
            txtCliente.TabStop = false;
            txtCliente.TextAlign = HorizontalAlignment.Left;
            txtCliente.TrailingIcon = null;
            txtCliente.UseSystemPasswordChar = false;
            // 
            // cboSalaEstudio
            // 
            cboSalaEstudio.AutoResize = false;
            cboSalaEstudio.BackColor = Color.FromArgb(255, 255, 255);
            cboSalaEstudio.Depth = 0;
            cboSalaEstudio.DrawMode = DrawMode.OwnerDrawVariable;
            cboSalaEstudio.DropDownHeight = 218;
            cboSalaEstudio.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSalaEstudio.DropDownWidth = 121;
            cboSalaEstudio.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold, GraphicsUnit.Pixel);
            cboSalaEstudio.ForeColor = Color.FromArgb(222, 0, 0, 0);
            cboSalaEstudio.FormattingEnabled = true;
            cboSalaEstudio.Hint = "Sala do estúdio";
            cboSalaEstudio.IntegralHeight = false;
            cboSalaEstudio.ItemHeight = 54;
            cboSalaEstudio.Location = new Point(21, 93);
            cboSalaEstudio.Margin = new Padding(3, 4, 3, 4);
            cboSalaEstudio.MaxDropDownItems = 4;
            cboSalaEstudio.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            cboSalaEstudio.Name = "cboSalaEstudio";
            cboSalaEstudio.Size = new Size(409, 60);
            cboSalaEstudio.StartIndex = 0;
            cboSalaEstudio.TabIndex = 6;
            // 
            // txtValorTotal
            // 
            txtValorTotal.AnimateReadOnly = false;
            txtValorTotal.AutoCompleteMode = AutoCompleteMode.None;
            txtValorTotal.AutoCompleteSource = AutoCompleteSource.None;
            txtValorTotal.BackgroundImageLayout = ImageLayout.None;
            txtValorTotal.CharacterCasing = CharacterCasing.Normal;
            txtValorTotal.Depth = 0;
            txtValorTotal.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtValorTotal.HideSelection = true;
            txtValorTotal.Hint = "Valor Total (R$)";
            txtValorTotal.LeadingIcon = null;
            txtValorTotal.Location = new Point(447, 93);
            txtValorTotal.Margin = new Padding(3, 4, 3, 4);
            txtValorTotal.MaxLength = 32767;
            txtValorTotal.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtValorTotal.Name = "txtValorTotal";
            txtValorTotal.PasswordChar = '\0';
            txtValorTotal.PrefixSuffixText = null;
            txtValorTotal.ReadOnly = true;
            txtValorTotal.RightToLeft = RightToLeft.No;
            txtValorTotal.SelectedText = "";
            txtValorTotal.SelectionLength = 0;
            txtValorTotal.SelectionStart = 0;
            txtValorTotal.ShortcutsEnabled = true;
            txtValorTotal.Size = new Size(259, 60);
            txtValorTotal.TabIndex = 7;
            txtValorTotal.TabStop = false;
            txtValorTotal.TextAlign = HorizontalAlignment.Center;
            txtValorTotal.TrailingIcon = null;
            txtValorTotal.UseSystemPasswordChar = false;
            // 
            // dataGridViewEquipamentos
            // 
            dataGridViewCellStyle1.BackColor = Color.FromArgb(246, 241, 255);
            dataGridViewEquipamentos.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(106, 61, 184);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(106, 61, 184);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dataGridViewEquipamentos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dataGridViewEquipamentos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(255, 138, 61);
            dataGridViewCellStyle3.SelectionForeColor = Color.White;
            dataGridViewEquipamentos.DefaultCellStyle = dataGridViewCellStyle3;
            dataGridViewEquipamentos.EnableHeadersVisualStyles = false;
            dataGridViewEquipamentos.Location = new Point(21, 426);
            dataGridViewEquipamentos.Margin = new Padding(3, 4, 3, 4);
            dataGridViewEquipamentos.Name = "dataGridViewEquipamentos";
            dataGridViewEquipamentos.RowHeadersWidth = 51;
            dataGridViewEquipamentos.Size = new Size(697, 168);
            dataGridViewEquipamentos.TabIndex = 14;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtValorSala);
            groupBox1.Controls.Add(txtDuracao);
            groupBox1.Controls.Add(dtpHoraFim);
            groupBox1.Controls.Add(lblHoraFim);
            groupBox1.Controls.Add(dtpHoraInicio);
            groupBox1.Controls.Add(lblHoraInicio);
            groupBox1.Controls.Add(dtpData);
            groupBox1.Controls.Add(lblData);
            groupBox1.Font = new Font("Segoe UI", 14F);
            groupBox1.Location = new Point(21, 167);
            groupBox1.Margin = new Padding(3, 4, 3, 4);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(3, 4, 3, 4);
            groupBox1.Size = new Size(705, 183);
            groupBox1.TabIndex = 15;
            groupBox1.TabStop = false;
            groupBox1.Text = "..:: Horário e Valor da Sala ::..";
            // 
            // lblData
            // 
            lblData.AutoSize = true;
            lblData.Depth = 0;
            lblData.Font = new Font("Roboto", 17.5F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblData.Location = new Point(16, 38);
            lblData.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            lblData.Name = "lblData";
            lblData.Size = new Size(43, 24);
            lblData.TabIndex = 14;
            lblData.Text = "Data";
            // 
            // dtpData
            // 
            dtpData.Font = new Font("Segoe UI", 14F);
            dtpData.Format = DateTimePickerFormat.Short;
            dtpData.Location = new Point(16, 66);
            dtpData.Margin = new Padding(3, 4, 3, 4);
            dtpData.Name = "dtpData";
            dtpData.Size = new Size(170, 39);
            dtpData.TabIndex = 8;
            // 
            // lblHoraInicio
            // 
            lblHoraInicio.AutoSize = true;
            lblHoraInicio.Depth = 0;
            lblHoraInicio.Font = new Font("Roboto", 17.5F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblHoraInicio.Location = new Point(205, 38);
            lblHoraInicio.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            lblHoraInicio.Name = "lblHoraInicio";
            lblHoraInicio.Size = new Size(52, 24);
            lblHoraInicio.TabIndex = 15;
            lblHoraInicio.Text = "Início";
            // 
            // dtpHoraInicio
            // 
            dtpHoraInicio.Font = new Font("Segoe UI", 14F);
            dtpHoraInicio.CustomFormat = "HH:mm";
            dtpHoraInicio.Format = DateTimePickerFormat.Custom;
            dtpHoraInicio.Location = new Point(205, 66);
            dtpHoraInicio.Margin = new Padding(3, 4, 3, 4);
            dtpHoraInicio.Name = "dtpHoraInicio";
            dtpHoraInicio.ShowUpDown = true;
            dtpHoraInicio.Size = new Size(120, 39);
            dtpHoraInicio.TabIndex = 9;
            // 
            // lblHoraFim
            // 
            lblHoraFim.AutoSize = true;
            lblHoraFim.Depth = 0;
            lblHoraFim.Font = new Font("Roboto", 17.5F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblHoraFim.Location = new Point(340, 38);
            lblHoraFim.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            lblHoraFim.Name = "lblHoraFim";
            lblHoraFim.Size = new Size(30, 24);
            lblHoraFim.TabIndex = 16;
            lblHoraFim.Text = "Fim";
            // 
            // dtpHoraFim
            // 
            dtpHoraFim.Font = new Font("Segoe UI", 14F);
            dtpHoraFim.CustomFormat = "HH:mm";
            dtpHoraFim.Format = DateTimePickerFormat.Custom;
            dtpHoraFim.Location = new Point(340, 66);
            dtpHoraFim.Margin = new Padding(3, 4, 3, 4);
            dtpHoraFim.Name = "dtpHoraFim";
            dtpHoraFim.ShowUpDown = true;
            dtpHoraFim.Size = new Size(120, 39);
            dtpHoraFim.TabIndex = 10;
            // 
            // txtDuracao
            // 
            txtDuracao.AnimateReadOnly = false;
            txtDuracao.AutoCompleteMode = AutoCompleteMode.None;
            txtDuracao.AutoCompleteSource = AutoCompleteSource.None;
            txtDuracao.BackgroundImageLayout = ImageLayout.None;
            txtDuracao.CharacterCasing = CharacterCasing.Normal;
            txtDuracao.Depth = 0;
            txtDuracao.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtDuracao.HideSelection = true;
            txtDuracao.Hint = "Duração";
            txtDuracao.LeadingIcon = null;
            txtDuracao.Location = new Point(480, 22);
            txtDuracao.Margin = new Padding(3, 4, 3, 4);
            txtDuracao.MaxLength = 32767;
            txtDuracao.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtDuracao.Name = "txtDuracao";
            txtDuracao.PasswordChar = '\0';
            txtDuracao.PrefixSuffixText = null;
            txtDuracao.ReadOnly = true;
            txtDuracao.RightToLeft = RightToLeft.No;
            txtDuracao.SelectedText = "";
            txtDuracao.SelectionLength = 0;
            txtDuracao.SelectionStart = 0;
            txtDuracao.ShortcutsEnabled = true;
            txtDuracao.Size = new Size(210, 60);
            txtDuracao.TabIndex = 11;
            txtDuracao.TabStop = false;
            txtDuracao.TextAlign = HorizontalAlignment.Center;
            txtDuracao.TrailingIcon = null;
            txtDuracao.UseSystemPasswordChar = false;
            // 
            // txtValorSala
            // 
            txtValorSala.AnimateReadOnly = false;
            txtValorSala.AutoCompleteMode = AutoCompleteMode.None;
            txtValorSala.AutoCompleteSource = AutoCompleteSource.None;
            txtValorSala.BackgroundImageLayout = ImageLayout.None;
            txtValorSala.CharacterCasing = CharacterCasing.Normal;
            txtValorSala.Depth = 0;
            txtValorSala.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtValorSala.HideSelection = true;
            txtValorSala.Hint = "Valor da Sala (R$)";
            txtValorSala.LeadingIcon = null;
            txtValorSala.Location = new Point(480, 92);
            txtValorSala.Margin = new Padding(3, 4, 3, 4);
            txtValorSala.MaxLength = 32767;
            txtValorSala.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtValorSala.Name = "txtValorSala";
            txtValorSala.PasswordChar = '\0';
            txtValorSala.PrefixSuffixText = null;
            txtValorSala.ReadOnly = true;
            txtValorSala.RightToLeft = RightToLeft.No;
            txtValorSala.SelectedText = "";
            txtValorSala.SelectionLength = 0;
            txtValorSala.SelectionStart = 0;
            txtValorSala.ShortcutsEnabled = true;
            txtValorSala.Size = new Size(210, 60);
            txtValorSala.TabIndex = 12;
            txtValorSala.TabStop = false;
            txtValorSala.TextAlign = HorizontalAlignment.Center;
            txtValorSala.TrailingIcon = null;
            txtValorSala.UseSystemPasswordChar = false;
            // 
            // txtQuantidade
            // 
            txtQuantidade.AnimateReadOnly = false;
            txtQuantidade.AutoCompleteMode = AutoCompleteMode.None;
            txtQuantidade.AutoCompleteSource = AutoCompleteSource.None;
            txtQuantidade.BackgroundImageLayout = ImageLayout.None;
            txtQuantidade.CharacterCasing = CharacterCasing.Normal;
            txtQuantidade.Depth = 0;
            txtQuantidade.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtQuantidade.HideSelection = true;
            txtQuantidade.Hint = "Equipamentos na reserva";
            txtQuantidade.LeadingIcon = null;
            txtQuantidade.Location = new Point(21, 358);
            txtQuantidade.Margin = new Padding(3, 4, 3, 4);
            txtQuantidade.MaxLength = 32767;
            txtQuantidade.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.OUT;
            txtQuantidade.Name = "txtQuantidade";
            txtQuantidade.PasswordChar = '\0';
            txtQuantidade.PrefixSuffixText = null;
            txtQuantidade.ReadOnly = true;
            txtQuantidade.RightToLeft = RightToLeft.No;
            txtQuantidade.SelectedText = "";
            txtQuantidade.SelectionLength = 0;
            txtQuantidade.SelectionStart = 0;
            txtQuantidade.ShortcutsEnabled = true;
            txtQuantidade.Size = new Size(200, 60);
            txtQuantidade.TabIndex = 13;
            txtQuantidade.TabStop = false;
            txtQuantidade.Text = "0";
            txtQuantidade.TextAlign = HorizontalAlignment.Center;
            txtQuantidade.TrailingIcon = null;
            txtQuantidade.UseSystemPasswordChar = false;
            // 
            // btnAdicionar
            // 
            btnAdicionar.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnAdicionar.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnAdicionar.Depth = 0;
            btnAdicionar.HighEmphasis = true;
            btnAdicionar.Icon = null;
            btnAdicionar.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            btnAdicionar.Location = new Point(472, 362);
            btnAdicionar.Margin = new Padding(5, 8, 5, 8);
            btnAdicionar.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            btnAdicionar.Name = "btnAdicionar";
            btnAdicionar.NoAccentTextColor = Color.Empty;
            btnAdicionar.Size = new Size(246, 45);
            btnAdicionar.TabIndex = 16;
            btnAdicionar.Text = "+  Adicionar Equipamento";
            btnAdicionar.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            btnAdicionar.UseAccentColor = false;
            btnAdicionar.UseVisualStyleBackColor = true;
            // 
            // btnRemover
            // 
            btnRemover.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnRemover.Density = ReaLTaiizor.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnRemover.Depth = 0;
            btnRemover.HighEmphasis = true;
            btnRemover.Icon = null;
            btnRemover.IconType = ReaLTaiizor.Controls.MaterialButton.MaterialIconType.Rebase;
            btnRemover.Location = new Point(231, 362);
            btnRemover.Margin = new Padding(5, 8, 5, 8);
            btnRemover.MouseState = ReaLTaiizor.Helper.MaterialDrawHelper.MaterialMouseState.HOVER;
            btnRemover.Name = "btnRemover";
            btnRemover.NoAccentTextColor = Color.Empty;
            btnRemover.Size = new Size(235, 45);
            btnRemover.TabIndex = 17;
            btnRemover.Text = "-  Remover Equipamento";
            btnRemover.Type = ReaLTaiizor.Controls.MaterialButton.MaterialButtonType.Contained;
            btnRemover.UseAccentColor = false;
            btnRemover.UseVisualStyleBackColor = true;
            // 
            // CadastroReserva
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(743, 800);
            Location = new Point(0, 0);
            Margin = new Padding(3, 5, 3, 5);
            MaximumSize = new Size(743, 800);
            MinimumSize = new Size(743, 800);
            Name = "CadastroReserva";
            Padding = new Padding(3, 78, 3, 5);
            Text = "Reserva de Estúdio";
            tabPageCadastro.ResumeLayout(false);
            tabPageCadastro.PerformLayout();
            tabControlCadastro.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewEquipamentos).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private ReaLTaiizor.Controls.MaterialComboBox cboBanda;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtCliente;
        private ReaLTaiizor.Controls.MaterialComboBox cboSalaEstudio;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtValorTotal;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtQuantidade;
        private ReaLTaiizor.Controls.MaterialButton btnAdicionar;
        private ReaLTaiizor.Controls.MaterialButton btnRemover;
        private ReaLTaiizor.Controls.MaterialLabel lblData;
        private System.Windows.Forms.DateTimePicker dtpData;
        private ReaLTaiizor.Controls.MaterialLabel lblHoraInicio;
        private System.Windows.Forms.DateTimePicker dtpHoraInicio;
        private ReaLTaiizor.Controls.MaterialLabel lblHoraFim;
        private System.Windows.Forms.DateTimePicker dtpHoraFim;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtDuracao;
        private ReaLTaiizor.Controls.MaterialTextBoxEdit txtValorSala;
        private GroupBox groupBox1;
        private DataGridView dataGridViewEquipamentos;
    }
}