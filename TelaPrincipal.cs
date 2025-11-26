using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace ImpressoraArgox
{
    public partial class TelaPrincipal : Form
    {
        public TelaPrincipal()
        {
            InitializeComponent();
        }
        private void btnImprimir_Click(object sender, EventArgs e)
        {
            float tam = 0;
            if (listBoxCm.SelectedItem != null)
            {
                string textoItem = listBoxCm.SelectedItem.ToString();
                var match = System.Text.RegularExpressions.Regex.Match(textoItem, @"([\d,]+)\s*cm");
                if (match.Success)
                {
                    if (double.TryParse(match.Groups[1].Value.Replace(',', '.'), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double valor))
                        tam = (float)valor;
                }
            }

            string text = textBoxTemplate.Text ?? string.Empty;
            float labelTotalWidth = tam * 37;
            float x = 30f;
            float y = 40f;
            float availWidth = Math.Max(0f, labelTotalWidth - x);

            float fontSize = 7f; 

            if (cbTamanhoFonte.SelectedItem != null)
            {
                float.TryParse(cbTamanhoFonte.SelectedItem.ToString(), out fontSize);
            }

            List<string> finalLines = new List<string>();

            using (Bitmap bmp = new Bitmap(1, 1))
            using (Graphics g = Graphics.FromImage(bmp))
            using (Font font = new Font("Arial", fontSize))
            {
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;
                string[] inputLines = text.Replace("\r", "").Split('\n');

                foreach (var inLine in inputLines)
                {
                    if (string.IsNullOrEmpty(inLine)) { finalLines.Add(string.Empty); continue; }

                    string currentLine = "";
                    foreach (char ch in inLine)
                    {
                        string candidate = currentLine + ch;
                        if (g.MeasureString(candidate, font).Width > availWidth && currentLine.Length > 0)
                        {
                            finalLines.Add(currentLine);
                            currentLine = ch.ToString();
                        }
                        else
                        {
                            currentLine = candidate;
                        }
                    }
                    finalLines.Add(currentLine);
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
                            float printLineHeight = ev.Graphics.MeasureString("A", printFont).Height;

                            foreach (var line in finalLines)
                            {
                                ev.Graphics.DrawString(line, printFont, Brushes.Black, drawX, drawY);
                                drawY += printLineHeight;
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
            }
        }
        private void ShowPreview(string title, string content)
        {
            using (Form preview = new Form())
            {
                preview.Text = title;
                preview.StartPosition = FormStartPosition.CenterParent;
                preview.Size = new Size(800, 600);

                TextBox tb = new TextBox();
                tb.Multiline = true;
                tb.ReadOnly = true;
                tb.ScrollBars = ScrollBars.Both;
                tb.WordWrap = false; 
                tb.Font = new Font("Consolas", 10); 
                tb.Dock = DockStyle.Fill;
                tb.Text = content;

                preview.Controls.Add(tb);

                Button btnSave = new Button() { Text = "Salvar preview", Dock = DockStyle.Bottom, Height = 30 };
                btnSave.Click += (s, e) =>
                {
                    using (SaveFileDialog sfd = new SaveFileDialog())
                    {
                        sfd.Filter = "Text file|*.txt|All files|*.*";
                        sfd.FileName = "etiqueta_preview.txt";
                        if (sfd.ShowDialog(preview) == DialogResult.OK)
                        {
                            System.IO.File.WriteAllText(sfd.FileName, content, System.Text.Encoding.UTF8);
                            MessageBox.Show("Salvo em: " + sfd.FileName, "Salvo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                };
                preview.Controls.Add(btnSave);

                preview.ShowDialog(this);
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
            listBoxCm.Items.Add("8,5 cm");
            listBoxCm.Items.Add("9 cm");
            listBoxCm.Items.Add("9,5 cm");
            listBoxCm.Items.Add("Etiqueta completa (10 cm)");

            listBoxCm.SelectedIndex = listBoxCm.Items.Count - 1;

            Templates.LoadTemplatesDisco();
            RefreshListBoxTemplates();
            CarregarImpressoras();
            CarregarTamanhosFonte();
        }
        private void CarregarTamanhosFonte()
        {
            cbTamanhoFonte.Items.Clear();
            for (int i = 6; i <= 12; i++)
            {
                cbTamanhoFonte.Items.Add(i);
            }
            cbTamanhoFonte.SelectedItem = 7;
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
    }
}
