using Microsoft.Data.SqlClient;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsultaCadastro
{
    
    class SwUtil
    {
        
        public static string LerPS(string sPS_COD)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                SqlDataReader dr;
                string sSql;

                ConexaoSQL SqlCon = new ConexaoSQL();

                string sRetorno = "";
                // Pegar PS_VALOR na tabela T_PARAMENTROS DO SISTEMA
                ////////////////////////////////////////////////////////////////
                sSql = "SELECT PS_VALOR = ISNULL(PS_VALOR,'')"
                     + " FROM T_PARAMETROS_SISTEMA"
                     + $" WHERE PS_COD = '{sPS_COD}'";
                cmd.CommandText = sSql;
                cmd.Connection = SqlCon.conectar();
                dr = cmd.ExecuteReader();
                dr.Read();
                if (dr.HasRows)
                {
                    sRetorno = (string)dr[0];
                }
                dr.Close();
                SqlCon.desconectar();

                return sRetorno;
            }
            catch (Exception ex)
            {
                // Log the exception or handle it as needed
                return "";
            }
            ////////////////////////////////////////////////////////////////
        }
        public static bool AtualizarPS(string sPS_COD, string valor)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                string sSql;

                ConexaoSQL SqlCon = new ConexaoSQL();

                // Atualizar PS_VALOR na tabela T_PARAMETROS_SISTEMA
                ////////////////////////////////////////////////////////////////
                sSql = "UPDATE T_PARAMETROS_SISTEMA"
                     + " SET PS_VALOR = @valor"
                     + " WHERE PS_COD = @sPS_COD";

                cmd.CommandText = sSql;
                cmd.Connection = SqlCon.conectar();
                cmd.Parameters.AddWithValue("@valor", valor);
                cmd.Parameters.AddWithValue("@sPS_COD", sPS_COD);

                cmd.ExecuteNonQuery();

                SqlCon.desconectar();
                return true;
            }
            catch (Exception ex)
            {
                // Log the exception or handle it as needed
                return false;
            }
            ////////////////////////////////////////////////////////////////
        }
    }
}
