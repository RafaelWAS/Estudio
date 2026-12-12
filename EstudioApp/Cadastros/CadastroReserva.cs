using EstudioApp.Base;
using EstudioApp.Models;
using EstudioDomain;
using EstudioService.Base;
using EstudioService.Validators;

namespace EstudioApp.Cadastros
{
    public partial class CadastroReserva : CadastroBase
    {
        private readonly IBaseService<Reserva> _reservaService;
        private readonly IBaseService<Banda> _bandaService;
        private readonly IBaseService<SalaEstudio> _salaEstudioService;
        private readonly IBaseService<Equipamento> _equipamentoService;
        private List<ReservaViewModel> _reservas = new();
        private List<BandaViewModel> _bandas = new();
        private List<SalaEstudioViewModel> _salas = new();
        private List<ReservaEquipamento> _itens = new();

        public CadastroReserva(
            IBaseService<Reserva> reservaService,
            IBaseService<Banda> bandaService,
            IBaseService<SalaEstudio> salaEstudioService,
            IBaseService<Equipamento> equipamentoService)
        {
            _reservaService = reservaService;
            _bandaService = bandaService;
            _salaEstudioService = salaEstudioService;
            _equipamentoService = equipamentoService;
            InitializeComponent();

            ConfiguraGrid();
            cboBanda.SelectedIndexChanged += cboBanda_SelectedIndexChanged;
            cboSalaEstudio.SelectedIndexChanged += cboSalaEstudio_SelectedIndexChanged;
            dtpHoraInicio.ValueChanged += dtpHorario_ValueChanged;
            dtpHoraFim.ValueChanged += dtpHorario_ValueChanged;
            btnAdicionar.Click += btnAdicionar_Click;
            btnRemover.Click += btnRemover_Click;
            dataGridViewEquipamentos.CellValueChanged += dataGridViewEquipamentos_CellValueChanged;
            dataGridViewEquipamentos.CellFormatting += dataGridViewEquipamentos_CellFormatting;
            dataGridViewEquipamentos.DataError += dataGridViewEquipamentos_DataError;
            dataGridViewEquipamentos.RowsRemoved += dataGridViewEquipamentos_RowsRemoved;
            CarregaCombos();
            ValoresIniciais();
        }

        private void ConfiguraGrid()
        {
            dataGridViewEquipamentos.AutoGenerateColumns = false;
            dataGridViewEquipamentos.AllowUserToAddRows = false;
            dataGridViewEquipamentos.AllowUserToDeleteRows = false;
            dataGridViewEquipamentos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewEquipamentos.MultiSelect = false;
            dataGridViewEquipamentos.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewEquipamentos.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewEquipamentos.Columns.Clear();

            dataGridViewEquipamentos.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Equipamento",
                Name = "Equipamento",
                ReadOnly = true,
                ValueType = typeof(string),
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });
            dataGridViewEquipamentos.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Marca",
                Name = "Marca",
                ReadOnly = true,
                ValueType = typeof(string)
            });
            dataGridViewEquipamentos.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(ReservaEquipamento.Quantidade),
                HeaderText = "Qtd.",
                Name = nameof(ReservaEquipamento.Quantidade),
                Width = 60
            });
            dataGridViewEquipamentos.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Valor/Sessão",
                Name = "ValorSessao",
                ReadOnly = true,
                ValueType = typeof(string)
            });
            dataGridViewEquipamentos.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Subtotal",
                Name = "Subtotal",
                ReadOnly = true,
                ValueType = typeof(string)
            });
        }

        private void CarregaCombos()
        {
            _bandas = _bandaService.ReadAll<BandaViewModel>().ToList();
            cboBanda.DisplayMember = nameof(BandaViewModel.Nome);
            cboBanda.ValueMember = nameof(BandaViewModel.Id);
            cboBanda.DataSource = null;
            cboBanda.DataSource = _bandas;
            cboBanda.SelectedIndex = -1;

            _salas = _salaEstudioService.ReadAll<SalaEstudioViewModel>().ToList();
            cboSalaEstudio.DisplayMember = nameof(SalaEstudioViewModel.Nome);
            cboSalaEstudio.ValueMember = nameof(SalaEstudioViewModel.Id);
            cboSalaEstudio.DataSource = null;
            cboSalaEstudio.DataSource = _salas;
            cboSalaEstudio.SelectedIndex = -1;
        }

        private void ValoresIniciais()
        {
            dtpData.Value = DateTime.Today;
            dtpHoraInicio.Value = DateTime.Today.AddHours(19);
            dtpHoraFim.Value = DateTime.Today.AddHours(21);
            AtualizaValorTotal();
        }

        private void cboBanda_SelectedIndexChanged(object? sender, EventArgs e)
        {
            txtCliente.Text = cboBanda.SelectedItem is BandaViewModel banda ? banda.ClienteNome : string.Empty;
        }

        private void cboSalaEstudio_SelectedIndexChanged(object? sender, EventArgs e)
        {
            AtualizaValorTotal();
        }

        private void dtpHorario_ValueChanged(object? sender, EventArgs e)
        {
            AtualizaValorTotal();
        }

        private void btnAdicionar_Click(object? sender, EventArgs e)
        {
            try
            {
                // Só equipamentos "Disponível" (status do cadastro de equipamento) que ainda não estão na reserva
                var equipamentos = _equipamentoService.ReadAll<Equipamento>()
                    .Where(eq => eq.Status == "Disponível" && !_itens.Any(item => item.Equipamento?.Id == eq.Id))
                    .ToList();

                if (equipamentos.Count == 0)
                {
                    MessageBox.Show("Não há equipamentos disponíveis para adicionar.", "Atenção",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                using var formularioEquipamentos = new SelecaoEquipamentosForm(equipamentos);
                if (formularioEquipamentos.ShowDialog(this) != DialogResult.OK)
                    return;

                _itens.AddRange(formularioEquipamentos.ItensSelecionados);
                AtualizaGrid();
                AtualizaValorTotal();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro ao carregar os equipamentos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRemover_Click(object? sender, EventArgs e)
        {
            if (dataGridViewEquipamentos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecione um equipamento para remover.", "Atenção",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var item = dataGridViewEquipamentos.SelectedRows[0].DataBoundItem as ReservaEquipamento;
            if (item is not null)
                _itens.Remove(item);

            AtualizaGrid();
            AtualizaValorTotal();
        }

        private void dataGridViewEquipamentos_CellValueChanged(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                AtualizaValorTotal();
        }

        private void dataGridViewEquipamentos_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (dataGridViewEquipamentos.Rows[e.RowIndex].DataBoundItem is not ReservaEquipamento item)
                return;

            switch (dataGridViewEquipamentos.Columns[e.ColumnIndex].Name)
            {
                case "Equipamento":
                    e.Value = item.Equipamento?.Nome;
                    e.FormattingApplied = true;
                    break;
                case "Marca":
                    e.Value = item.Equipamento?.Marca;
                    e.FormattingApplied = true;
                    break;
                case "ValorSessao":
                    e.Value = (item.Equipamento?.ValorLocacao ?? 0).ToString("C2");
                    e.FormattingApplied = true;
                    break;
                case "Subtotal":
                    e.Value = SubtotalItem(item).ToString("C2");
                    e.FormattingApplied = true;
                    break;
            }
        }

        private void dataGridViewEquipamentos_DataError(object? sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
        }

        private void dataGridViewEquipamentos_RowsRemoved(object? sender, DataGridViewRowsRemovedEventArgs e)
        {
            AtualizaValorTotal();
        }

        private void AtualizaGrid()
        {
            dataGridViewEquipamentos.DataSource = null;
            dataGridViewEquipamentos.DataSource = _itens;
            txtQuantidade.Text = _itens.Count.ToString();
        }

        // Valor da locação por sessão x quantidade
        private static decimal SubtotalItem(ReservaEquipamento item)
        {
            return (item.Equipamento?.ValorLocacao ?? 0) * item.Quantidade;
        }

        private static TimeSpan HoraMinuto(DateTimePicker picker)
        {
            return new TimeSpan(picker.Value.Hour, picker.Value.Minute, 0);
        }

        private decimal HorasReserva
        {
            get
            {
                var duracao = HoraMinuto(dtpHoraFim) - HoraMinuto(dtpHoraInicio);
                return duracao > TimeSpan.Zero ? (decimal)duracao.TotalMinutes / 60m : 0;
            }
        }

        private decimal ValorSala
        {
            get
            {
                var valorHora = cboSalaEstudio.SelectedItem is SalaEstudioViewModel sala ? sala.ValorHora : 0;
                return Math.Round(valorHora * HorasReserva, 2);
            }
        }

        private void AtualizaValorTotal()
        {
            txtDuracao.Text = HorasReserva.ToString("N2") + " h";
            txtValorSala.Text = ValorSala.ToString("N2");
            txtValorTotal.Text = (ValorSala + _itens.Sum(item => SubtotalItem(item))).ToString("N2");
        }

        // A sala não pode ter duas reservas no mesmo dia com horários sobrepostos.
        // Usa os valores da tela (antes de preencher a entidade) para não interferir nos itens já carregados.
        private void ValidaConflitoHorario()
        {
            if (cboSalaEstudio.SelectedItem is not SalaEstudioViewModel sala)
                return;

            var idReserva = IsEditMode ? Convert.ToInt32(txtId.Text) : 0;
            var data = dtpData.Value.Date;
            var inicio = HoraMinuto(dtpHoraInicio);
            var fim = HoraMinuto(dtpHoraFim);

            var conflito = _reservaService.ReadAll<ReservaViewModel>().Any(r =>
                r.Id != idReserva &&
                r.SalaEstudioId == sala.Id &&
                r.Data.Date == data &&
                r.HoraInicio < fim &&
                r.HoraFim > inicio);

            if (conflito)
                throw new InvalidOperationException("A sala já está reservada neste horário!");
        }

        private void PreencheObjeto(Reserva reserva)
        {
            dataGridViewEquipamentos.EndEdit();
            reserva.Banda = _bandaService.ReadById<Banda>(Convert.ToInt32(cboBanda.SelectedValue));
            reserva.SalaEstudio = _salaEstudioService.ReadById<SalaEstudio>(Convert.ToInt32(cboSalaEstudio.SelectedValue));
            reserva.Data = dtpData.Value.Date;
            reserva.HoraInicio = HoraMinuto(dtpHoraInicio);
            reserva.HoraFim = HoraMinuto(dtpHoraFim);

            foreach (var item in _itens)
                item.Subtotal = SubtotalItem(item);

            // Troca os itens mantendo a mesma lista da entidade
            reserva.ReservaEquipamentos.Clear();
            reserva.ReservaEquipamentos.AddRange(_itens);
            reserva.ValorTotal = ValorSala + _itens.Sum(item => item.Subtotal);
        }

        private void PreencheTela(Reserva reserva)
        {
            cboBanda.SelectedItem = _bandas.FirstOrDefault(b => b.Id == reserva.Banda?.Id);
            cboSalaEstudio.SelectedItem = _salas.FirstOrDefault(s => s.Id == reserva.SalaEstudio?.Id);
            dtpData.Value = reserva.Data;
            dtpHoraInicio.Value = DateTime.Today.Add(reserva.HoraInicio);
            dtpHoraFim.Value = DateTime.Today.Add(reserva.HoraFim);
            // Trabalha numa cópia: se o usuário cancelar, a entidade não é alterada
            _itens = reserva.ReservaEquipamentos.ToList();
            AtualizaGrid();
            AtualizaValorTotal();
        }

        protected override void Novo()
        {
            // Recarrega os combos para exibir bandas/salas cadastradas depois que a tela foi aberta
            CarregaCombos();
            base.Novo();
            _itens = new List<ReservaEquipamento>();
            AtualizaGrid();
            ValoresIniciais();
        }

        protected override void Salvar()
        {
            try
            {
                ValidaConflitoHorario();

                if (IsEditMode)
                {
                    var reserva = _reservaService.ReadById<Reserva>(Convert.ToInt32(txtId.Text));
                    PreencheObjeto(reserva);
                    _reservaService.Update<Reserva, Reserva, ReservaValidator>(reserva);
                }
                else
                {
                    var reserva = new Reserva();
                    PreencheObjeto(reserva);
                    _reservaService.Create<Reserva, Reserva, ReservaValidator>(reserva);
                }

                tabControlCadastro.SelectedIndex = 1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void Deletar(int id)
        {
            try
            {
                _reservaService.Delete(id);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void CarregaGrid()
        {
            _reservas = _reservaService.ReadAll<ReservaViewModel>()
                .OrderByDescending(r => r.Data)
                .ThenBy(r => r.HoraInicio)
                .ToList();
            dataGridViewConsulta.DataSource = _reservas;

            var colunaBandaId = dataGridViewConsulta.Columns[nameof(ReservaViewModel.BandaId)];
            if (colunaBandaId is not null)
                colunaBandaId.Visible = false;

            var colunaSalaId = dataGridViewConsulta.Columns[nameof(ReservaViewModel.SalaEstudioId)];
            if (colunaSalaId is not null)
                colunaSalaId.Visible = false;

            var colunaBanda = dataGridViewConsulta.Columns[nameof(ReservaViewModel.BandaNome)];
            if (colunaBanda is not null)
            {
                colunaBanda.HeaderText = "Banda";
                colunaBanda.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }

            var colunaSala = dataGridViewConsulta.Columns[nameof(ReservaViewModel.SalaEstudioNome)];
            if (colunaSala is not null)
                colunaSala.HeaderText = "Sala";

            var colunaData = dataGridViewConsulta.Columns[nameof(ReservaViewModel.Data)];
            if (colunaData is not null)
                colunaData.DefaultCellStyle.Format = "dd/MM/yyyy";

            var colunaInicio = dataGridViewConsulta.Columns[nameof(ReservaViewModel.HoraInicio)];
            if (colunaInicio is not null)
            {
                colunaInicio.HeaderText = "Início";
                colunaInicio.DefaultCellStyle.Format = @"hh\:mm";
            }

            var colunaFim = dataGridViewConsulta.Columns[nameof(ReservaViewModel.HoraFim)];
            if (colunaFim is not null)
            {
                colunaFim.HeaderText = "Fim";
                colunaFim.DefaultCellStyle.Format = @"hh\:mm";
            }

            var colunaValor = dataGridViewConsulta.Columns[nameof(ReservaViewModel.ValorTotal)];
            if (colunaValor is not null)
            {
                colunaValor.HeaderText = "Valor Total";
                colunaValor.DefaultCellStyle.Format = "C2";
            }
        }

        protected override void CarregarRegistro(DataGridViewRow row)
        {
            var id = Convert.ToInt32(row.Cells[nameof(ReservaViewModel.Id)].Value);
            var reserva = _reservaService.ReadById<Reserva>(id);
            txtId.Text = reserva.Id.ToString();
            PreencheTela(reserva);
        }
    }
}
