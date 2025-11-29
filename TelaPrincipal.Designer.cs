namespace ImpressoraArgox
{
    partial class TelaPrincipal
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TelaPrincipal));
            btnImprimir = new Button();
            listBoxTemplates = new ComboBox();
            btnAbreTemplates = new Button();
            label1 = new Label();
            label2 = new Label();
            listBoxCm = new ComboBox();
            cbTamanhoFonte = new ComboBox();
            cbImpressoras = new ComboBox();
            label3 = new Label();
            label4 = new Label();
            pbPreview = new PictureBox();
            textBoxTemplate = new RichTextBox();
            ((System.ComponentModel.ISupportInitialize)pbPreview).BeginInit();
            SuspendLayout();
            // 
            // btnImprimir
            // 
            btnImprimir.Location = new Point(481, 319);
            btnImprimir.Name = "btnImprimir";
            btnImprimir.Size = new Size(187, 57);
            btnImprimir.TabIndex = 0;
            btnImprimir.Text = "Imprimir etiqueta";
            btnImprimir.UseVisualStyleBackColor = true;
            btnImprimir.Click += btnImprimir_Click;
            // 
            // listBoxTemplates
            // 
            listBoxTemplates.FormattingEnabled = true;
            listBoxTemplates.Location = new Point(481, 276);
            listBoxTemplates.Name = "listBoxTemplates";
            listBoxTemplates.Size = new Size(187, 23);
            listBoxTemplates.TabIndex = 2;
            listBoxTemplates.SelectedIndexChanged += listBoxTemplates_SelectedIndexChanged;
            // 
            // btnAbreTemplates
            // 
            btnAbreTemplates.Location = new Point(481, 12);
            btnAbreTemplates.Name = "btnAbreTemplates";
            btnAbreTemplates.Size = new Size(187, 23);
            btnAbreTemplates.TabIndex = 3;
            btnAbreTemplates.Text = "Alterar templates";
            btnAbreTemplates.UseVisualStyleBackColor = true;
            btnAbreTemplates.Click += btnAbreTemplates_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(481, 258);
            label1.Name = "label1";
            label1.Size = new Size(131, 15);
            label1.TabIndex = 4;
            label1.Text = "Selecione um template:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(481, 192);
            label2.Name = "label2";
            label2.Size = new Size(136, 15);
            label2.TabIndex = 5;
            label2.Text = "Tamanho limite do texto";
            // 
            // listBoxCm
            // 
            listBoxCm.FormattingEnabled = true;
            listBoxCm.Location = new Point(481, 210);
            listBoxCm.Name = "listBoxCm";
            listBoxCm.Size = new Size(187, 23);
            listBoxCm.TabIndex = 6;
            listBoxCm.SelectedIndexChanged += listBoxCm_SelectedIndexChanged;
            // 
            // cbTamanhoFonte
            // 
            cbTamanhoFonte.FormattingEnabled = true;
            cbTamanhoFonte.Location = new Point(481, 144);
            cbTamanhoFonte.Name = "cbTamanhoFonte";
            cbTamanhoFonte.Size = new Size(187, 23);
            cbTamanhoFonte.TabIndex = 7;
            cbTamanhoFonte.SelectedIndexChanged += cbTamanhoFonte_SelectedIndexChanged;
            // 
            // cbImpressoras
            // 
            cbImpressoras.DropDownStyle = ComboBoxStyle.DropDownList;
            cbImpressoras.FormattingEnabled = true;
            cbImpressoras.Location = new Point(481, 75);
            cbImpressoras.Name = "cbImpressoras";
            cbImpressoras.Size = new Size(187, 23);
            cbImpressoras.TabIndex = 8;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(481, 126);
            label3.Name = "label3";
            label3.Size = new Size(104, 15);
            label3.TabIndex = 9;
            label3.Text = "Tamanho da fonte";
            label3.Click += label3_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(481, 57);
            label4.Name = "label4";
            label4.Size = new Size(65, 15);
            label4.TabIndex = 10;
            label4.Text = "Impressora";
            // 
            // pbPreview
            // 
            pbPreview.BackColor = Color.FromArgb(255, 128, 128);
            pbPreview.BorderStyle = BorderStyle.FixedSingle;
            pbPreview.Location = new Point(12, 308);
            pbPreview.Name = "pbPreview";
            pbPreview.Size = new Size(463, 170);
            pbPreview.TabIndex = 11;
            pbPreview.TabStop = false;
            // 
            // textBoxTemplate
            // 
            textBoxTemplate.Location = new Point(12, 12);
            textBoxTemplate.Name = "textBoxTemplate";
            textBoxTemplate.Size = new Size(463, 287);
            textBoxTemplate.TabIndex = 12;
            textBoxTemplate.Text = "";
            // 
            // TelaPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(680, 490);
            Controls.Add(textBoxTemplate);
            Controls.Add(pbPreview);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(cbImpressoras);
            Controls.Add(cbTamanhoFonte);
            Controls.Add(listBoxCm);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnAbreTemplates);
            Controls.Add(listBoxTemplates);
            Controls.Add(btnImprimir);
            ForeColor = SystemColors.ControlText;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "TelaPrincipal";
            Text = "Etiquetas cartório Bucci";
            Load += TelaPrincipal_Load;
            ((System.ComponentModel.ISupportInitialize)pbPreview).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnImprimir;
        private ComboBox listBoxTemplates;
        private Button btnAbreTemplates;
        private Label label1;
        private Label label2;
        private ComboBox listBoxCm;
        private ComboBox cbTamanhoFonte;
        private ComboBox cbImpressoras;
        private Label label3;
        private Label label4;
        private PictureBox pbPreview;
        private RichTextBox textBoxTemplate;
    }
}
