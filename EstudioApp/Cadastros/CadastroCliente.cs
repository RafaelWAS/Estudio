using EstudioApp.Base;
using EstudioApp.Models;
using EstudioDomain;
using EstudioService.Base;
using EstudioService.Validators;

namespace EstudioApp.Cadastros
{
    public partial class CadastroCliente : CadastroBase
    {
        private readonly IBaseService<Cliente> _clienteService;
        private List<ClienteViewModel> _clientes = new();

        public CadastroCliente(IBaseService<Cliente> clienteService)
        {
            _clienteService = clienteService;
            InitializeComponent();
        }

        private void PreencheObjeto(Cliente cliente)
        {
            cliente.Nome = txtNome.Text;
            cliente.CPF = txtCpf.Text;
            cliente.Telefone = txtTelefone.Text;
            cliente.Email = txtEmail.Text;
        }

        private void PreencheTela(Cliente cliente)
        {
            txtNome.Text = cliente.Nome;
            txtCpf.Text = cliente.CPF;
            txtTelefone.Text = cliente.Telefone;
            txtEmail.Text = cliente.Email;
        }

        protected override void Salvar()
        {
            try
            {
                if (IsEditMode)
                {
                    var id = Convert.ToInt32(txtId.Text);
                    var cliente = _clienteService.ReadById<Cliente>(id);
                    PreencheObjeto(cliente);
                    _clienteService.Update<Cliente, Cliente, ClienteValidator>(cliente);
                }
                else
                {
                    var cliente = new Cliente();
                    PreencheObjeto(cliente);
                    _clienteService.Create<Cliente, Cliente, ClienteValidator>(cliente);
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
                _clienteService.Delete(id);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void CarregaGrid()
        {
            _clientes = _clienteService.ReadAll<ClienteViewModel>().ToList();
            dataGridViewConsulta.DataSource = _clientes;

            var colunaNome = dataGridViewConsulta.Columns[nameof(ClienteViewModel.Nome)];
            if (colunaNome is not null)
                colunaNome.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        }

        protected override void CarregarRegistro(DataGridViewRow row)
        {
            var id = Convert.ToInt32(row.Cells["Id"].Value);
            var cliente = _clienteService.ReadById<Cliente>(id);

            txtId.Text = cliente.Id.ToString();
            PreencheTela(cliente);
        }
    }
}
