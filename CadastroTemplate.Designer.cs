namespace ImpressoraArgox
{
    partial class CadastroTemplate
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CadastroTemplate));
            listViewTemplates = new ListView();
            btnNovoTemplate = new Button();
            btnExcluirTemplate = new Button();
            textBoxTemplateAlt = new TextBox();
            textBoxNomeTemplate = new TextBox();
            label1 = new Label();
            btnSalvarTemplate = new Button();
            SuspendLayout();
            // 
            // listViewTemplates
            // 
            listViewTemplates.Location = new Point(12, 12);
            listViewTemplates.MultiSelect = false;
            listViewTemplates.Name = "listViewTemplates";
            listViewTemplates.Size = new Size(99, 285);
            listViewTemplates.TabIndex = 6;
            listViewTemplates.UseCompatibleStateImageBehavior = false;
            listViewTemplates.View = View.List;
            listViewTemplates.SelectedIndexChanged += listViewTemplates_SelectedIndexChanged;
            // 
            // btnNovoTemplate
            // 
            btnNovoTemplate.Location = new Point(12, 319);
            btnNovoTemplate.Name = "btnNovoTemplate";
            btnNovoTemplate.Size = new Size(99, 25);
            btnNovoTemplate.TabIndex = 7;
            btnNovoTemplate.Text = "Novo template";
            btnNovoTemplate.UseVisualStyleBackColor = true;
            btnNovoTemplate.Click += btnNovoTemplate_Click;
            // 
            // btnExcluirTemplate
            // 
            btnExcluirTemplate.BackColor = Color.IndianRed;
            btnExcluirTemplate.ForeColor = SystemColors.ControlLightLight;
            btnExcluirTemplate.Location = new Point(166, 303);
            btnExcluirTemplate.Name = "btnExcluirTemplate";
            btnExcluirTemplate.Size = new Size(115, 41);
            btnExcluirTemplate.TabIndex = 8;
            btnExcluirTemplate.Text = "EXCLUIR TEMPLATE";
            btnExcluirTemplate.UseVisualStyleBackColor = false;
            btnExcluirTemplate.Click += btnExcluirTemplate_Click;
            // 
            // textBoxTemplateAlt
            // 
            textBoxTemplateAlt.Location = new Point(166, 32);
            textBoxTemplateAlt.Multiline = true;
            textBoxTemplateAlt.Name = "textBoxTemplateAlt";
            textBoxTemplateAlt.Size = new Size(358, 265);
            textBoxTemplateAlt.TabIndex = 9;
            textBoxTemplateAlt.TextChanged += textBoxTemplateAlt_TextChanged_1;
            // 
            // textBoxNomeTemplate
            // 
            textBoxNomeTemplate.Location = new Point(347, 6);
            textBoxNomeTemplate.Name = "textBoxNomeTemplate";
            textBoxNomeTemplate.Size = new Size(177, 23);
            textBoxNomeTemplate.TabIndex = 10;
            textBoxNomeTemplate.TextChanged += textBoxNomeTemplate_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(166, 12);
            label1.Name = "label1";
            label1.Size = new Size(110, 15);
            label1.TabIndex = 11;
            label1.Text = "Nome do template:";
            // 
            // btnSalvarTemplate
            // 
            btnSalvarTemplate.Location = new Point(426, 303);
            btnSalvarTemplate.Name = "btnSalvarTemplate";
            btnSalvarTemplate.Size = new Size(99, 41);
            btnSalvarTemplate.TabIndex = 12;
            btnSalvarTemplate.Text = "Salvar";
            btnSalvarTemplate.UseVisualStyleBackColor = true;
            btnSalvarTemplate.Click += btnSalvarTemplate_Click;
            // 
            // CadastroTemplate
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(537, 351);
            Controls.Add(btnSalvarTemplate);
            Controls.Add(label1);
            Controls.Add(textBoxNomeTemplate);
            Controls.Add(textBoxTemplateAlt);
            Controls.Add(btnExcluirTemplate);
            Controls.Add(btnNovoTemplate);
            Controls.Add(listViewTemplates);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "CadastroTemplate";
            Text = "CadastroTemplate";
            FormClosing += CadastroTemplate_FormClosing;
            FormClosed += CadastroTemplate_FormClosed;
            Load += CadastroTemplate_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private ListView listViewTemplates;
        private Button btnNovoTemplate;
        private Button btnExcluirTemplate;
        private TextBox textBoxTemplateAlt;
        private TextBox textBoxNomeTemplate;
        private Label label1;
        private Button btnSalvarTemplate;
    }
}