using ConsultaCadastro.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Security.Cryptography.X509Certificates;
using System.ServiceModel;
using System.Windows.Forms;
using Unimake.Business.DFe.Xml.NFe;
using Unimake.Security.Platform;
using Unimake.Business.DFe.Servicos;
using Unimake.Business.DFe.Servicos.NFe;
using System.Xml;
using XmlNFe = Unimake.Business.DFe.Xml.NFe;
using ServicoNFe = Unimake.Business.DFe.Servicos.NFe;
using System.ComponentModel;
using ConsultaCadastro.Properties;
using Org.BouncyCastle.Asn1.X509;
using System.Drawing;
using System.Drawing.Drawing2D;
using Unimake.Business.DFe.Security;
using System.Security.Cryptography;


namespace ConsultaCadastro
{
    public partial class Sw_DFe : Form
    {
        public static ConexaoSQL Conn = new ConexaoSQL();
        static public SqlConnection SqlConnection;
        public string sSql;
        public string _sSql;
        public string sOrderBy;
        public Sw_DFe()
        {
            InitializeComponent();
            cmbManifestacao.Items.Add("Todas");
            cmbManifestacao.Items.Add("Ciencia");
            cmbManifestacao.Items.Add("ConfirmacaoOperacao");
            cmbManifestacao.Items.Add("Desconhecimento");
            cmbManifestacao.Items.Add("OperacaoNaoRealizada");
            cmbManifestacao.Items.Add("Sem Manifestação");


            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            SqlConnection = Conn.conectar();
            sSql = " SELECT * "
                 + " FROM T_DFE "
                 + " WHERE 1=1 ";
            _sSql = sSql;
            txtNsu.Text = SwUtil.LerPS("569");//pegar nsu do paremetro 569
            Program.caminhoXML = SwUtil.LerPS("266");
        }
        private void Sw_NFe_Load(object sender, EventArgs e)
        {
            statusStrip1.Items[0].Text = SwUtil.LerPS("997") + "   ";
            statusStrip1.Items[1].Text += "   ";
            statusStrip1.Items[2].Text = Properties.Settings.Default.Servidor_BD + "+" + Properties.Settings.Default.Nome_BD_PRODUÇÃO + "   ";
            statusStrip1.Items[3].Text = DateTime.Now.ToString("{dd/MM/yyyy}"); // MLUCIO 28 10 2019
            txt_data_ini.Text = DateTime.Now.AddDays(-7).ToString("dd/MM/yyyy");
            txt_data_fim.Text = DateTime.Now.ToString("dd/MM/yyyy");
            cmbManifestacao.SelectedIndex = 0;
            ArredondarBotao(btnNaorealizada, 20);
            ArredondarBotao(btnCiencia, 20);
            ArredondarBotao(btnConfirma, 20);
            ArredondarBotao(btnDesconhecimento, 20);
            ArredondarBotao(btnBuscar, 20);
            ArredondarBotao(btnStatus, 20);
            ArredondarBotao(btnPesquisar, 20);
            ArredondarBotao(btnbuscarNotaF, 20);
        }
        private void ArredondarBotao(Button botao, int raio)
        {
            GraphicsPath path = new GraphicsPath();
            path.AddArc(0, 0, raio, raio, 180, 90);
            path.AddArc(botao.Width - raio, 0, raio, raio, 270, 90);
            path.AddArc(botao.Width - raio, botao.Height - raio, raio, raio, 0, 90);
            path.AddArc(0, botao.Height - raio, raio, raio, 90, 90);
            path.CloseFigure();

            botao.Region = new Region(path);
            botao.FlatStyle = FlatStyle.Flat;
            botao.FlatAppearance.BorderSize = 0;

        }



        private void Btn_Pesquisar_Click(object sender, EventArgs e)
        {
            sSql = _sSql;
            if (txtNnota.Text != "" && txtNnota.Text != null)
            {
                sSql += "AND DF_NUM_CHAVE_ACESSO = '" + txtNnota.Text + "'";
            }
            else if (txt_data_ini == null || txt_data_ini.Text.Length == 0)
            {
                MessageBox.Show("insira uma data de incio!");
            }
            else if (txt_data_fim == null || txt_data_fim.Text.Length == 0)
            {
                MessageBox.Show("insira uma data de fim!");
            }
            else
            {
                
                if (cmbManifestacao.Text == "Sem Manifestação")
                {
                    sSql += "AND DF_DATA_HORA_EMIS BETWEEN '" + string.Format("{0:yyyy/MM/dd}", Convert.ToDateTime(txt_data_ini.Text))
                   + " 00:00:00' AND '" + string.Format("{0:yyyy/MM/dd}", Convert.ToDateTime(txt_data_fim.Text)) + " 23:59:59'";
                    sSql += " AND DF_EVENTO_MANIF_DEST IS NULL AND DF_DESC_EVENTO IS NULL";
                    sOrderBy = " ORDER BY DF_DATA_HORA_EMIS DESC";
                }
                else if (cmbManifestacao.Text == "Ciencia")
                {
                    sSql += "AND DF_DATA_HORA_EVENTO BETWEEN '" + string.Format("{0:yyyy/MM/dd}", Convert.ToDateTime(txt_data_ini.Text))
                   + " 00:00:00' AND '" + string.Format("{0:yyyy/MM/dd}", Convert.ToDateTime(txt_data_fim.Text)) + " 23:59:59'";
                    sSql += " AND DF_DESC_EVENTO = 'Ciencia da Operacao'";
                    sOrderBy = " ORDER BY DF_DATA_HORA_EVENTO DESC";
                }
                else if (cmbManifestacao.Text == "ConfirmacaoOperacao")
                {
                    sSql += "AND DF_DATA_HORA_EVENTO BETWEEN '" + string.Format("{0:yyyy/MM/dd}", Convert.ToDateTime(txt_data_ini.Text))
                   + " 00:00:00' AND '" + string.Format("{0:yyyy/MM/dd}", Convert.ToDateTime(txt_data_fim.Text)) + " 23:59:59'";
                    sSql += " AND DF_DESC_EVENTO = 'Confirmacao da Operacao'";
                    sOrderBy = " ORDER BY DF_DATA_HORA_EVENTO DESC";
                }
                else if (cmbManifestacao.Text == "Desconhecimento")
                {
                    sSql += "AND DF_DATA_HORA_EVENTO BETWEEN '" + string.Format("{0:yyyy/MM/dd}", Convert.ToDateTime(txt_data_ini.Text))
                   + " 00:00:00' AND '" + string.Format("{0:yyyy/MM/dd}", Convert.ToDateTime(txt_data_fim.Text)) + " 23:59:59'";
                    sSql += " AND DF_DESC_EVENTO = 'Desconhecimento da Operacao'";
                    sOrderBy = " ORDER BY DF_DATA_HORA_EVENTO DESC";
                }
                else if (cmbManifestacao.Text == "OperacaoNaoRealizada")
                {
                    sSql += "AND DF_DATA_HORA_EVENTO BETWEEN '" + string.Format("{0:yyyy/MM/dd}", Convert.ToDateTime(txt_data_ini.Text))
                   + " 00:00:00' AND '" + string.Format("{0:yyyy/MM/dd}", Convert.ToDateTime(txt_data_fim.Text)) + " 23:59:59'";
                    sSql += " AND DF_DESC_EVENTO = 'Operacao nao realizada' ";
                    sOrderBy = " ORDER BY DF_DATA_HORA_EVENTO DESC";
                }
                else {
                    sSql += "AND DF_DATA_HORA_EMIS BETWEEN '" + string.Format("{0:yyyy/MM/dd}", Convert.ToDateTime(txt_data_ini.Text))
                   + " 00:00:00' AND '" + string.Format("{0:yyyy/MM/dd}", Convert.ToDateTime(txt_data_fim.Text)) + " 23:59:59'";
                    sOrderBy = " ORDER BY DF_DATA_HORA_EMIS DESC";
                }
            }
            this.Cursor = Cursors.WaitCursor;
            MontaGrid(sSql, sOrderBy);
        }
        private void MontaGrid(string sSql, string sOrderBy)
        {
            SqlCommand cmd = new SqlCommand();
            SqlDataReader dr;

            if (sOrderBy != "")
            {
                sSql = sSql + " " + sOrderBy;
            }

            cmd.CommandText = sSql;
            cmd.Connection = SqlConnection;
            dr = cmd.ExecuteReader();
            
            MostraGrid(dr);

            dr.Close();
        }

        public void MostraGrid(SqlDataReader dr)
        {

            dataGridView1.Columns.Clear();
            dataGridView1.Rows.Clear();
            dataGridView1.ColumnHeadersHeight = 30;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 10);
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.LightGray;
            dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            
            int iColunas = dr.FieldCount;
            DataGridViewCheckBoxColumn checkBoxColumn = new DataGridViewCheckBoxColumn();
            checkBoxColumn.HeaderText = " ";
            checkBoxColumn.Name = "checkBoxColumn";

            dataGridView1.Columns.Insert(0, checkBoxColumn);
            dataGridView1.Columns[0].DefaultCellStyle.BackColor = Color.LightYellow;
            dataGridView1.Columns[0].Width = 50;


            for (int i = 0; i < iColunas; i++)
            {


                dataGridView1.Columns.Add(dr.GetName(i).ToString(), dr.GetName(i).ToString());



                dataGridView1.Columns[i + 1].DefaultCellStyle.BackColor = Color.LightYellow;
                dataGridView1.Columns[i + 1].DefaultCellStyle.Font = new Font("Arial", 9);


            }

            dataGridView1.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridView1.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridView1.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridView1.Columns[5].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridView1.Columns[7].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridView1.Columns[7].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridView1.Columns[8].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridView1.Columns[9].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridView1.Columns[10].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridView1.Columns[11].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridView1.Columns[12].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridView1.Columns[13].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridView1.Columns[14].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridView1.Columns[15].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridView1.Columns[16].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridView1.Columns[17].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridView1.Columns[18].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dataGridView1.Columns[1].HeaderText = "NSU";
            dataGridView1.Columns[2].HeaderText = "Chave Acesso";
            dataGridView1.Columns[3].HeaderText = "Cnpj";
            dataGridView1.Columns[4].HeaderText = "Razao Social";
            dataGridView1.Columns[5].HeaderText = "Inscricao Estadual";
            dataGridView1.Columns[6].HeaderText = "Data Hora Emissao";
            dataGridView1.Columns[7].HeaderText = "Tipo Operacao";
            dataGridView1.Columns[8].HeaderText = "Valor Nota";
            dataGridView1.Columns[9].HeaderText = "DataHora Processamento";
            dataGridView1.Columns[10].HeaderText = "Numero Protocolo";
            dataGridView1.Columns[11].HeaderText = "Status Nota";
            dataGridView1.Columns[12].HeaderText = "DataHora Evento";
            dataGridView1.Columns[13].HeaderText = "Tipo Evento";
            dataGridView1.Columns[14].HeaderText = "Sequencia Evento";
            dataGridView1.Columns[15].HeaderText = "Descricao Evento";
            dataGridView1.Columns[16].HeaderText = "DataHora Autorizacao Evento";
            dataGridView1.Columns[17].HeaderText = "Numero Protocolo Evento";
            dataGridView1.Columns[18].HeaderText = "Evento Manifestacao Destinatario";


            
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells[8].Value != null)
                {
                    decimal valor = Convert.ToDecimal(row.Cells[8].Value);
                    row.Cells[8].Value = valor / 100; // Ajusta a escala
                }
            }

            dataGridView1.Columns[8].DefaultCellStyle.Format = "0.00";
            dataGridView1.Columns[6].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm:ss";
            dataGridView1.Columns[12].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm:ss";
            //dataGridView1.Columns["Valor_Pago"].DefaultCellStyle.Format = "N2";
            dataGridView1.DefaultCellStyle.Font = new Font("Arial", 9);
            dataGridView1.Columns[5].Visible = false;
            dataGridView1.Columns[7].Visible = false;
            dataGridView1.Columns[9].Visible = false;
            dataGridView1.Columns[10].Visible = false;
            dataGridView1.Columns[11].Visible = false;
            dataGridView1.Columns[13].Visible = false;
            dataGridView1.Columns[14].Visible = false;
            dataGridView1.Columns[15].Visible = false;
            dataGridView1.Columns[16].Visible = false;
            dataGridView1.Columns[17].Visible = false;//TipoEvento
            Object[] oLinhaDados = new Object[iColunas + 1];

            try
            {
                int count = 0;
                while (dr.Read())
                {
                    count++;
                    //percorre cada uma das colunas
                    for (int I = 0; I < iColunas; I++)
                    {
                        if (dr.IsDBNull(I))
                        {
                            oLinhaDados[I + 1] = "";
                        }
                        else
                        {
                            oLinhaDados[I + 1] = dr.GetValue(I);
                            if (I+1 == 8)
                            {
                                oLinhaDados[I + 1] = Convert.ToDecimal(oLinhaDados[I + 1]) / 100; // Ajusta a escala do valor
                            }


                        }

                    }

                    //atribui a linha ao datagridview
                    int rowIndex = dataGridView1.Rows.Add(oLinhaDados);
                    dataGridView1.Rows[rowIndex].Cells["checkBoxColumn"].Value = false;
                    //if (dataGridView1.Rows[rowIndex].Cells["Status"].Value.ToString() == "ENVIADO" || dataGridView1.Rows[rowIndex].Cells["Status"].Value.ToString() == "A_RECEBER")
                    //{
                    //    dataGridView1.Rows[rowIndex].DefaultCellStyle.BackColor = Color.LightBlue;
                    //}
                    //else if (dataGridView1.Rows[rowIndex].Cells["Status"].Value.ToString() == "LIQUIDADO" || dataGridView1.Rows[rowIndex].Cells["Status"].Value.ToString() == "RECEBIDO")
                    //{
                    //    dataGridView1.Rows[rowIndex].DefaultCellStyle.BackColor = Color.LightGreen;
                    //}
                    //else if (dataGridView1.Rows[rowIndex].Cells["Status"].Value.ToString() == "BAIXADO" || dataGridView1.Rows[rowIndex].Cells["Status"].Value.ToString() == "CANCELADO")
                    //{
                    //    dataGridView1.Rows[rowIndex].DefaultCellStyle.BackColor = Color.IndianRed;
                    //}


                }
                lbl_qtd.Text = "Total de Notas: " + count.ToString();

            }
            catch { }

            dataGridView1.Columns[0].Width = 50;
            dataGridView1.Columns[1].Width = 120;
            dataGridView1.Columns[2].Width = 350;
            dataGridView1.Columns[3].Width = 120;
            dataGridView1.Columns[4].Width = 300;
            dataGridView1.Columns[5].Width = 140;
            //dataGridView1.Columns[6].Width = 70;
            dataGridView1.Columns[6].Width = 150;
            dataGridView1.Columns[7].Width = 160;
            dataGridView1.Columns[8].Width = 160;
            //dataGridView1.Columns[10].Width = 60;
            dataGridView1.Columns[9].Width = 140;
            dataGridView1.Columns[10].Width = 180;
            dataGridView1.Columns[12].Width = 180;
            dataGridView1.Columns[18].Width = 200;
            dataGridView1.CellPainting += new DataGridViewCellPaintingEventHandler(dataGridView1_CellPainting);
            this.Cursor = Cursors.Default;
        }
        private void dataGridView1_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex == -1 && e.ColumnIndex == 0) // Cabeçalho da primeira coluna
            {
                e.PaintBackground(e.CellBounds, true);

                // Define um botão
                Button btnCheck = new Button
                {
                    Text = "✔️",
                    FlatStyle = FlatStyle.Flat,
                    Size = new Size(e.CellBounds.Width - 2, e.CellBounds.Height - 2)
                };

                btnCheck.Location = new Point(e.CellBounds.Left + 1, e.CellBounds.Top + 1);
                btnCheck.Click += BtnCheck_Click;

                // Adiciona o botão ao controle do DataGridView
                dataGridView1.Controls.Add(btnCheck);

                e.Handled = true;
            }
        }
        private void BtnCheck_Click(object sender, EventArgs e)
        {
            bool marcarTodos = !TodosMarcados(); // Alterna entre marcar e desmarcar

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                // Verifica se a célula da coluna "NSU" não é nula
                if (row.Cells[1].Value != null && !string.IsNullOrWhiteSpace(row.Cells[1].Value.ToString()))
                {
                    if (row.Cells[0] is DataGridViewCheckBoxCell checkBoxCell)
                    {
                        checkBoxCell.Value = marcarTodos;
                    }
                }
            }
        }

        // Método auxiliar para verificar se todas estão marcadas
        private bool TodosMarcados()
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells[1].Value != null && !string.IsNullOrWhiteSpace(row.Cells[1].Value.ToString())) // Apenas linhas com NSU preenchido
                {
                    if (row.Cells[0] is DataGridViewCheckBoxCell checkBoxCell && (checkBoxCell.Value == null || !(bool)checkBoxCell.Value))
                    {
                        return false; // Encontrou uma não marcada
                    }
                }
            }
            return true; // Todas estão marcadas
        }

        // Método auxiliar para verificar se todas estão marcadas
        

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            //pegar nsu no parametro 569
            var nsu = "000000000000001";

            //nsu = SwUtil.LerPS("569"); //Começar com o NSU 0 quando não tem o ultNSU
            //if (nsu == null || nsu == "") { 
            //    nsu = "000000000000000"; }
            
            
            var configuracao = new Configuracao
            {
                TipoDFe = TipoDFe.NFe,
                TipoEmissao = TipoEmissao.Normal,
                CertificadoDigital = CertificadoSelecionado
                
            };



            while (true)
            {
                var xml = new XmlNFe.DistDFeInt
                {
                    Versao = "1.35",
                    TpAmb = TipoAmbiente.Producao,
                    CNPJ = Settings.Default.CNPJ,
                    CUFAutor = UFBrasil.MG,
                    DistNSU = new XmlNFe.DistNSU
                    {
                        UltNSU = nsu
                    }
                };
                
                    var distribuicaoDFe = new ServicoNFe.DistribuicaoDFe(xml, configuracao);
                
                    distribuicaoDFe.Executar();
                


                if (distribuicaoDFe.Result.CStat == 138) // Documentos localizados e 137 = Não tem documentos
                {
                    foreach (var item in distribuicaoDFe.Result.LoteDistDFeInt.DocZip)
                    {
                        XmlDocument doc = new XmlDocument();
                        doc.LoadXml(item.ConteudoXML);
                        var pasta = Program.caminhoXML;
                        string nomeArquivo = doc.GetElementsByTagName("chNFe")[0].InnerText + "-" + item.TipoXML.ToString() + ".xml";
                        string caminhoCompleto = Path.Combine(pasta, nomeArquivo);
                        try
                        {
                            // Escreve o XML no arquivo
                            File.WriteAllText(caminhoCompleto, item.ConteudoXML);


                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine("Erro ao gravar o arquivo: " + ex.Message);
                        }

                    //    if (item.TipoXML.ToString() == "ResNFe")
                    //    {
                    //        try
                    //        {
                    //            XmlDocument doc = new XmlDocument();
                    //            doc.LoadXml(item.ConteudoXML);

                    //            var ResNFe = new T_DFE
                    //            {
                    //                DF_NSU = item.NSU,
                    //                DF_NUM_CHAVE_ACESSO = doc.GetElementsByTagName("chNFe")[0].InnerText,
                    //                DF_CNPJ = doc.GetElementsByTagName("CNPJ")[0].InnerText,
                    //                DF_RAZ_SOCIAL = doc.GetElementsByTagName("xNome")[0].InnerText,
                    //                DF_INSC_EST = doc.GetElementsByTagName("IE")[0].InnerText,
                    //                DF_DATA_HORA_EMIS = DateTime.Parse(doc.GetElementsByTagName("dhEmi")[0].InnerText),
                    //                DF_TIPO_OPER = doc.GetElementsByTagName("tpNF")[0].InnerText,
                    //                DF_VALOR_NF = Decimal.Parse(doc.GetElementsByTagName("vNF")[0].InnerText),
                    //                DF_DATA_HORA_PROCESSAMENTO = DateTime.Parse(doc.GetElementsByTagName("dhRecbto")[0].InnerText),
                    //                DF_NUM_PROTOCOLO = doc.GetElementsByTagName("nProt")[0].InnerText,
                    //                DF_SIT_NF = doc.GetElementsByTagName("cSitNFe")[0].InnerText,
                    //            };
                    //            Program.InserirTDFE(ResNFe);
                    //        }
                    //        catch (Exception ex)
                    //        {
                    //            MessageBox.Show("Erro 1 - ResNFe " + ex.Message);
                    //        }
                    //        //salvar no sql
                    //        //pegar nsu
                    //    }
                    //    else if (item.TipoXML.ToString() == "ProcNFe")
                    //    {
                    //        XmlDocument doc = new XmlDocument();
                    //        doc.LoadXml(item.ConteudoXML);
                    //        var pasta = Program.caminhoXML;
                    //        string nomeArquivo = doc.GetElementsByTagName("chNFe")[0].InnerText + "-" + item.TipoXML.ToString() + ".xml";
                    //        string caminhoCompleto = Path.Combine(pasta, nomeArquivo);
                    //        try
                    //        {
                    //            // Escreve o XML no arquivo
                    //            File.WriteAllText(caminhoCompleto, item.ConteudoXML);


                    //        }
                    //        catch (Exception ex)
                    //        {
                    //            Console.WriteLine("Erro ao gravar o arquivo: " + ex.Message);
                    //        }
                    //        //Salvar NFe na pasta
                    //        //distribuicaoDFe.GravarXMLDocZIP(folder, true);
                    //    }
                    //    else if (item.TipoXML.ToString() == "ProcEventoNFe")
                    //    {
                    //        //try
                    //        //{
                    //        //    XmlDocument doc = new XmlDocument();
                    //        //    doc.LoadXml(item.ConteudoXML);
                    //        //    if (doc.GetElementsByTagName("descEvento")[0].InnerText == "Comprovante de Entrega do CT-e") { }
                    //        //    else if (doc.GetElementsByTagName("CNPJ")[0].InnerText != Settings.Default.CNPJ) { }
                    //        //    else
                    //        //    {
                    //        //        var ProcEventoNFe = new T_DFE
                    //        //        {
                    //        //            DF_NSU = item.NSU,
                    //        //            DF_NUM_CHAVE_ACESSO = doc.GetElementsByTagName("chNFe")[0].InnerText,
                    //        //            DF_CNPJ = doc.GetElementsByTagName("CNPJ")[0].InnerText,
                    //        //            DF_DATA_HORA_EVENTO = DateTime.Parse(doc.GetElementsByTagName("dhEvento")[0].InnerText),
                    //        //            DF_TIPO_EVENTO = doc.GetElementsByTagName("tpEvento")[0].InnerText,
                    //        //            DF_SEQ_EVENTO = doc.GetElementsByTagName("nSeqEvento")[0].InnerText,
                    //        //            DF_DESC_EVENTO = doc.GetElementsByTagName("descEvento")[0].InnerText,
                    //        //            DF_DATA_HORA_AUT_EVENTO = DateTime.Parse(doc.GetElementsByTagName("dhRegEvento")[0].InnerText),
                    //        //            DF_NUM_PROTOCOLO_EVENTO = doc.GetElementsByTagName("nProt")[0].InnerText,
                    //        //            DF_EVENTO_MANIF_DEST = doc.GetElementsByTagName("xEvento")[0].InnerText,
                    //        //        };
                    //        //        Program.InserirTDFE(ProcEventoNFe);

                    //        //    }
                    //        //    var pasta = Program.caminhoXML;
                    //        //    string nomeArquivo = doc.GetElementsByTagName("chNFe")[0].InnerText + "-" + item.TipoXML.ToString() + ".xml";
                    //        //    string caminhoCompleto = Path.Combine(pasta, nomeArquivo);
                    //        //    try
                    //        //    {
                    //        //        // Escreve o XML no arquivo
                    //        //        File.WriteAllText(caminhoCompleto, item.ConteudoXML);


                    //        //    }
                    //        //    catch (Exception ex)
                    //        //    {
                    //        //        Console.WriteLine("Erro ao gravar o arquivo: " + ex.Message);
                    //        //    }
                    //        //}
                    //        //catch (Exception ex)
                    //        //{
                    //        //    //this.Cursor = Cursors.Default;
                    //        //    MessageBox.Show("Erro 2 - ProcEventoNFe " + item.NSU + " -" + ex.Message);
                    //        //}
                    //        try
                    //        {
                    //            XmlDocument doc = new XmlDocument();
                    //            doc.LoadXml(item.ConteudoXML);
                    //            if (doc.GetElementsByTagName("descEvento")[0].InnerText == "Comprovante de Entrega do CT-e") { }
                    //            else if (doc.GetElementsByTagName("CNPJ")[0].InnerText != Settings.Default.CNPJ) { }
                    //            else
                    //            {
                    //                T_DFE ProcEventoNFe = Program.SelectNotaChave(doc.GetElementsByTagName("chNFe")[0].InnerText);

                    //                ProcEventoNFe.DF_NSU = item.NSU;
                    //                ProcEventoNFe.DF_DATA_HORA_EVENTO = DateTime.Parse(doc.GetElementsByTagName("dhEvento")[0].InnerText);
                    //                ProcEventoNFe.DF_TIPO_EVENTO = doc.GetElementsByTagName("tpEvento")[0].InnerText;
                    //                ProcEventoNFe.DF_SEQ_EVENTO = doc.GetElementsByTagName("nSeqEvento")[0].InnerText;
                    //                ProcEventoNFe.DF_DESC_EVENTO = doc.GetElementsByTagName("descEvento")[0].InnerText;
                    //                ProcEventoNFe.DF_DATA_HORA_AUT_EVENTO = DateTime.Parse(doc.GetElementsByTagName("dhRegEvento")[0].InnerText);
                    //                ProcEventoNFe.DF_NUM_PROTOCOLO_EVENTO = doc.GetElementsByTagName("nProt")[0].InnerText;
                    //                ProcEventoNFe.DF_EVENTO_MANIF_DEST = doc.GetElementsByTagName("xEvento")[0].InnerText;

                    //                Program.InserirTDFE(ProcEventoNFe);
                    //            }
                    //        }
                    //        catch (Exception ex)
                    //        {
                    //            this.Cursor = Cursors.Default;
                    //            MessageBox.Show("Erro 2 - ProcEventoNFe " + item.NSU + " -" + ex.Message);
                    //        }
                    //        //salvar campos no sql
                    //        //pegar nsu

                    //    }
                    }

                }
                if (distribuicaoDFe.Result.CStat == 656)
                {
                    MessageBox.Show("Erro 656 - " + distribuicaoDFe.Result.XMotivo);
                    this.Cursor = Cursors.Default;
                    break;
                }
                if (distribuicaoDFe.Result.CStat == 137)
                {
                    MessageBox.Show("Busca Concluida - Nada a ser retornado, não consulte novamente sem realizar novas ações ou sera bloqueado por 1h! " + distribuicaoDFe.Result.XMotivo);
                    this.Cursor = Cursors.Default;
                    break;
                }
                // salvar Nsu no parametro 569
                nsu = distribuicaoDFe.Result.UltNSU; //Salvar o ultNSU para usar na próxima consulta
                //Importante salvar o conteúdo de "nsu" na base de dados.                
                try
                {
                    SwUtil.AtualizarPS("569", nsu);
                }
                catch (Exception ex)
                {
                    this.Cursor = Cursors.Default;
                }
                if (Convert.ToInt64(distribuicaoDFe.Result.UltNSU) >= Convert.ToInt64(distribuicaoDFe.Result.MaxNSU))
                {
                    this.Cursor = Cursors.Default;
                    txtNsu.Text = distribuicaoDFe.Result.UltNSU;
                    MessageBox.Show("Busca Concluida!");
                    break;
                }

                btnBuscar_Click(sender, e);
                this.Cursor = Cursors.Default;
                //Guarde o conteúdo da variável "nsu" (que tem o ultNSU retornado) em sua base para ser utilizado na próxima consulta.
                //Agora aguarde 1 hora para dar sequencia na consulta a partir do ultNSU retornado, esta é a regra para evitar Consumo indevido.
            }

        }

        private void btnStatus_Click(object sender, EventArgs e)
        {
            var xml = new ConsStatServ
            {
                Versao = "4.00",
                CUF = UFBrasil.MG,
                TpAmb = TipoAmbiente.Producao
            };
            var Configuracao = new Configuracao
            {
                TipoDFe = TipoDFe.NFe,
                TipoEmissao = TipoEmissao.Normal,
                CertificadoDigital = CertificadoSelecionado
            };
            var statusServico = new StatusServico(xml, Configuracao);
            statusServico.Executar();
            MessageBox.Show(statusServico.Result.CStat + " " + statusServico.Result.XMotivo, "Status do Serviço", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        #region Certificado digital
        private static string caminhoCertificado = Properties.Settings.Default.CaminhoCertificado;
        private static string senhaCertificado = Properties.Settings.Default.SenhaCertificado;
        private static X509Certificate2 certificadoSelecionadoField;
        public static X509Certificate2 CertificadoSelecionado
        {
            get
            {
                if (certificadoSelecionadoField == null)
                {
                    if (caminhoCertificado == null || caminhoCertificado == "")
                    {
                        var certificado = new CertificadoDigital();
                        var certSel1 = certificado.AbrirTelaSelecao();

                        if (certSel1.IsA3()) { }

                        certificadoSelecionadoField = certSel1;
                        
                    }
                    else
                    {
                        certificadoSelecionadoField = new CertificadoDigital().CarregarCertificadoDigitalA1(caminhoCertificado, senhaCertificado);

                    }
                }
                return certificadoSelecionadoField;
            }
            private set => throw new Exception("Não é possivel atribuir um certificado");
        }
        #endregion
        #region validação
        private void ENTER_KeyDown_pesquisar(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) //SendKeys.Send("{TAB}");
            {
                Btn_Pesquisar_Click(sender, e);
            }
        }
        private void cbxManisfestaçao_Leave(object sender, EventArgs e)
        {
            Btn_Pesquisar_Click(sender, e);

        }
        private void txtDataFim_Validating(object sender, CancelEventArgs e)
        {
            if (txt_data_fim.Text == "h" || txt_data_fim.Text == "H")
            {
                txt_data_fim.Text = DateTime.Now.ToString("dd/MM/yyyy");

            }
            ;
            if (txt_data_fim.Text != "")
            {
                try
                {
                    DateTime dataAux = Convert.ToDateTime(txt_data_fim.Text);
                    txt_data_fim.Text = dataAux.ToString("dd/MM/yyyy");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Data Invalida - " + ex.Message, "SwErro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    e.Cancel = true;
                }

            }
            ;

        }
        private void txtDataInicio_Validating(object sender, CancelEventArgs e)
        {
            if (txt_data_ini.Text == "h" || txt_data_ini.Text == "H")
            {
                txt_data_ini.Text = DateTime.Now.ToString("dd/MM/yyyy");

            }
            ;
            if (txt_data_ini.Text != "")
            {
                try
                {
                    DateTime dataAux = Convert.ToDateTime(txt_data_ini.Text);
                    txt_data_ini.Text = dataAux.ToString("dd/MM/yyyy");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Data Invalida - " + ex.Message, "SwErro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    e.Cancel = true;
                }

            }
            ;

            //MessageBox.Show(string.Format("{0:yyyy/MM/dd}", Convert.ToDateTime(txtDataInicio.Text)));
        }
        #endregion validação
        private void Notafaltante_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            if (txtNotaFaltante.Text == "" || txtNotaFaltante.Text == null)
            {
                MessageBox.Show("insira uma chave de acesso ou NSU!");
            }
            else if (txtNotaFaltante.Text.Length == 44)
            {
                var configuracao = new Configuracao
                {
                    TipoDFe = TipoDFe.NFe,
                    CertificadoDigital = CertificadoSelecionado
                };

                while (true)
                {
                    var xml = new XmlNFe.DistDFeInt
                    {
                        Versao = "1.01",
                        TpAmb = TipoAmbiente.Producao,
                        CNPJ = Settings.Default.CNPJ,
                        CUFAutor = UFBrasil.MG,
                        ConsChNFe = new XmlNFe.ConsChNFe
                        {
                            ChNFe = txtNotaFaltante.Text
                        }
                    };

                    var distribuicaoDFe = new ServicoNFe.DistribuicaoDFe(xml, configuracao);
                    distribuicaoDFe.Executar();
                    if (distribuicaoDFe.Result.CStat == 138) // Documentos localizados e 137 = Não tem documentos
                    {

                        var folder = Program.caminhoXML;

                        //Salvar XMLs do docZIP no HD
                        distribuicaoDFe.GravarXMLDocZIP(folder, true);
                        MessageBox.Show("XMLs Salvos com sucesso na pasta " + folder);
                        this.Cursor = Cursors.Default;
                        break;
                    }
                    else
                    {
                        MessageBox.Show("Erro ao buscar NSU - " + distribuicaoDFe.Result.XMotivo);
                        this.Cursor = Cursors.Default;
                        break;
                    }
                }
            }
            else if (txtNotaFaltante.Text.Length == 15)
            {
                var configuracao = new Configuracao
                {
                    TipoDFe = TipoDFe.NFe,
                    CertificadoDigital = CertificadoSelecionado
                };

                while (true)
                {
                    var xml = new XmlNFe.DistDFeInt
                    {
                        Versao = "1.35",
                        TpAmb = TipoAmbiente.Producao,
                        CNPJ = Settings.Default.CNPJ,
                        CUFAutor = UFBrasil.MG,
                        ConsNSU = new XmlNFe.ConsNSU
                        {
                            NSU = txtNotaFaltante.Text
                        }
                    };

                    var distribuicaoDFe = new ServicoNFe.DistribuicaoDFe(xml, configuracao);
                    distribuicaoDFe.Executar();
                    if (distribuicaoDFe.Result.CStat == 138) // Documentos localizados e 137 = Não tem documentos
                    {

                        foreach (var item in distribuicaoDFe.Result.LoteDistDFeInt.DocZip)
                        {

                            if (item.TipoXML.ToString() == "ResNFe")
                            {
                                try
                                {
                                    XmlDocument doc = new XmlDocument();
                                    doc.LoadXml(item.ConteudoXML);

                                    var ResNFe = new T_DFE
                                    {
                                        DF_NSU = item.NSU,
                                        DF_NUM_CHAVE_ACESSO = doc.GetElementsByTagName("chNFe")[0].InnerText,
                                        DF_CNPJ = doc.GetElementsByTagName("CNPJ")[0].InnerText,
                                        DF_RAZ_SOCIAL = doc.GetElementsByTagName("xNome")[0].InnerText,
                                        DF_INSC_EST = doc.GetElementsByTagName("IE")[0].InnerText,
                                        DF_DATA_HORA_EMIS = DateTime.Parse(doc.GetElementsByTagName("dhEmi")[0].InnerText),
                                        DF_TIPO_OPER = doc.GetElementsByTagName("tpNF")[0].InnerText,
                                        DF_VALOR_NF = Decimal.Parse(doc.GetElementsByTagName("vNF")[0].InnerText),
                                        DF_DATA_HORA_PROCESSAMENTO = DateTime.Parse(doc.GetElementsByTagName("dhRecbto")[0].InnerText),
                                        DF_NUM_PROTOCOLO = doc.GetElementsByTagName("nProt")[0].InnerText,
                                        DF_SIT_NF = doc.GetElementsByTagName("cSitNFe")[0].InnerText,
                                    };
                                    Program.InserirTDFE(ResNFe);
                                }
                                catch (Exception ex)
                                {
                                    MessageBox.Show("Erro 1 - ResNFe " + ex.Message);
                                }
                                //salvar no sql
                                //pegar nsu
                            }
                            else if (item.TipoXML.ToString() == "ProcNFe")
                            {
                                XmlDocument doc = new XmlDocument();
                                doc.LoadXml(item.ConteudoXML);
                                var pasta = Program.caminhoXML;
                                string nomeArquivo = doc.GetElementsByTagName("chNFe")[0].InnerText + "-" + item.TipoXML.ToString() + ".xml";
                                string caminhoCompleto = Path.Combine(pasta, nomeArquivo);
                                try
                                {
                                    // Escreve o XML no arquivo
                                    File.WriteAllText(caminhoCompleto, item.ConteudoXML);
                                    MessageBox.Show("XMLs Salvos com sucesso na pasta ");

                                }
                                catch (Exception ex)
                                {
                                    Console.WriteLine("Erro ao gravar o arquivo: " + ex.Message);
                                }
                                //Salvar NFe na pasta
                                //distribuicaoDFe.GravarXMLDocZIP(folder, true);
                            }
                            else if (item.TipoXML.ToString() == "ProcEventoNFe")
                            {
                                try
                                {
                                    XmlDocument doc = new XmlDocument();
                                    doc.LoadXml(item.ConteudoXML);
                                    if (doc.GetElementsByTagName("descEvento")[0].InnerText == "Comprovante de Entrega do CT-e") { }
                                    else if (doc.GetElementsByTagName("CNPJ")[0].InnerText != Settings.Default.CNPJ) { }
                                    else
                                    {
                                        T_DFE ProcEventoNFe = Program.SelectNotaChave(doc.GetElementsByTagName("chNFe")[0].InnerText);

                                        ProcEventoNFe.DF_NSU = item.NSU;
                                        ProcEventoNFe.DF_DATA_HORA_EVENTO = DateTime.Parse(doc.GetElementsByTagName("dhEvento")[0].InnerText);
                                        ProcEventoNFe.DF_TIPO_EVENTO = doc.GetElementsByTagName("tpEvento")[0].InnerText;
                                        ProcEventoNFe.DF_SEQ_EVENTO = doc.GetElementsByTagName("nSeqEvento")[0].InnerText;
                                        ProcEventoNFe.DF_DESC_EVENTO = doc.GetElementsByTagName("descEvento")[0].InnerText;
                                        ProcEventoNFe.DF_DATA_HORA_AUT_EVENTO = DateTime.Parse(doc.GetElementsByTagName("dhRegEvento")[0].InnerText);
                                        ProcEventoNFe.DF_NUM_PROTOCOLO_EVENTO = doc.GetElementsByTagName("nProt")[0].InnerText;
                                        ProcEventoNFe.DF_EVENTO_MANIF_DEST = doc.GetElementsByTagName("xEvento")[0].InnerText;

                                        Program.InserirTDFE(ProcEventoNFe);
                                    }
                                }
                                catch (Exception ex)
                                {
                                    this.Cursor = Cursors.Default;
                                    MessageBox.Show("Erro 2 - ProcEventoNFe " + item.NSU + " -" + ex.Message);
                                }
                                //salvar campos no sql
                                //pegar nsu

                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show("Erro ao buscar NSU - " + distribuicaoDFe.Result.XMotivo);
                        this.Cursor = Cursors.Default;
                        break;
                    }
                    this.Cursor = Cursors.Default;
                    break;
                }
            }
            else
            {
                MessageBox.Show("insira uma chave de acesso ou NSU valido!");
                this.Cursor = Cursors.Default;
            }

        }

        private async void btnCiencia_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            var xml = new XmlNFe.EnvEvento
            {
                Versao = "1.00",
                IdLote = "000000000000001",
                Evento = new List<XmlNFe.Evento>()
            };

            foreach (DataGridViewRow Linha in dataGridView1.Rows)
            {
                DataGridViewCheckBoxCell celula = Linha.Cells[0] as DataGridViewCheckBoxCell;
                if (celula.Value != null && celula.Value.ToString() == "True")
                {
                    var evento = new XmlNFe.Evento
                    {
                        Versao = "1.00",
                        InfEvento = new XmlNFe.InfEvento(new XmlNFe.DetEventoManif
                        {
                            Versao = "1.00",
                            DescEvento = "Ciencia da Operacao"
                        })
                        {
                            COrgao = UFBrasil.AN,
                            ChNFe = Linha.Cells[2].Value.ToString(),
                            CNPJ = Settings.Default.CNPJ,
                            DhEvento = DateTime.Now,
                            TpEvento = TipoEventoNFe.ManifestacaoCienciaOperacao,
                            NSeqEvento = 1,
                            VerEvento = "1.00",
                            TpAmb = TipoAmbiente.Producao
                        }
                    };

                    // Adicionar evento à lista de eventos
                    xml.Evento.Add(evento);
                }
            }

            // Agora a lista contém todos os eventos, então podemos executar a recepção
            if (xml.Evento.Count > 0)
            {
                var configuracao = new Configuracao
                {
                    TipoDFe = TipoDFe.NFe,
                    CertificadoDigital = CertificadoSelecionado
                };

                var recepcaoEvento = new ServicoNFe.RecepcaoEvento(xml, configuracao);
                recepcaoEvento.Executar();

                // Gravar o XML de distribuição dos eventos processados
                if (recepcaoEvento.Result.CStat == 128)
                {
                    foreach (var retEvento in recepcaoEvento.Result.RetEvento)
                    {
                        T_DFE ProcEventoNFe = new T_DFE();
                        if (retEvento.InfEvento.CStat == 135)
                        {
                            try
                            {
                                ProcEventoNFe = Program.SelectNotaChave(retEvento.InfEvento.ChNFe);
                                ProcEventoNFe.DF_DATA_HORA_EVENTO = DateTime.Parse(retEvento.InfEvento.DhRegEventoField);
                                ProcEventoNFe.DF_SEQ_EVENTO = retEvento.InfEvento.NSeqEvento.ToString();
                                ProcEventoNFe.DF_DESC_EVENTO = retEvento.InfEvento.XEvento;
                                ProcEventoNFe.DF_DATA_HORA_AUT_EVENTO = DateTime.Parse(retEvento.InfEvento.DhRegEventoField);
                                ProcEventoNFe.DF_NUM_PROTOCOLO_EVENTO = retEvento.InfEvento.NProt;
                                ProcEventoNFe.DF_EVENTO_MANIF_DEST = retEvento.InfEvento.XEvento;

                                Program.InserirTDFE(ProcEventoNFe);
                                MessageBox.Show("Eventos registrado!");
                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show("Erro ao gravar o evento - NSU " +ProcEventoNFe.DF_NSU  + ex);
                            }
                        }
                        else
                        {
                            MessageBox.Show("Erro ao gravar o evento - NSU " + ProcEventoNFe.DF_NSU + retEvento.InfEvento.XMotivo);
                        }
                    }
                    MontaGrid(sSql, sOrderBy);
                    
                    this.Cursor = Cursors.Default;
                }
                else
                {
                    MessageBox.Show("Erro ao processar eventos - " + recepcaoEvento.Result.XMotivo);
                    this.Cursor = Cursors.Default;
                }
            }
            else
            {
                MessageBox.Show("Nenhum evento selecionado para ciência.");
                this.Cursor = Cursors.Default;
            }


            


        }

        private async  void btnConfirma_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            var xml = new XmlNFe.EnvEvento
            {
                Versao = "1.00",
                IdLote = "000000000000001",
                Evento = new List<XmlNFe.Evento>()
            };

            foreach (DataGridViewRow Linha in dataGridView1.Rows)
            {
                DataGridViewCheckBoxCell celula = Linha.Cells[0] as DataGridViewCheckBoxCell;
                if (celula.Value != null && celula.Value.ToString() == "True")
                {
                    var evento = new XmlNFe.Evento
                    {
                        
                            Versao = "1.00",
                            InfEvento = new XmlNFe.InfEvento(new XmlNFe.DetEventoManif
                            {
                                Versao = "1.00",
                                DescEvento = "Confirmacao da Operacao", //Pode ser: "Ciencia da Operacao" / "Confirmacao da Operacao" / "Desconhecimento da Operacao" / "Operacao nao Realizada"
                                                                        //XJust = "Justificativa para manifestação da NFe de teste"
                            })
                            {
                                COrgao = UFBrasil.AN,
                                ChNFe = Linha.Cells[2].Value.ToString(),
                                CNPJ = Settings.Default.CNPJ,
                                DhEvento = DateTime.Now,
                                TpEvento = TipoEventoNFe.ManifestacaoConfirmacaoOperacao,
                                NSeqEvento = 1,
                                VerEvento = "1.00",
                                TpAmb = TipoAmbiente.Producao
                            }
                        };

                        // Adicionar evento à lista de eventos
                        xml.Evento.Add(evento);
                    }
            }

                // Agora a lista contém todos os eventos, então podemos executar a recepção
                if (xml.Evento.Count > 0)
                {
                    var configuracao = new Configuracao
                    {
                        TipoDFe = TipoDFe.NFe,
                        CertificadoDigital = CertificadoSelecionado
                    };

                    var recepcaoEvento = new ServicoNFe.RecepcaoEvento(xml, configuracao);
                    recepcaoEvento.Executar();

                    // Gravar o XML de distribuição dos eventos processados
                    if (recepcaoEvento.Result.CStat == 128)
                    {
                        foreach (var retEvento in recepcaoEvento.Result.RetEvento)
                        {
                        T_DFE ProcEventoNFe = new T_DFE();

                        if (retEvento.InfEvento.CStat == 135)
                            {
                                try
                                {
                                    ProcEventoNFe = Program.SelectNotaChave(retEvento.InfEvento.ChNFe);
                                    ProcEventoNFe.DF_DATA_HORA_EVENTO = DateTime.Parse(retEvento.InfEvento.DhRegEventoField);
                                    ProcEventoNFe.DF_SEQ_EVENTO = retEvento.InfEvento.NSeqEvento.ToString();
                                    ProcEventoNFe.DF_DESC_EVENTO = retEvento.InfEvento.XEvento;
                                    ProcEventoNFe.DF_DATA_HORA_AUT_EVENTO = DateTime.Parse(retEvento.InfEvento.DhRegEventoField);
                                    ProcEventoNFe.DF_NUM_PROTOCOLO_EVENTO = retEvento.InfEvento.NProt;
                                    ProcEventoNFe.DF_EVENTO_MANIF_DEST = retEvento.InfEvento.XEvento;

                                    Program.InserirTDFE(ProcEventoNFe);
                                MessageBox.Show("Eventos registrado!");
                            }
                                catch (Exception ex)
                                {
                                    MessageBox.Show("Erro ao gravar o evento - NSU " + ProcEventoNFe.DF_NSU + ex);
                                }
                            }
                            else
                            {
                                MessageBox.Show("Erro ao gravar o evento - NSU " + ProcEventoNFe.DF_NSU + retEvento.InfEvento.XMotivo);
                            }
                        }
                        MontaGrid(sSql, sOrderBy);
                    

                    this.Cursor = Cursors.Default;
                    }
                    else
                    {
                        MessageBox.Show("Erro ao processar eventos - " + recepcaoEvento.Result.XMotivo);
                        this.Cursor = Cursors.Default;
                    }
                }
                else
                {
                    MessageBox.Show("Nenhum evento selecionado para confirmação.");
                    this.Cursor = Cursors.Default;
                }

            }

        private async void btnDesconhecimento_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            DialogResult resultado = MessageBox.Show(
            "Deseja continuar?",
            "Confirmação",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                var formJustificativa = new FormJustificativa();
                if (formJustificativa.ShowDialog() != DialogResult.OK)
                {
                    MessageBox.Show("Justificativa não informada. Operação cancelada.");
                    this.Cursor = Cursors.Default;
                    return;
                }

                string justificativa = formJustificativa.Justificativa;

                this.Cursor = Cursors.WaitCursor;

                var xml = new XmlNFe.EnvEvento
                {
                    Versao = "1.00",
                    IdLote = "000000000000001",
                    Evento = new List<XmlNFe.Evento>()
                };

                foreach (DataGridViewRow Linha in dataGridView1.Rows)
                {
                    DataGridViewCheckBoxCell celula = Linha.Cells[0] as DataGridViewCheckBoxCell;
                    if (celula.Value != null && celula.Value.ToString() == "True")
                    {
                        var evento = new XmlNFe.Evento
                        {
                            Versao = "1.00",
                            InfEvento = new XmlNFe.InfEvento(new XmlNFe.DetEventoManif
                            {
                                Versao = "1.00",
                                DescEvento = "Desconhecimento da Operacao", //Pode ser: "Ciencia da Operacao" / "Confirmacao da Operacao" / "Desconhecimento da Operacao" / "Operacao nao Realizada"
                                XJust = justificativa                                            //XJust = "Justificativa para manifestação da NFe de teste"
                            })
                            {
                                COrgao = UFBrasil.AN,
                                ChNFe = Linha.Cells[2].Value.ToString(),
                                CNPJ = Settings.Default.CNPJ,
                                DhEvento = DateTime.Now,
                                TpEvento = TipoEventoNFe.ManifestacaoDesconhecimentoOperacao,
                                NSeqEvento = 1,
                                VerEvento = "1.00",
                                TpAmb = TipoAmbiente.Producao
                            }
                        };

                        // Adicionar evento à lista de eventos
                        xml.Evento.Add(evento);
                    }
                }

                // Agora a lista contém todos os eventos, então podemos executar a recepção
                if (xml.Evento.Count > 0)
                {
                    var configuracao = new Configuracao
                    {
                        TipoDFe = TipoDFe.NFe,
                        CertificadoDigital = CertificadoSelecionado
                    };

                    var recepcaoEvento = new ServicoNFe.RecepcaoEvento(xml, configuracao);
                    recepcaoEvento.Executar();

                    // Gravar o XML de distribuição dos eventos processados
                    if (recepcaoEvento.Result.CStat == 128)
                    {
                        foreach (var retEvento in recepcaoEvento.Result.RetEvento)
                        {
                            T_DFE ProcEventoNFe = new T_DFE();

                            if (retEvento.InfEvento.CStat == 135)
                            {
                                try
                                {
                                    ProcEventoNFe = Program.SelectNotaChave(retEvento.InfEvento.ChNFe);
                                    ProcEventoNFe.DF_DATA_HORA_EVENTO = DateTime.Parse(retEvento.InfEvento.DhRegEventoField);
                                    ProcEventoNFe.DF_SEQ_EVENTO = retEvento.InfEvento.NSeqEvento.ToString();
                                    ProcEventoNFe.DF_DESC_EVENTO = retEvento.InfEvento.XEvento;
                                    ProcEventoNFe.DF_DATA_HORA_AUT_EVENTO = DateTime.Parse(retEvento.InfEvento.DhRegEventoField);
                                    ProcEventoNFe.DF_NUM_PROTOCOLO_EVENTO = retEvento.InfEvento.NProt;
                                    ProcEventoNFe.DF_EVENTO_MANIF_DEST = retEvento.InfEvento.XEvento;

                                    Program.InserirTDFE(ProcEventoNFe);
                                    MessageBox.Show("Eventos registrado!");
                                }
                                catch (Exception ex)
                                {
                                    MessageBox.Show("Erro ao gravar o evento - NSU " + ProcEventoNFe.DF_NSU + ex);
                                }
                            }
                            else
                            {
                                MessageBox.Show("Erro ao gravar o evento - NSU " +ProcEventoNFe.DF_NSU + retEvento.InfEvento.XMotivo);
                            }
                        }
                        MontaGrid(sSql, sOrderBy);
                        

                        this.Cursor = Cursors.Default;
                    }
                    else
                    {
                        MessageBox.Show("Erro ao processar eventos - " + recepcaoEvento.Result.XMotivo);
                        this.Cursor = Cursors.Default;
                    }
                }
                else
                {
                    MessageBox.Show("Nenhum evento selecionado para desconhecimento.");
                    this.Cursor = Cursors.Default;
                }

            }
            else
            {
                this.Cursor = Cursors.Default;
            }
        }

        private async void btnNaorealizada_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            DialogResult resultado = MessageBox.Show(
            "Deseja continuar?",
            "Confirmação",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                
                var formJustificativa = new FormJustificativa();
                if (formJustificativa.ShowDialog() != DialogResult.OK)
                {
                    MessageBox.Show("Justificativa não informada. Operação cancelada.");
                    this.Cursor = Cursors.Default;
                    return;
                }

                string justificativa = formJustificativa.Justificativa;
                this.Cursor = Cursors.WaitCursor;
                var xml = new XmlNFe.EnvEvento
                {
                    Versao = "1.00",
                    IdLote = "000000000000001",
                    Evento = new List<XmlNFe.Evento>()
                };

                foreach (DataGridViewRow Linha in dataGridView1.Rows)
                {
                    DataGridViewCheckBoxCell celula = Linha.Cells[0] as DataGridViewCheckBoxCell;
                    if (celula.Value != null && celula.Value.ToString() == "True")
                    {
                        var evento = new XmlNFe.Evento
                        {
                            Versao = "1.00",
                            InfEvento = new XmlNFe.InfEvento(new XmlNFe.DetEventoManif
                            {
                                Versao = "1.00",
                                DescEvento = "Operacao nao Realizada", //Pode ser: "Ciencia da Operacao" / "Confirmacao da Operacao" / "Desconhecimento da Operacao" / "Operacao nao Realizada"
                                XJust = justificativa
                            })
                            {
                                COrgao = UFBrasil.AN,
                                ChNFe = Linha.Cells[2].Value.ToString(),
                                CNPJ = Settings.Default.CNPJ,
                                DhEvento = DateTime.Now,
                                TpEvento = TipoEventoNFe.ManifestacaoOperacaoNaoRealizada,
                                NSeqEvento = 1,
                                VerEvento = "1.00",
                                TpAmb = TipoAmbiente.Producao
                            }
                        };

                        // Adicionar evento à lista de eventos
                        xml.Evento.Add(evento);
                    }
                }

                // Agora a lista contém todos os eventos, então podemos executar a recepção
                if (xml.Evento.Count > 0)
                {
                    var configuracao = new Configuracao
                    {
                        TipoDFe = TipoDFe.NFe,
                        CertificadoDigital = CertificadoSelecionado
                    };

                    var recepcaoEvento = new ServicoNFe.RecepcaoEvento(xml, configuracao);
                    recepcaoEvento.Executar();

                    // Gravar o XML de distribuição dos eventos processados
                    if (recepcaoEvento.Result.CStat == 128)
                    {
                        foreach (var retEvento in recepcaoEvento.Result.RetEvento)
                        {
                            T_DFE ProcEventoNFe = new T_DFE();

                            if (retEvento.InfEvento.CStat == 135)
                            {
                                try
                                {
                                    ProcEventoNFe = Program.SelectNotaChave(retEvento.InfEvento.ChNFe);
                                    ProcEventoNFe.DF_DATA_HORA_EVENTO = DateTime.Parse(retEvento.InfEvento.DhRegEventoField);
                                    ProcEventoNFe.DF_SEQ_EVENTO = retEvento.InfEvento.NSeqEvento.ToString();
                                    ProcEventoNFe.DF_DESC_EVENTO = retEvento.InfEvento.XEvento;
                                    ProcEventoNFe.DF_DATA_HORA_AUT_EVENTO = DateTime.Parse(retEvento.InfEvento.DhRegEventoField);
                                    ProcEventoNFe.DF_NUM_PROTOCOLO_EVENTO = retEvento.InfEvento.NProt;
                                    ProcEventoNFe.DF_EVENTO_MANIF_DEST = retEvento.InfEvento.XEvento;

                                    Program.InserirTDFE(ProcEventoNFe);
                                    MessageBox.Show("Eventos registrado!");
                                }
                                catch (Exception ex)
                                {
                                    MessageBox.Show("Erro ao gravar o evento - NSU " + ProcEventoNFe.DF_NSU + ex);
                                }
                            }
                            else
                            {
                                MessageBox.Show("Erro ao gravar o evento - NSU " + ProcEventoNFe.DF_NSU + retEvento.InfEvento.XMotivo);
                            }
                        }
                        MontaGrid(sSql, sOrderBy);
                        

                        this.Cursor = Cursors.Default;
                    }
                    else
                    {
                        MessageBox.Show("Erro ao processar eventos - " + recepcaoEvento.Result.XMotivo);
                        this.Cursor = Cursors.Default;
                    }
                }
                else
                {
                    MessageBox.Show("Nenhum evento selecionado para não realizada.");
                    this.Cursor = Cursors.Default;
                }

            }
            else { }
            this.Cursor = Cursors.Default;
        }

    }

}
