using EstudioApp.Cadastros;
using EstudioApp.Infra;
using Microsoft.Extensions.DependencyInjection;
using ReaLTaiizor.Forms;

namespace EstudioApp
{
    public partial class FormPrincipal : MaterialForm
    {
        public FormPrincipal()
        {
            InitializeComponent();
            ConfiguraFundo();
        }
        private void FormPrincipal_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.ApplicationExitCall)
            {
                e.Cancel = true;
            }
        }
        private Image? _fundoOriginal;

        // Coloca a imagem de fundo (tema musical) na área onde os formulários filhos (MDI) são exibidos.
        // O MdiClient não respeita o ImageLayout.Zoom (ele repete a imagem em "mosaico"),
        // por isso a imagem é redimensionada por código sempre que o tamanho da área muda.
        private void ConfiguraFundo()
        {
            var resources = new System.ComponentModel.ComponentResourceManager(typeof(FormPrincipal));
            _fundoOriginal = (Image?)resources.GetObject("fundoEstudio");

            foreach (Control controle in Controls)
            {
                if (controle is MdiClient mdiClient)
                {
                    mdiClient.BackColor = Color.FromArgb(24, 14, 48); // mesma cor das bordas da imagem
                    mdiClient.SizeChanged += (s, e) => AjustaFundo(mdiClient);
                    AjustaFundo(mdiClient);
                }
            }
        }

        private void AjustaFundo(MdiClient mdiClient)
        {
            if (_fundoOriginal is null || mdiClient.ClientSize.Width <= 0 || mdiClient.ClientSize.Height <= 0)
                return;

            // Escala a imagem para caber inteira na área, centralizada e sem distorcer
            var escala = Math.Min((float)mdiClient.ClientSize.Width / _fundoOriginal.Width,
                                  (float)mdiClient.ClientSize.Height / _fundoOriginal.Height);
            var largura = (int)(_fundoOriginal.Width * escala);
            var altura = (int)(_fundoOriginal.Height * escala);

            var fundo = new Bitmap(mdiClient.ClientSize.Width, mdiClient.ClientSize.Height);
            using (var g = Graphics.FromImage(fundo))
            {
                g.Clear(mdiClient.BackColor);
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.DrawImage(_fundoOriginal,
                    (fundo.Width - largura) / 2, (fundo.Height - altura) / 2, largura, altura);
            }

            var anterior = mdiClient.BackgroundImage;
            mdiClient.BackgroundImageLayout = ImageLayout.None;
            mdiClient.BackgroundImage = fundo;
            anterior?.Dispose();
        }
        private void ExibeFormulario<TFormulario>() where TFormulario : Form
        {
            // Cada formulário abre com seu próprio escopo (e seu próprio DbContext),
            // que é descartado quando o formulário é fechado.
            var escopo = ConfigureDI.ServiceProvider!.CreateScope();
            var cad = escopo.ServiceProvider.GetService<TFormulario>();
            if (cad != null && !cad.IsDisposed)
            {
                cad.FormClosed += (s, e) => escopo.Dispose();
                cad.MdiParent = this;
                cad.Show();
            }
            else
            {
                escopo.Dispose();
                MessageBox.Show($"Não foi possível abrir o formulário {typeof(TFormulario).Name}.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void clienteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ExibeFormulario<CadastroCliente>();
        }

        private void bandaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ExibeFormulario<CadastroBanda>();
        }

        private void estiloMusicalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ExibeFormulario<CadastroEstiloMusical>();
        }

        private void salaEstudioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ExibeFormulario<CadastroSalaEstudio>();
        }

        private void equipamentoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ExibeFormulario<CadastroEquipamento>();
        }

        private void reservaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ExibeFormulario<CadastroReserva>();
        }
    }
}
