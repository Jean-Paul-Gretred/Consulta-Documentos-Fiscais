using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ConsultaCadastro
{
    public partial class FormJustificativa : Form
    {
        public string Justificativa { get; private set; }

        public FormJustificativa()
        {
            InitializeComponent();
        }

        private void btnConfirmar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtJustificativa.Text))
            {
                MessageBox.Show("Digite uma justificativa válida.");
                return;
            }

            Justificativa = txtJustificativa.Text;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

    }
}
