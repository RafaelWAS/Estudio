using EstudioDomain;

namespace EstudioApp.Cadastros;

public sealed class SelecaoEquipamentosForm : Form
{
    private readonly List<ReservaEquipamento> _selecionados = new();
    private readonly DataGridView _gridEquipamentos;

    public IReadOnlyList<ReservaEquipamento> ItensSelecionados => _selecionados;

    public SelecaoEquipamentosForm(IEnumerable<Equipamento> equipamentos)
    {
        Text = "Seleção de equipamentos";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        ClientSize = new Size(760, 480);
        BackColor = Color.FromArgb(250, 247, 255);

        var lblInstrucao = new Label
        {
            AutoSize = false,
            Dock = DockStyle.Top,
            Height = 56,
            Padding = new Padding(10),
            Text = "Marque os equipamentos desejados e informe a quantidade. Só aparecem equipamentos disponíveis que ainda não estão na reserva.",
            Font = new Font(Font, FontStyle.Bold),
            ForeColor = Color.FromArgb(60, 30, 110)
        };

        _gridEquipamentos = new DataGridView
        {
            Dock = DockStyle.Fill,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            RowHeadersVisible = false,
            MultiSelect = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            BackgroundColor = Color.White,
            EnableHeadersVisualStyles = false
        };
        _gridEquipamentos.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(106, 61, 184);
        _gridEquipamentos.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        _gridEquipamentos.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(106, 61, 184);
        _gridEquipamentos.DefaultCellStyle.SelectionBackColor = Color.FromArgb(255, 138, 61);
        _gridEquipamentos.DefaultCellStyle.SelectionForeColor = Color.White;
        _gridEquipamentos.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(246, 241, 255);
        _gridEquipamentos.DataError += (s, e) => e.ThrowException = false;

        _gridEquipamentos.Columns.Add(new DataGridViewCheckBoxColumn
        {
            Name = "Selecionar",
            HeaderText = "Usar",
            Width = 60
        });
        _gridEquipamentos.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Equipamento",
            HeaderText = "Equipamento",
            ReadOnly = true,
            AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        });
        _gridEquipamentos.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Marca",
            HeaderText = "Marca",
            ReadOnly = true,
            Width = 150
        });
        _gridEquipamentos.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Valor",
            HeaderText = "Valor/Sessão",
            ReadOnly = true,
            Width = 120
        });
        _gridEquipamentos.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Quantidade",
            HeaderText = "Qtd.",
            Width = 70
        });

        foreach (var equipamento in equipamentos)
        {
            var indice = _gridEquipamentos.Rows.Add(false, equipamento.Nome, equipamento.Marca,
                equipamento.ValorLocacao.ToString("C2"), 1);
            _gridEquipamentos.Rows[indice].Tag = equipamento;
        }

        var painelBotoes = new FlowLayoutPanel
        {
            AutoSize = true,
            Dock = DockStyle.Bottom,
            FlowDirection = FlowDirection.RightToLeft,
            Padding = new Padding(10)
        };

        var btnConfirmar = new Button
        {
            AutoSize = true,
            Text = "Confirmar",
            DialogResult = DialogResult.OK
        };
        btnConfirmar.Click += btnConfirmar_Click;

        var btnCancelar = new Button
        {
            AutoSize = true,
            Text = "Cancelar",
            DialogResult = DialogResult.Cancel
        };

        painelBotoes.Controls.Add(btnConfirmar);
        painelBotoes.Controls.Add(btnCancelar);
        AcceptButton = btnConfirmar;
        CancelButton = btnCancelar;

        Controls.Add(_gridEquipamentos);
        Controls.Add(painelBotoes);
        Controls.Add(lblInstrucao);
    }

    private void btnConfirmar_Click(object? sender, EventArgs e)
    {
        _gridEquipamentos.EndEdit();
        _selecionados.Clear();

        foreach (DataGridViewRow linha in _gridEquipamentos.Rows)
        {
            if (linha.Cells["Selecionar"].Value is not true || linha.Tag is not Equipamento equipamento)
                continue;

            if (!int.TryParse(Convert.ToString(linha.Cells["Quantidade"].Value), out var quantidade) || quantidade <= 0)
            {
                MessageBox.Show($"Informe uma quantidade válida para {equipamento.Nome}.", "Atenção",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                _selecionados.Clear();
                DialogResult = DialogResult.None;
                return;
            }

            _selecionados.Add(new ReservaEquipamento
            {
                Equipamento = equipamento,
                Quantidade = quantidade,
                Subtotal = equipamento.ValorLocacao * quantidade
            });
        }

        if (_selecionados.Count == 0)
        {
            MessageBox.Show("Marque pelo menos um equipamento.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.None;
        }
    }
}
