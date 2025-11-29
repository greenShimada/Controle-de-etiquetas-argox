using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace ImpressoraArgox
{
    public partial class TelaPrincipal : Form
    {
        private float _offsetX = 30f; 
        private float _offsetY = 40f;

        private Label lblValorX;
        private Label lblValorY;

        public TelaPrincipal()
        {
            InitializeComponent();

            this.Load += (s, e) => CriarControlesDeAjuste();

            textBoxTemplate.TextChanged += AtualizarPreviewAoVivo;
            cbTamanhoFonte.SelectedIndexChanged += AtualizarPreviewAoVivo;
            listBoxCm.SelectedIndexChanged += AtualizarPreviewAoVivo;
        }

        private void CriarControlesDeAjuste()
        {
            
            Control parentControl = btnImprimir.Parent ?? this;

            GroupBox gbAjustes = new GroupBox();
            gbAjustes.Text = "Ajuste Margem (X / Y)";
            gbAjustes.Size = new Size(250, 90);

            gbAjustes.Location = new Point(btnImprimir.Left, btnImprimir.Bottom + 10);

            gbAjustes.BackColor = Color.WhiteSmoke;

            Label lblX = new Label() { Text = "X (Esq):", Location = new Point(10, 25), AutoSize = true };
            Button btnMenosX = new Button() { Text = "-", Location = new Point(70, 20), Size = new Size(25, 23) };
            lblValorX = new Label() { Text = _offsetX.ToString(), Location = new Point(95, 20), Size = new Size(30, 23), TextAlign = ContentAlignment.MiddleCenter, Font = new Font(FontFamily.GenericSansSerif, 8, FontStyle.Bold) };
            Button btnMaisX = new Button() { Text = "+", Location = new Point(125, 20), Size = new Size(25, 23) };

            Label lblY = new Label() { Text = "Y (Topo):", Location = new Point(10, 55), AutoSize = true };
            Button btnMenosY = new Button() { Text = "-", Location = new Point(70, 50), Size = new Size(25, 23) };
            lblValorY = new Label() { Text = _offsetY.ToString(), Location = new Point(95, 50), Size = new Size(30, 23), TextAlign = ContentAlignment.MiddleCenter, Font = new Font(FontFamily.GenericSansSerif, 8, FontStyle.Bold) };
            Button btnMaisY = new Button() { Text = "+", Location = new Point(125, 50), Size = new Size(25, 23) };

            btnMenosX.Click += (s, e) => { _offsetX -= 1; AtualizarInterfaceOffset(); };
            btnMaisX.Click += (s, e) => { _offsetX += 1; AtualizarInterfaceOffset(); };
            btnMenosY.Click += (s, e) => { _offsetY -= 1; AtualizarInterfaceOffset(); };
            btnMaisY.Click += (s, e) => { _offsetY += 1; AtualizarInterfaceOffset(); };

            gbAjustes.Controls.AddRange(new Control[] { lblX, btnMenosX, lblValorX, btnMaisX, lblY, btnMenosY, lblValorY, btnMaisY });

            parentControl.Controls.Add(gbAjustes);
            gbAjustes.BringToFront();
        }

        private void AtualizarInterfaceOffset()
        {
            if (lblValorX != null) lblValorX.Text = _offsetX.ToString();
            if (lblValorY != null) lblValorY.Text = _offsetY.ToString();
            AtualizarPreviewAoVivo(null, null); 
        }

        private List<string> CalcularLinhasFinais(float larguraLimite, float fontSize, Graphics gMedicao)
        {
            string text = textBoxTemplate.Text ?? string.Empty;
            List<string> linhasFinais = new List<string>();

            using (Font font = new Font("Arial", fontSize))
            {
                string[] paragrafos = text.Replace("\r", "").Split('\n');

                foreach (var paragrafo in paragrafos)
                {
                    if (string.IsNullOrEmpty(paragrafo))
                    {
                        linhasFinais.Add(string.Empty);
                        continue;
                    }

                    string linhaAtual = "";
                    List<string> linhasDoParagrafo = new List<string>();

                    foreach (char ch in paragrafo)
                    {
                        string candidato = linhaAtual + ch;
                        if (gMedicao.MeasureString(candidato, font).Width > larguraLimite && linhaAtual.Length > 0)
                        {
                            linhasDoParagrafo.Add(linhaAtual);
                            linhaAtual = ch.ToString();
                        }
                        else
                        {
                            linhaAtual = candidato;
                        }
                    }
                    linhasDoParagrafo.Add(linhaAtual);

                    for (int i = 0; i < linhasDoParagrafo.Count; i++)
                    {
                        string linhaCrua = linhasDoParagrafo[i].Trim();
                        bool ehUltimaLinha = (i == linhasDoParagrafo.Count - 1);

                        if (!ehUltimaLinha && !string.IsNullOrWhiteSpace(linhaCrua) && linhaCrua.Contains(" "))
                        {
                            linhasFinais.Add(JustificarLinha(linhaCrua, larguraLimite, font, gMedicao));
                        }
                        else
                        {
                            linhasFinais.Add(linhaCrua);
                        }
                    }
                }
            }
            return linhasFinais;
        }

        private string JustificarLinha(string linha, float larguraAlvo, Font font, Graphics g)
        {
            string[] palavras = linha.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (palavras.Length <= 1) return linha;

            int[] espacos = new int[palavras.Length - 1];
            for (int k = 0; k < espacos.Length; k++) espacos[k] = 1;

            int slotAtual = 0;
            while (true)
            {
                string candidata = "";
                for (int k = 0; k < palavras.Length; k++)
                {
                    candidata += palavras[k];
                    if (k < palavras.Length - 1)
                    {
                        candidata += new string(' ', espacos[k]);
                    }
                }

                if (g.MeasureString(candidata, font).Width >= larguraAlvo)
                {
                    return candidata;
                }

                espacos[slotAtual]++;

                slotAtual++;
                if (slotAtual >= espacos.Length) slotAtual = 0;

                if (espacos[0] > 200) return candidata;
            }
        }

        private void AtualizarPreviewAoVivo(object sender, EventArgs e)
        {
            if (pbPreview.Image != null) pbPreview.Image.Dispose();

            float tam = 0;
            if (listBoxCm.SelectedItem != null)
            {
                string t = listBoxCm.SelectedItem.ToString();
                var m = System.Text.RegularExpressions.Regex.Match(t, @"([\d,]+)\s*cm");
                if (m.Success && double.TryParse(m.Groups[1].Value.Replace(',', '.'), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double v))
                    tam = (float)v;
            }
            if (tam == 0) return;

            float labelWidth = tam * 37;
            float availWidth = Math.Max(1f, labelWidth - _offsetX);

            float fontSize = 7f;
            if (cbTamanhoFonte.SelectedItem != null) float.TryParse(cbTamanhoFonte.SelectedItem.ToString(), out fontSize);

            Bitmap bmp = new Bitmap((int)Math.Ceiling(labelWidth + 50), 300);

            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.White);
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;

                using (Pen p = new Pen(Color.LightGray))
                {
                    g.DrawRectangle(p, 0, 0, labelWidth, 299);
                }

                using (Pen pGuide = new Pen(Color.Red))
                {
                    pGuide.DashStyle = System.Drawing.Drawing2D.DashStyle.Dot;
                    g.DrawLine(pGuide, _offsetX, 0, _offsetX, 300);
                    g.DrawLine(pGuide, 0, _offsetY, labelWidth, _offsetY);
                }

                List<string> linhas = CalcularLinhasFinais(availWidth, fontSize, g);

                using (Font f = new Font("Arial", fontSize))
                {
                    float drawY = _offsetY;
                    float lh = g.MeasureString("A", f).Height;

                    foreach (var l in linhas)
                    {
                        g.DrawString(l, f, Brushes.Black, _offsetX, drawY);
                        drawY += lh;
                    }
                }
            }

            pbPreview.Image = bmp;
        }

        private void btnImprimir_Click(object sender, EventArgs e)
        {
            float tam = 0;
            if (listBoxCm.SelectedItem != null)
            {
                string t = listBoxCm.SelectedItem.ToString();
                var m = System.Text.RegularExpressions.Regex.Match(t, @"([\d,]+)\s*cm");
                if (m.Success && double.TryParse(m.Groups[1].Value.Replace(',', '.'), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double v))
                    tam = (float)v;
            }

            float labelWidth = tam * 37;

            float x = _offsetX;
            float y = _offsetY;

            float availWidth = Math.Max(1f, labelWidth - x);

            float fontSize = 7f;
            if (cbTamanhoFonte.SelectedItem != null) float.TryParse(cbTamanhoFonte.SelectedItem.ToString(), out fontSize);

            List<string> finalLines;
            float alturaLinhaCalculada = 0f;

            using (Bitmap bmp = new Bitmap(1, 1))
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;
                finalLines = CalcularLinhasFinais(availWidth, fontSize, g);

                using (Font tempFont = new Font("Arial", fontSize))
                {
                    alturaLinhaCalculada = g.MeasureString("A", tempFont).Height;
                }
            }

            string impressoraPadraoFixa = "Argox OS-214 plus series PPLA";
            string impressoraSelecionada = cbImpressoras.SelectedItem?.ToString() ?? impressoraPadraoFixa;

            void RealizarImpressao(string nomeImpressora)
            {
                using (PrintDocument pd = new PrintDocument())
                {
                    pd.PrinterSettings.PrinterName = nomeImpressora;

                    if (!pd.PrinterSettings.IsValid)
                    {
                        throw new Exception($"A impressora '{nomeImpressora}' não é válida ou não foi encontrada.");
                    }

                    pd.PrintPage += (s, ev) =>
                    {
                        using (Font printFont = new Font("Arial", fontSize))
                        {
                            float drawX = x;
                            float drawY = y;

                            foreach (var line in finalLines)
                            {
                                ev.Graphics.DrawString(line, printFont, Brushes.Black, drawX, drawY);
                                drawY += alturaLinhaCalculada;
                            }
                        }
                    };

                    pd.Print();
                }
            }

            try
            {
                RealizarImpressao(impressoraSelecionada);
            }
            catch (Exception ex)
            {
                if (impressoraSelecionada == impressoraPadraoFixa)
                {
                    MessageBox.Show("Erro ao imprimir na Argox padrão: " + ex.Message);
                }
                else
                {
                    DialogResult dr = MessageBox.Show(
                        $"Erro na impressora '{impressoraSelecionada}'.\nErro: {ex.Message}\n\nDeseja tentar na impressora padrão ({impressoraPadraoFixa})?",
                        "Falha na Impressão",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);

                    if (dr == DialogResult.Yes)
                    {
                        try
                        {
                            RealizarImpressao(impressoraPadraoFixa);
                        }
                        catch (Exception exFinal)
                        {
                            MessageBox.Show("Também não foi possível imprimir na impressora padrão. " + exFinal.Message);
                        }
                    }
                }
            }
        }
        private void btnAbreTemplates_Click(object sender, EventArgs e)
        {
            Form f = new CadastroTemplate(this);
            f.StartPosition = FormStartPosition.CenterParent;
            f.Show(this);
        }

        private void TelaPrincipal_Load(object sender, EventArgs e)
        {
            listBoxCm.Items.Clear();
            listBoxCm.Items.Add("4 cm");
            listBoxCm.Items.Add("4,5 cm");
            listBoxCm.Items.Add("5 cm");
            listBoxCm.Items.Add("5,5 cm");
            listBoxCm.Items.Add("6 cm");
            listBoxCm.Items.Add("6,5 cm");
            listBoxCm.Items.Add("7 cm");
            listBoxCm.Items.Add("7,5 cm");
            listBoxCm.Items.Add("8 cm");
            listBoxCm.Items.Add("8,4 cm");
            listBoxCm.Items.Add("8,5 cm");
            listBoxCm.Items.Add("8,8 cm");
            listBoxCm.Items.Add("8,9 cm");
            listBoxCm.Items.Add("9,0 cm");
            listBoxCm.Items.Add("9,1 cm");
            listBoxCm.Items.Add("9,2 cm");
            listBoxCm.Items.Add("9,3 cm");
            listBoxCm.Items.Add("9,4 cm");
            listBoxCm.Items.Add("9,5 cm");
            listBoxCm.Items.Add("9,6 cm");
            listBoxCm.Items.Add("9,7 cm");
            listBoxCm.Items.Add("9,8 cm");
            listBoxCm.Items.Add("9,9 cm");
            listBoxCm.Items.Add("10 cm");

            listBoxCm.SelectedIndex = listBoxCm.Items.Count - 6;

            Templates.LoadTemplatesDisco();
            RefreshListBoxTemplates();
            CarregarImpressoras();
            CarregarTamanhosFonte();

            // Força a primeira atualização do preview
            AtualizarPreviewAoVivo(null, null);
        }

        private void CarregarTamanhosFonte()
        {
            cbTamanhoFonte.Items.Clear();
            for (int i = 6; i <= 12; i++)
            {
                cbTamanhoFonte.Items.Add(i);
            }
            cbTamanhoFonte.SelectedItem = 8;
        }

        private void CarregarImpressoras()
        {
            cbImpressoras.Items.Clear();

            foreach (string impressora in System.Drawing.Printing.PrinterSettings.InstalledPrinters)
            {
                cbImpressoras.Items.Add(impressora);
            }

            System.Drawing.Printing.PrinterSettings settings = new System.Drawing.Printing.PrinterSettings();
            if (cbImpressoras.Items.Contains(settings.PrinterName))
            {
                cbImpressoras.SelectedItem = settings.PrinterName;
            }
        }

        private void listBoxTemplates_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxTemplates.SelectedItem == null) return;

            string templateName = listBoxTemplates.SelectedItem.ToString();

            string? content = Templates.GetTemplateContent(templateName);
            if (content != null)
            {
                textBoxTemplate.Text = content;
            }
        }

        public void RefreshListBoxTemplates()
        {
            listBoxTemplates.Items.Clear();
            foreach (var nome in Templates.GetAllTemplateNames())
            {
                listBoxTemplates.Items.Add(nome);
            }

            if (listBoxTemplates.Items.Count > 0)
                listBoxTemplates.SelectedIndex = 0;
        }

        private void listBoxCm_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void label3_Click(object sender, EventArgs e)
        {
        }

        private void cbTamanhoFonte_SelectedIndexChanged(object sender, EventArgs e)
        {
        }
    }
}