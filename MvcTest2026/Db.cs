using Dapper;
using Microsoft.Data.Sqlite;

namespace MvcTest2026
{
    using Models;
    public class Db
    {
        private string dataSource = "Data Source=db.db";

        public Db()
        {
            using (SqliteConnection con = new SqliteConnection(dataSource))
            {
                con.Execute("CREATE TABLE IF NOT EXISTS Firmy (Id INTEGER PRIMARY KEY AUTOINCREMENT," +
                    " Nazev TEXT NOT NULL," +
                    " Dic TEXT NOT NULL," +
                    " PocetZamestnancu INTEGER NOT NULL," +
                    " PravniForma TEXT NOT NULL," +
                    " Poznamka TEXT)");
            }
        }

        public void Insert(CompanyModel model)
        {
            using (SqliteConnection con = new SqliteConnection(dataSource))
            {
                string sql = "INSERT INTO Firmy(Nazev,Dic,PocetZamestnancu,PravniForma,Poznamka)" +
                    " VALUES(@Nazev,@Dic,@PocetZamestnancu,@PravniForma,@Poznamka)";

                con.Execute(sql, new
                {
                    Nazev = model.Nazev,
                    Dic = model.Dic,
                    PocetZamestnancu = model.PocetZamestnancu,
                    PravniForma = model.PravniForma,
                    Poznamka = model.Poznamka
                });
            }
        }
        public List<CompanyModel> Select() {
            using (SqliteConnection con = new SqliteConnection(dataSource)) {

                string sql = "Select * from Firmy";

                return con.Query<CompanyModel>(sql).ToList();
            }
        }

        public void Delete(string Nazev)
        {
            using (SqliteConnection con = new SqliteConnection(dataSource))
            {
                string sql = "Delete from Firmy where Nazev = @Nazev";
                con.Execute(sql, new { Nazev = Nazev });
            }
        }
    }
}
