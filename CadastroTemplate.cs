using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using TemplateDict = System.Collections.Generic.Dictionary<string, string>;

namespace ImpressoraArgox
{
    public partial class CadastroTemplate : Form
    {
        private TelaPrincipal _TelaPrincipal;
        private string oldTemplateName;
        public CadastroTemplate(TelaPrincipal telaPrincipal)
        {
            InitializeComponent();
            _TelaPrincipal = telaPrincipal;
            this.FormClosed += CadastroTemplate_FormClosed;
        }

        private void CadastroTemplate_Load(object sender, EventArgs e)
        {
            Templates.LoadTemplatesDisco();
            if (Templates.IsEmpty())
            {
                Templates.CreateTemplateFileExample();
            }
            RefreshListView();
        }

        private void RefreshListView()
        {
            listViewTemplates.Items.Clear();
            foreach (var nome in Templates.GetAllTemplateNames())
            {
                listViewTemplates.Items.Add(nome);
            }
        }


        private void listViewTemplates_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listViewTemplates.SelectedItems.Count == 0) return;

            ListViewItem item = listViewTemplates.SelectedItems[0];
            string templateName = item.Text;
            oldTemplateName = templateName;

            string? content = Templates.GetTemplateContent(templateName);
            if (content != null)
            {
                textBoxNomeTemplate.Text = templateName;
                textBoxTemplateAlt.Text = content;
            }
        }


        private void textBoxTemplateAlt_TextChanged(object sender, EventArgs e)
        {
            if (listViewTemplates.SelectedItems.Count == 0) return;

            string templateName = listViewTemplates.SelectedItems[0].Text;
            Templates.SetTemplateContent(templateName, textBoxTemplateAlt.Text);
        }


        private void textBoxNomeTemplate_Leave(object sender, EventArgs e)
        {
            if (listViewTemplates.SelectedItems.Count == 0) return;

            string oldName = listViewTemplates.SelectedItems[0].Text;
            string newName = textBoxNomeTemplate.Text.Trim();

            if (newName != oldName)
            {
                // tenta renomear (retorna false se já existir)
                if (Templates.ChangeTemplateName(newName, oldName))
                {
                    RefreshListView();
                    listViewTemplates.Items.Cast<ListViewItem>().First(i => i.Text == newName).Selected = true;
                }
                else
                {
                    MessageBox.Show("Não foi possível renomear. Já existe um template com este nome ou nome inválido.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    // restaura o nome antigo no textbox
                    textBoxNomeTemplate.Text = oldName;
                }
            }
        }


        private void btnNovoTemplate_Click(object sender, EventArgs e)
        {
            int i = 1;
            string placeholder = "Template Novo ";
            string tentativa = placeholder + i;

            while (Templates.TemplateExist(tentativa))
            {
                i++;
                tentativa = placeholder + i;
            }

            // garante que o AddTemplate não sobrescreva
            Templates.AddTemplate(tentativa, "Adicione o conteúdo aqui!");
            RefreshListView();
            listViewTemplates.Items.Cast<ListViewItem>().First(i2 => i2.Text == tentativa).Selected = true;
        }


        private void btnExcluirTemplate_Click(object sender, EventArgs e)
        {
            if (listViewTemplates.SelectedItems.Count == 0) return;

            int indexAntigo = listViewTemplates.SelectedItems[0].Index;

            string templateName = listViewTemplates.SelectedItems[0].Text;
            Templates.DeleteTemplate(templateName);

            RefreshListView(); 

            if (Templates.IsEmpty())
            {
                textBoxTemplateAlt.Text = "";
                textBoxNomeTemplate.Text = "";
                return;
            }

            int novoIndex = indexAntigo;
            if (novoIndex >= listViewTemplates.Items.Count)
                novoIndex = listViewTemplates.Items.Count - 1;

            listViewTemplates.Items[novoIndex].Selected = true;
            listViewTemplates.Select();
        }



        private void btnSalvarTemplate_Click(object sender, EventArgs e)
        {
            // salva e substitui a memoria pelo disco
            Templates.Salvar();
            Templates.OverrideWithDiskData();
            RefreshListView();         
        }

        private void CadastroTemplate_FormClosed(object sender, FormClosedEventArgs e)
        {
            // quando fechar ele atualiza o box da tela principal com as mudancas
            if (Templates.IsEmpty())
            {
                Templates.CreateTemplateFileExample();
            }
            _TelaPrincipal.RefreshListBoxTemplates();
        }

        private void CadastroTemplate_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!Templates.CompareTemplates())
            {
                DialogResult res = MessageBox.Show(
                    "Existem mudanças não salvas, deseja salvar?",
                    "Confirmação",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (res == DialogResult.Yes)
                {
                    Templates.Salvar();
                    Templates.OverrideWithDiskData();
                    return;
                }
                Templates.OverrideWithDiskData();
            }
            
        }

        
        private void textBoxNomeTemplate_TextChanged(object sender, EventArgs e)
        {
            // atualiza o nome do template
            string newName = textBoxNomeTemplate.Text.Trim();
            Templates.UpdateTemplateName(oldTemplateName, newName);
            oldTemplateName = newName; // atualiza o nome atual
        }

        private void textBoxTemplateAlt_TextChanged_1(object sender, EventArgs e)
        {
            // atualiza o conteúdo
            string content = textBoxTemplateAlt.Text;
            Templates.UpdateTemplateContent(textBoxNomeTemplate.Text.Trim(), content);
        }
    }
}
