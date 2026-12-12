using EstudioApp.Base;
using EstudioDomain;
using EstudioService.Base;
using EstudioService.Validators;

namespace EstudioApp.Cadastros
{
    public partial class CadastroEstiloMusical : CadastroBase
    {
        private readonly IBaseService<EstiloMusical> _estiloMusicalService;
        private List<EstiloMusical> _estilos = new();

        public CadastroEstiloMusical(IBaseService<EstiloMusical> estiloMusicalService)
        {
            _estiloMusicalService = estiloMusicalService;
            InitializeComponent();
        }

        private void PreencheObjeto(EstiloMusical estilo)
        {
            estilo.Nome = txtNome.Text;
        }

        private void PreencheTela(EstiloMusical estilo)
        {
            txtNome.Text = estilo.Nome;
        }

        protected override void Salvar()
        {
            try
            {
                if (IsEditMode)
                {
                    var id = Convert.ToInt32(txtId.Text);
                    var estilo = _estiloMusicalService.ReadById<EstiloMusical>(id);
                    PreencheObjeto(estilo);
                    _estiloMusicalService.Update<EstiloMusical, EstiloMusical, EstiloMusicalValidator>(estilo);
                }
                else
                {
                    var estilo = new EstiloMusical();
                    PreencheObjeto(estilo);
                    _estiloMusicalService.Create<EstiloMusical, EstiloMusical, EstiloMusicalValidator>(estilo);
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
                _estiloMusicalService.Delete(id);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void CarregaGrid()
        {
            _estilos = _estiloMusicalService.ReadAll<EstiloMusical>().ToList();
            dataGridViewConsulta.DataSource = _estilos;
            var colunaNome = dataGridViewConsulta.Columns[nameof(EstiloMusical.Nome)];
            if (colunaNome is not null)
                colunaNome.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        }

        protected override void CarregarRegistro(DataGridViewRow row)
        {
            var id = Convert.ToInt32(row.Cells[nameof(EstiloMusical.Id)].Value);
            var estilo = _estiloMusicalService.ReadById<EstiloMusical>(id);

            txtId.Text = estilo.Id.ToString();
            PreencheTela(estilo);
        }
    }
}
