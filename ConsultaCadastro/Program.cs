using ConsultaCadastro.Models;
using Microsoft.Data.SqlClient;

using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace ConsultaCadastro
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        public static string caminhoXML = Properties.Settings.Default.CaminhoSalvarXML;
        [STAThread]
        static void Main()
        {
            
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.Run(new Sw_DFe());
        }
        public static void InserirTDFE(T_DFE DFE)
        {
            try
            {
                string connectionString = ConexaoSQL.stringCon;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    // Verifica se o registro existe para decidir entre UPDATE e INSERT
                    bool registroExiste = VerificarRegistroExistente(DFE);

                    string query;

                    if (registroExiste)
                    {
                        // UPDATE
                        query = @"UPDATE T_DFE SET
                            DF_NUM_CHAVE_ACESSO = @DF_NUM_CHAVE_ACESSO,
                            DF_CNPJ = @DF_CNPJ,
                            DF_RAZ_SOCIAL = @DF_RAZ_SOCIAL,
                            DF_INSC_EST = @DF_INSC_EST,
                            DF_DATA_HORA_EMIS = @DF_DATA_HORA_EMIS,
                            DF_TIPO_OPER = @DF_TIPO_OPER,
                            DF_VALOR_NF = @DF_VALOR_NF,
                            DF_DATA_HORA_PROCESSAMENTO = @DF_DATA_HORA_PROCESSAMENTO,
                            DF_NUM_PROTOCOLO = @DF_NUM_PROTOCOLO,
                            DF_SIT_NF = @DF_SIT_NF,
                            DF_DATA_HORA_EVENTO = @DF_DATA_HORA_EVENTO,
                            DF_TIPO_EVENTO = @DF_TIPO_EVENTO,
                            DF_SEQ_EVENTO = @DF_SEQ_EVENTO,
                            DF_DESC_EVENTO = @DF_DESC_EVENTO,
                            DF_DATA_HORA_AUT_EVENTO = @DF_DATA_HORA_AUT_EVENTO,
                            DF_NUM_PROTOCOLO_EVENTO = @DF_NUM_PROTOCOLO_EVENTO,
                            DF_EVENTO_MANIF_DEST = @DF_EVENTO_MANIF_DEST
                        WHERE DF_NSU = @DF_NSU";
                    }
                    else
                    {
                        // INSERT
                         query = @"INSERT INTO T_DFE (
                            DF_NSU, DF_NUM_CHAVE_ACESSO, DF_CNPJ, DF_RAZ_SOCIAL,
                            DF_INSC_EST, DF_DATA_HORA_EMIS, DF_TIPO_OPER, DF_VALOR_NF,
                            DF_DATA_HORA_PROCESSAMENTO, DF_NUM_PROTOCOLO, DF_SIT_NF,
                            DF_DATA_HORA_EVENTO, DF_TIPO_EVENTO, DF_SEQ_EVENTO,
                            DF_DESC_EVENTO, DF_DATA_HORA_AUT_EVENTO, DF_NUM_PROTOCOLO_EVENTO,
                            DF_EVENTO_MANIF_DEST
                        ) VALUES (
                            @DF_NSU, @DF_NUM_CHAVE_ACESSO, @DF_CNPJ, @DF_RAZ_SOCIAL,
                            @DF_INSC_EST, @DF_DATA_HORA_EMIS, @DF_TIPO_OPER, @DF_VALOR_NF,
                            @DF_DATA_HORA_PROCESSAMENTO, @DF_NUM_PROTOCOLO, @DF_SIT_NF,
                            @DF_DATA_HORA_EVENTO, @DF_TIPO_EVENTO, @DF_SEQ_EVENTO,
                            @DF_DESC_EVENTO, @DF_DATA_HORA_AUT_EVENTO, @DF_NUM_PROTOCOLO_EVENTO,
                            @DF_EVENTO_MANIF_DEST
                        )";
                    }

                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@DF_NSU", DFE.DF_NSU);
                        cmd.Parameters.AddWithValue("@DF_NUM_CHAVE_ACESSO", (object)DFE.DF_NUM_CHAVE_ACESSO ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@DF_CNPJ", (object)DFE.DF_CNPJ ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@DF_RAZ_SOCIAL", (object)DFE.DF_RAZ_SOCIAL ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@DF_INSC_EST", (object)DFE.DF_INSC_EST ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@DF_DATA_HORA_EMIS", (object)DFE.DF_DATA_HORA_EMIS ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@DF_TIPO_OPER", (object)DFE.DF_TIPO_OPER ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@DF_VALOR_NF", (object)DFE.DF_VALOR_NF ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@DF_DATA_HORA_PROCESSAMENTO", (object)DFE.DF_DATA_HORA_PROCESSAMENTO ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@DF_NUM_PROTOCOLO", (object)DFE.DF_NUM_PROTOCOLO ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@DF_SIT_NF", (object)DFE.DF_SIT_NF ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@DF_DATA_HORA_EVENTO", (object)DFE.DF_DATA_HORA_EVENTO ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@DF_TIPO_EVENTO", (object)DFE.DF_TIPO_EVENTO ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@DF_SEQ_EVENTO", (object)DFE.DF_SEQ_EVENTO ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@DF_DESC_EVENTO", (object)DFE.DF_DESC_EVENTO ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@DF_DATA_HORA_AUT_EVENTO", (object)DFE.DF_DATA_HORA_AUT_EVENTO ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@DF_NUM_PROTOCOLO_EVENTO", (object)DFE.DF_NUM_PROTOCOLO_EVENTO ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@DF_EVENTO_MANIF_DEST", (object)DFE.DF_EVENTO_MANIF_DEST ?? DBNull.Value);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            Console.WriteLine("Operação bem-sucedida.");
                        }
                        else
                        {
                            MessageBox.Show("Erro 3 - inserir ou update T_DFE " + DFE.DF_NSU);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro 3 - inserir ou update T_DFE " + ex.Message);
            }
        }

        private static bool VerificarRegistroExistente(T_DFE DFE)
        {
            try
            {
                string connectionString = ConexaoSQL.stringCon;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT 1 FROM T_DFE WHERE DF_NSU = @DF_NSU;";

                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@DF_NSU", DFE.DF_NSU);                       

                        object result = cmd.ExecuteScalar();

                        return result != null;
                    }

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro 4 - ja existe " + ex.Message);
                return false;
            }
        }
        public  static T_DFE SelectNotaChave(string chave)
        {
            try
            {
                string connectionString = ConexaoSQL.stringCon;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT * FROM T_DFE WHERE DF_NUM_CHAVE_ACESSO = @DF_NUM_CHAVE_ACESSO;";

                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@DF_NUM_CHAVE_ACESSO", chave);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read()) // Verifica se há um resultado válido
                            {
                                return new T_DFE
                                {
                                    DF_NSU = reader["DF_NSU"].ToString(),
                                    DF_NUM_CHAVE_ACESSO = reader["DF_NUM_CHAVE_ACESSO"].ToString(),
                                    DF_CNPJ = reader["DF_CNPJ"].ToString(),
                                    DF_RAZ_SOCIAL = reader["DF_RAZ_SOCIAL"].ToString(),
                                    DF_INSC_EST = reader["DF_INSC_EST"].ToString(),
                                    DF_DATA_HORA_EMIS = reader["DF_DATA_HORA_EMIS"] as DateTime?,
                                    DF_TIPO_OPER = reader["DF_TIPO_OPER"].ToString(),
                                    DF_VALOR_NF = reader["DF_VALOR_NF"] as decimal?,
                                    DF_DATA_HORA_PROCESSAMENTO = reader["DF_DATA_HORA_PROCESSAMENTO"] as DateTime?,
                                    DF_NUM_PROTOCOLO = reader["DF_NUM_PROTOCOLO"].ToString(),
                                    DF_SIT_NF = reader["DF_SIT_NF"].ToString(),
                                    DF_DATA_HORA_EVENTO = reader["DF_DATA_HORA_EVENTO"] as DateTime?,
                                    DF_TIPO_EVENTO = reader["DF_TIPO_EVENTO"].ToString(),
                                    DF_SEQ_EVENTO = reader["DF_SEQ_EVENTO"].ToString(),
                                    DF_DESC_EVENTO = reader["DF_DESC_EVENTO"].ToString(),
                                    DF_DATA_HORA_AUT_EVENTO = reader["DF_DATA_HORA_AUT_EVENTO"] as DateTime?,
                                    DF_NUM_PROTOCOLO_EVENTO = reader["DF_NUM_PROTOCOLO_EVENTO"].ToString(),
                                    DF_EVENTO_MANIF_DEST = reader["DF_EVENTO_MANIF_DEST"].ToString()
                                };
                            }
                            else
                            {
                                
                                return new T_DFE();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao buscar chave: " + ex.Message);
                return new T_DFE();
            }

            
        }
    }
}