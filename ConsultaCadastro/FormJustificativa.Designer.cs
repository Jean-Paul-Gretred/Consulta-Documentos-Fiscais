namespace ConsultaCadastro
{
    partial class FormJustificativa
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
            label1 = new Label();
            txtJustificativa = new TextBox();
            button1 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(177, 9);
            label1.Name = "label1";
            label1.Size = new Size(71, 15);
            label1.TabIndex = 0;
            label1.Text = "Justificativa:";
            // 
            // txtJustificativa
            // 
            txtJustificativa.Location = new Point(12, 36);
            txtJustificativa.Multiline = true;
            txtJustificativa.Name = "txtJustificativa";
            txtJustificativa.Size = new Size(418, 61);
            txtJustificativa.TabIndex = 1;
            // 
            // button1
            // 
            button1.Location = new Point(159, 103);
            button1.Name = "button1";
            button1.Size = new Size(117, 28);
            button1.TabIndex = 2;
            button1.Text = "Confirmar";
            button1.UseVisualStyleBackColor = true;
            button1.Click += btnConfirmar_Click;
            // 
            // FormJustificativa
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(442, 143);
            Controls.Add(button1);
            Controls.Add(txtJustificativa);
            Controls.Add(label1);
            Name = "FormJustificativa";
            Text = "FormJustificativa";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtJustificativa;
        private Button button1;
    }
}