namespace ConsultaCadastro
{
    partial class Consulta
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
            lbltext = new Label();
            button1 = new Button();
            button2 = new Button();
            groupBox1 = new GroupBox();
            PbConsultaDFe = new ProgressBar();
            button5 = new Button();
            button4 = new Button();
            button3 = new Button();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // lbltext
            // 
            lbltext.AutoSize = true;
            lbltext.Location = new Point(142, 122);
            lbltext.Name = "lbltext";
            lbltext.Size = new Size(12, 15);
            lbltext.TabIndex = 1;
            lbltext.Text = "-";
            // 
            // button1
            // 
            button1.Location = new Point(17, 43);
            button1.Name = "button1";
            button1.Size = new Size(137, 23);
            button1.TabIndex = 2;
            button1.Text = "Consulta Status";
            button1.UseVisualStyleBackColor = true;
            button1.Click += ConsultaStatusNFe;
            // 
            // button2
            // 
            button2.Location = new Point(17, 72);
            button2.Name = "button2";
            button2.Size = new Size(137, 23);
            button2.TabIndex = 3;
            button2.Text = "Consulta Situação";
            button2.UseVisualStyleBackColor = true;
            button2.Click += ConsultaSituaçaoNFe;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(PbConsultaDFe);
            groupBox1.Controls.Add(button5);
            groupBox1.Controls.Add(button4);
            groupBox1.Controls.Add(button3);
            groupBox1.Controls.Add(button2);
            groupBox1.Controls.Add(button1);
            groupBox1.Controls.Add(lbltext);
            groupBox1.ForeColor = SystemColors.ControlText;
            groupBox1.Location = new Point(10, 10);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(262, 295);
            groupBox1.TabIndex = 4;
            groupBox1.TabStop = false;
            groupBox1.Text = "NFe";
            // 
            // PbConsultaDFe
            // 
            PbConsultaDFe.Location = new Point(17, 204);
            PbConsultaDFe.Name = "PbConsultaDFe";
            PbConsultaDFe.Size = new Size(225, 23);
            PbConsultaDFe.TabIndex = 5;
            // 
            // button5
            // 
            button5.Location = new Point(17, 245);
            button5.Name = "button5";
            button5.Size = new Size(225, 23);
            button5.TabIndex = 6;
            button5.Text = "Manifestação do destinatário";
            button5.UseVisualStyleBackColor = true;
            button5.Click += BtnManifestacaoDestinatario_Click;
            // 
            // button4
            // 
            button4.Location = new Point(17, 175);
            button4.Name = "button4";
            button4.Size = new Size(225, 23);
            button4.TabIndex = 5;
            button4.Text = "Distribuição DFe";
            button4.UseVisualStyleBackColor = true;
            button4.Click += BtnDistribuicaoDFe_Click;
            // 
            // button3
            // 
            button3.Location = new Point(17, 101);
            button3.Name = "button3";
            button3.Size = new Size(137, 23);
            button3.TabIndex = 4;
            button3.Text = "Consultar Cadastro";
            button3.UseVisualStyleBackColor = true;
            button3.Click += ConsultarCadastro;
            // 
            // Consulta
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(groupBox1);
            Name = "Consulta";
            Text = "SW NFe";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Label lbltext;
        private Button button1;
        private Button button2;
        private GroupBox groupBox1;
        private Button button3;
        private Button button5;
        private Button button4;
        private ProgressBar PbConsultaDFe;
    }
}
