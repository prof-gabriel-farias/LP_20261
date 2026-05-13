using ProjetoLinguagem2026_1.DAO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoLinguagem2026_1.Model
{
    public class Pessoa
    {
        public int Pessoa_ID { get; set; }
        public string? Nome { get; set; }
        public string? CPF { get; set; }
        public string? Matricula { get; set; }
        public string? Email { get; set; }
        public string? Endereco { get; set; }

        public List<Pessoa> getPessoas()
        {
            Pessoa p = new Pessoa();

            SqlDataAdapter dataAdapter = new ConnectionSQL().MountQueryDataTable("SELECT * FROM PESSOA");

            DataSet oDataSet = new DataSet();
            dataAdapter.Fill(oDataSet);
            DataTable oDataTable = new DataTable();
            oDataTable = oDataSet.Tables[0];

            List<Pessoa> lista = oDataTable.AsEnumerable().Select(row => new Pessoa
            {
                Pessoa_ID = row.Field<int>("Pessoa_ID"),
                CPF = row.Field<string>("CPF"),
                Matricula = row.Field<string>("Matricula"),
                Email = row.Field<string>("Email"),
                Endereco = row.Field<string>("Endereco"),
                Nome = row.Field<string>("Nome")
            }).ToList();
            return lista;
        }
        public string insertPessoa(Pessoa pessoa)
        {
            ConnectionSQL conn = new ConnectionSQL();
            SqlCommand cmd = conn.MountQuery(
             @"INSERT INTO PESSOA
                (Nome,CPF,Matricula,Email,Endereco)          
                VALUES (@P1,@P2,@P3,@P4,@P5)" );
            cmd.Parameters.AddWithValue("P1", pessoa.Nome);
            cmd.Parameters.AddWithValue("P2", pessoa.CPF);
            cmd.Parameters.AddWithValue("P3", pessoa.Matricula);
            cmd.Parameters.AddWithValue("P4", pessoa.Email);
            cmd.Parameters.AddWithValue("P5", pessoa.Endereco);
            conn.conn.Open();
            cmd.ExecuteNonQuery();
            conn.conn.Close();
            
            return "Cadastro Efetuado, porém ainda não tratei se deu certo";
        }
        public string deletePessoa (int ID)
        {
            ConnectionSQL conn = new ConnectionSQL();
            SqlCommand cmd = conn.MountQuery(
             @"DELETE FROM PESSOA WHERE Pessoa_ID = @P1");
            cmd.Parameters.AddWithValue("P1", ID);
            conn.conn.Open();
            cmd.ExecuteNonQuery();
            conn.conn.Close();

            return "Registro Deletado do Sistema";
        }
    }
}
