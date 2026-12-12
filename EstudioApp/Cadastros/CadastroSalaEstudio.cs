using EstudioApp.Base;
using EstudioApp.Models;
using EstudioDomain;
using EstudioService.Base;
using EstudioService.Validators;


namespace EstudioApp.Cadastros
{
    public partial class CadastroSalaEstudio : CadastroBase
    {
        private readonly IBaseService<SalaEstudio> _salaEstudioService;
        private List<SalaEstudioViewModel> _salas = new();

        public CadastroSalaEstudio(IBaseService<SalaEstudio> salaEstudioService)
        {
            _salaEstudioService = salaEstudioService;
            InitializeComponent();
        }

        private void PreencheObjeto(SalaEstudio sala)
        {
            sala.Nome = txtNome.Text;
            sala.ValorHora = nudValorHora.Value;
            sala.CapacidadeMusicos = (int)nudCapacidade.Value;
        }

        private void PreencheTela(SalaEstudio sala)
        {
            txtNome.Text = sala.Nome;
            nudValorHora.Value = sala.ValorHora;
            nudCapacidade.Value = sala.CapacidadeMusicos;
        }

        protected override void Salvar()
        {
            try
            {
                if (IsEditMode)
                {
                    var id = Convert.ToInt32(txtId.Text);
                    var sala = _salaEstudioService.ReadById<SalaEstudio>(id);
                    PreencheObjeto(sala);
                    _salaEstudioService.Update<SalaEstudio, SalaEstudio, SalaEstudioValidator>(sala);
                }
                else
                {
                    var sala = new SalaEstudio();
                    PreencheObjeto(sala);
                    _salaEstudioService.Create<SalaEstudio, SalaEstudio, SalaEstudioValidator>(sala);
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
                _salaEstudioService.Delete(id);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void CarregaGrid()
        {
            _salas = _salaEstudioService.ReadAll<SalaEstudioViewModel>().ToList();
            dataGridViewConsulta.DataSource = _salas;

            var colunaNome = dataGridViewConsulta.Columns[nameof(SalaEstudioViewModel.Nome)];
            if (colunaNome is not null)
                colunaNome.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            var colunaValor = dataGridViewConsulta.Columns[nameof(SalaEstudioViewModel.ValorHora)];
            if (colunaValor is not null)
            {
                colunaValor.HeaderText = "Valor/Hora";
                colunaValor.DefaultCellStyle.Format = "C2";
            }

            var colunaCapacidade = dataGridViewConsulta.Columns[nameof(SalaEstudioViewModel.CapacidadeMusicos)];
            if (colunaCapacidade is not null)
                colunaCapacidade.HeaderText = "Capacidade (músicos)";
        }

        protected override void CarregarRegistro(DataGridViewRow row)
        {
            var id = Convert.ToInt32(row.Cells["Id"].Value);
            var sala = _salaEstudioService.ReadById<SalaEstudio>(id);

            txtId.Text = sala.Id.ToString();
            PreencheTela(sala);
        }
    }
}
