using EstudioApp.Base;
using EstudioApp.Models;
using EstudioDomain;
using EstudioService.Base;
using EstudioService.Validators;

namespace EstudioApp.Cadastros
{
    public partial class CadastroEquipamento : CadastroBase
    {
        private readonly IBaseService<Equipamento> _equipamentoService;
        private List<EquipamentoViewModel> _equipamentos = new();

        public CadastroEquipamento(IBaseService<Equipamento> equipamentoService)
        {
            _equipamentoService = equipamentoService;
            InitializeComponent();
        }

        private void PreencheObjeto(Equipamento equipamento)
        {
            equipamento.Nome = txtNome.Text;
            equipamento.Marca = txtMarca.Text;
            equipamento.ValorLocacao = nudValorLocacao.Value;
            equipamento.Status = cboStatus.SelectedItem?.ToString() ?? string.Empty;
        }

        private void PreencheTela(Equipamento equipamento)
        {
            txtNome.Text = equipamento.Nome;
            txtMarca.Text = equipamento.Marca;
            nudValorLocacao.Value = equipamento.ValorLocacao;
            cboStatus.SelectedItem = equipamento.Status;
        }

        protected override void Novo()
        {
            base.Novo();
            cboStatus.SelectedIndex = 0; // "Disponível"
        }

        protected override void Salvar()
        {
            try
            {
                if (IsEditMode)
                {
                    var id = Convert.ToInt32(txtId.Text);
                    var equipamento = _equipamentoService.ReadById<Equipamento>(id);
                    PreencheObjeto(equipamento);
                    _equipamentoService.Update<Equipamento, Equipamento, EquipamentoValidator>(equipamento);
                }
                else
                {
                    var equipamento = new Equipamento();
                    PreencheObjeto(equipamento);
                    _equipamentoService.Create<Equipamento, Equipamento, EquipamentoValidator>(equipamento);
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
                _equipamentoService.Delete(id);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void CarregaGrid()
        {
            _equipamentos = _equipamentoService.ReadAll<EquipamentoViewModel>().ToList();
            dataGridViewConsulta.DataSource = _equipamentos;

            var colunaNome = dataGridViewConsulta.Columns[nameof(EquipamentoViewModel.Nome)];
            if (colunaNome is not null)
                colunaNome.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            var colunaValor = dataGridViewConsulta.Columns[nameof(EquipamentoViewModel.ValorLocacao)];
            if (colunaValor is not null)
            {
                colunaValor.HeaderText = "Valor/Sessão";
                colunaValor.DefaultCellStyle.Format = "C2";
            }
        }

        protected override void CarregarRegistro(DataGridViewRow row)
        {
            var id = Convert.ToInt32(row.Cells["Id"].Value);
            var equipamento = _equipamentoService.ReadById<Equipamento>(id);

            txtId.Text = equipamento.Id.ToString();
            PreencheTela(equipamento);
        }
    }
}
