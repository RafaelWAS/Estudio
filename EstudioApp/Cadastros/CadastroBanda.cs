using EstudioApp.Base;
using EstudioApp.Models;
using EstudioDomain;
using EstudioService.Base;
using EstudioService.Validators;

namespace EstudioApp.Cadastros
{
    public partial class CadastroBanda : CadastroBase
    {
        private readonly IBaseService<Banda> _bandaService;
        private readonly IBaseService<Cliente> _clienteService;
        private readonly IBaseService<EstiloMusical> _estiloMusicalService;
        private List<BandaViewModel> _bandas = new();
        private List<ClienteViewModel> _clientes = new();
        private List<EstiloMusicalViewModel> _estilos = new();

        public CadastroBanda(
            IBaseService<Banda> bandaService,
            IBaseService<Cliente> clienteService,
            IBaseService<EstiloMusical> estiloMusicalService)
        {
            _bandaService = bandaService;
            _clienteService = clienteService;
            _estiloMusicalService = estiloMusicalService;
            InitializeComponent();
            CarregaCombos();
        }

        private void CarregaCombos()
        {
            _clientes = _clienteService.ReadAll<ClienteViewModel>().ToList();
            cboCliente.DisplayMember = nameof(ClienteViewModel.Nome);
            cboCliente.ValueMember = nameof(ClienteViewModel.Id);
            cboCliente.DataSource = null;
            cboCliente.DataSource = _clientes;
            cboCliente.SelectedIndex = -1;

            _estilos = _estiloMusicalService.ReadAll<EstiloMusicalViewModel>().ToList();
            cboEstiloMusical.DisplayMember = nameof(EstiloMusicalViewModel.Nome);
            cboEstiloMusical.ValueMember = nameof(EstiloMusicalViewModel.Id);
            cboEstiloMusical.DataSource = null;
            cboEstiloMusical.DataSource = _estilos;
            cboEstiloMusical.SelectedIndex = -1;
        }

        private void PreencheObjeto(Banda banda)
        {
            banda.Nome = txtNome.Text;
            banda.AnoFormacao = Convert.ToInt32(nudAnoFormacao.Value);
            banda.Cliente = _clienteService.ReadById<Cliente>(Convert.ToInt32(cboCliente.SelectedValue));
            banda.EstiloMusical = _estiloMusicalService.ReadById<EstiloMusical>(Convert.ToInt32(cboEstiloMusical.SelectedValue));
        }

        private void PreencheTela(Banda banda)
        {
            txtNome.Text = banda.Nome;
            nudAnoFormacao.Value = banda.AnoFormacao;
            cboCliente.SelectedItem = _clientes.FirstOrDefault(c => c.Id == banda.Cliente?.Id);
            cboEstiloMusical.SelectedItem = _estilos.FirstOrDefault(e => e.Id == banda.EstiloMusical?.Id);
        }

        protected override void Novo()
        {
            // Recarrega os combos para exibir clientes/estilos cadastrados depois que a tela foi aberta
            CarregaCombos();
            base.Novo();
        }

        protected override void Salvar()
        {
            try
            {
                if (IsEditMode)
                {
                    var id = Convert.ToInt32(txtId.Text);
                    var banda = _bandaService.ReadById<Banda>(id);
                    PreencheObjeto(banda);
                    _bandaService.Update<Banda, Banda, BandaValidator>(banda);
                }
                else
                {
                    var banda = new Banda();
                    PreencheObjeto(banda);
                    _bandaService.Create<Banda, Banda, BandaValidator>(banda);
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
                _bandaService.Delete(id);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void CarregaGrid()
        {
            _bandas = _bandaService.ReadAll<BandaViewModel>().ToList();
            dataGridViewConsulta.DataSource = _bandas;

            var colunaNome = dataGridViewConsulta.Columns[nameof(BandaViewModel.Nome)];
            if (colunaNome is not null)
                colunaNome.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            var colunaClienteId = dataGridViewConsulta.Columns[nameof(BandaViewModel.ClienteId)];
            if (colunaClienteId is not null)
                colunaClienteId.Visible = false;

            var colunaEstiloId = dataGridViewConsulta.Columns[nameof(BandaViewModel.EstiloMusicalId)];
            if (colunaEstiloId is not null)
                colunaEstiloId.Visible = false;

            var colunaClienteNome = dataGridViewConsulta.Columns[nameof(BandaViewModel.ClienteNome)];
            if (colunaClienteNome is not null)
                colunaClienteNome.HeaderText = "Responsável";

            var colunaEstiloNome = dataGridViewConsulta.Columns[nameof(BandaViewModel.EstiloMusicalNome)];
            if (colunaEstiloNome is not null)
                colunaEstiloNome.HeaderText = "Estilo Musical";
        }

        protected override void CarregarRegistro(DataGridViewRow row)
        {
            var id = Convert.ToInt32(row.Cells["Id"].Value);
            var banda = _bandaService.ReadById<Banda>(id);

            txtId.Text = banda.Id.ToString();
            PreencheTela(banda);
        }
    }
}
