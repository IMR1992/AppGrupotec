using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.OleDb;
using System.Data;

namespace AppGrupotec
{
    public class ConnectionAccess
    {
        private readonly string connectionString =
            "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\\Users\\Mila\\Documents\\MiPrimeraDatabase.accdb";

        public DataTable dtCaragarProyects()
        {
            DataTable dataTable = new DataTable();

            try
            {
                using (OleDbConnection con = new OleDbConnection(connectionString))
                using (OleDbCommand cmd = new OleDbCommand("SELECT * FROM Project", con))
                using (OleDbDataAdapter da = new OleDbDataAdapter(cmd))
                {
                    con.Open();
                    da.Fill(dataTable);
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                // Manejo de errores: puedes registrar el error o lanzar una excepción personalizada
                throw new Exception("Error al cargar los proyectos.", ex);
            }

            return dataTable;
        }
    }
}
