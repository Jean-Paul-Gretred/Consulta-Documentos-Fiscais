using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsultaCadastro.Models
{
    class T_DFE
    {
        public string DF_NSU { get; set; }
        public string DF_NUM_CHAVE_ACESSO { get; set; }
        public string DF_CNPJ { get; set; }
        public string DF_RAZ_SOCIAL { get; set; }
        public string DF_INSC_EST { get; set; }
        public DateTime? DF_DATA_HORA_EMIS { get; set; }
        public string DF_TIPO_OPER { get; set; }
        public decimal? DF_VALOR_NF { get; set; }
        public DateTime? DF_DATA_HORA_PROCESSAMENTO { get; set; }
        public string DF_NUM_PROTOCOLO { get; set; }
        public string DF_SIT_NF { get; set; }
        public DateTime? DF_DATA_HORA_EVENTO { get; set; }
        public string DF_TIPO_EVENTO { get; set; }
        public string DF_SEQ_EVENTO { get; set; }
        public string DF_DESC_EVENTO { get; set; }
        public DateTime? DF_DATA_HORA_AUT_EVENTO { get; set; }
        public string DF_NUM_PROTOCOLO_EVENTO { get; set; }
        public string DF_EVENTO_MANIF_DEST { get; set; }
    }
}
