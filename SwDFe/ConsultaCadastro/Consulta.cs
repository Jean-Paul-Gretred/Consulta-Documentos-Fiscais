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
using ConsultaCadastro.Properties;

namespace ConsultaCadastro
{
    public partial class Consulta : Form
    {

        public Consulta()
        {
            InitializeComponent();
        }


        private void ConsultaStatusNFe(object sender, EventArgs e)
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

        private void ConsultaSituaçaoNFe(object sender, EventArgs e)
        {
            var xml = new ConsSitNFe
            {
                Versao = "4.00",
                TpAmb = TipoAmbiente.Producao,
                ChNFe = "43191212345678000100550010000000010000000000"
            };
            var Configuracao = new Configuracao
            {
                TipoDFe = TipoDFe.NFe,
                TipoEmissao = TipoEmissao.Normal,
                CertificadoDigital = CertificadoSelecionado
            };
            var consultaProtocolo = new ConsultaProtocolo(xml, Configuracao);
            consultaProtocolo.Executar();
            MessageBox.Show(consultaProtocolo.Result.CStat + " " + consultaProtocolo.Result.XMotivo, "Consulta Situação", MessageBoxButtons.OK, MessageBoxIcon.Information);



        }
        private void ConsultarCadastro(object sender, EventArgs e)
        {
            var xml = new ConsCad
            {
                Versao = "2.00",
                InfCons = new InfCons()
                {
                    CNPJ = Settings.Default.CNPJ,
                    UF = UFBrasil.MG

                }
            };
            var Configuracao = new Configuracao
            {
                TipoDFe = TipoDFe.NFe,
                CertificadoDigital = CertificadoSelecionado
            };
            var consultaCad = new Unimake.Business.DFe.Servicos.NFe.ConsultaCadastro(xml, Configuracao);
            consultaCad.Executar();
            string caminhoArquivo = "C:\\testenfe\\ConsultaCadastro.xml";
            File.WriteAllText(caminhoArquivo, consultaCad.RetornoWSString);
            MessageBox.Show(consultaCad.RetornoWSString);
            MessageBox.Show(consultaCad.Result.InfCons.XMotivo);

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
                    certificadoSelecionadoField = new CertificadoDigital().CarregarCertificadoDigitalA1(caminhoCertificado, senhaCertificado);
                }
                return certificadoSelecionadoField;
            }
            private set => throw new Exception("Não é possivel atribuir um certificado");
        }
        #endregion
        private void BtnDistribuicaoDFe_Click(object sender, EventArgs e)
        {
            var nsu = "000000000101001"; //Começar com o NSU 0 quando não tem o ultNSU

            var configuracao = new Configuracao
            {
                TipoDFe = TipoDFe.NFe,
                CertificadoDigital = CertificadoSelecionado
            };

            PbConsultaDFe.Visible = true;
            PbConsultaDFe.Minimum = 0;
            Application.DoEvents();
            PbConsultaDFe.Refresh();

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

                #region Atualizar ProgressBar
                try
                {
                    if (PbConsultaDFe.Maximum != Convert.ToInt32(distribuicaoDFe.Result.MaxNSU))
                    {
                        PbConsultaDFe.Maximum = Convert.ToInt32(distribuicaoDFe.Result.MaxNSU);
                    }

                    PbConsultaDFe.Value = Convert.ToInt32(distribuicaoDFe.Result.UltNSU);
                    PbConsultaDFe.Refresh();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao atualizar ProgressBar: " + ex.Message);
                }
                Application.DoEvents();

                #endregion Atualizar ProgressBar

                if (distribuicaoDFe.Result.CStat == 138) // Documentos localizados e 137 = Não tem documentos
                {
                    
                    var folder = @"c:\testenfe\doczip";

                    //Salvar XMLs do docZIP no HD
                    distribuicaoDFe.GravarXMLDocZIP(folder, true);
                }

                nsu = distribuicaoDFe.Result.UltNSU; //Salvar o ultNSU para usar na próxima consulta
                //Importante salvar o conteúdo de "nsu" na base de dados.
                string caminhoArquivo = "C:\\testenfe\\texto.txt";
                string texto = " " + nsu;
                try
                {
                    File.WriteAllText(caminhoArquivo, texto);

                }
                catch (Exception ex)
                {

                }

                if (Convert.ToInt64(distribuicaoDFe.Result.UltNSU) >= Convert.ToInt64(distribuicaoDFe.Result.MaxNSU))
                {
                    break;
                }

                PbConsultaDFe.Visible = false;
                Application.DoEvents();

                //Guarde o conteúdo da variável "nsu" (que tem o ultNSU retornado) em sua base para ser utilizado na próxima consulta.
                //Agora aguarde 1 hora para dar sequencia na consulta a partir do ultNSU retornado, esta é a regra para evitar Consumo indevido.
            }
        }

        private void BtnManifestacaoDestinatario_Click(object sender, EventArgs e)
        {
            var xml = new XmlNFe.EnvEvento
            {
                Versao = "1.00",
                IdLote = "000000000000001",
                Evento = new List<XmlNFe.Evento> {
                    new XmlNFe.Evento
                    {
                        Versao = "1.00",
                        InfEvento = new XmlNFe.InfEvento(new XmlNFe.DetEventoManif
                        {
                            Versao = "1.00",
                            DescEvento = "Operacao nao Realizada", //Pode ser: "Ciencia da Operacao" / "Confirmacao da Operacao" / "Desconhecimento da Operacao" / "Operacao nao Realizada"
                            XJust = "Justificativa para manifestação da NFe de teste"
                        })
                        {
                            COrgao = UFBrasil.AN,
                            ChNFe = "41200211111111111111111111111111111111111115",
                            CNPJ = Settings.Default.CNPJ,
                            DhEvento = DateTime.Now,
                            TpEvento = TipoEventoNFe.ManifestacaoOperacaoNaoRealizada,
                            NSeqEvento = 1,
                            VerEvento = "1.00",
                            TpAmb = TipoAmbiente.Homologacao
                        }
                    }
                }
            };

            var configuracao = new Configuracao
            {
                TipoDFe = TipoDFe.NFe,
                CertificadoDigital = CertificadoSelecionado
            };

            var recepcaoEvento = new ServicoNFe.RecepcaoEvento(xml, configuracao);
            recepcaoEvento.Executar();

            //Gravar o XML de distribuição do evento
            if (recepcaoEvento.Result.CStat == 128) //128 = Lote de evento processado com sucesso
            {
                switch (recepcaoEvento.Result.RetEvento[0].InfEvento.CStat)
                {
                    case 135: //Evento homologado com vinculação da respectiva NFe
                        recepcaoEvento.GravarXmlDistribuicao(@"c:\testenfe\");
                        break;

                    default: //Evento rejeitado
                        //Executar as ações necessárias
                        break;
                }
            }
        }
    }
}
