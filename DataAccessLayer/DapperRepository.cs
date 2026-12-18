using Dapper;
using Model;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
namespace DataAccessLayer
{
    public class DapperRepository : IRepository<Film>
    {
        private readonly string _connectionString;

        public DapperRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public IEnumerable<Film> GetList()
        {
            using (IDbConnection db = new SqlConnection(_connectionString))
            {
                return db.Query<Film>("SELECT * FROM Films").ToList();
            }
        }

        public Film GetFilm(int id)
        {
            using (IDbConnection db = new SqlConnection(_connectionString))
            {
                return db.QueryFirstOrDefault<Film>(
                    "SELECT * FROM Films WHERE Id = @Id", new { Id = id });
            }
        }

        public void Create(Film item)
        {
            using (IDbConnection db = new SqlConnection(_connectionString))
            {
                db.Execute(
                    "INSERT INTO Films (Id, Title, Description, Duration, Grade) " +
                    "VALUES(@Id, @Title, @Description, @Duration, @Grade)", item);
            }
        }

        public void Update(Film item)
        {
            using (IDbConnection db = new SqlConnection(_connectionString))
            {
                db.Execute(
                    "UPDATE Films SET Title = @Title, Description = @Description, " +
                    "Duration = @Duration, Grade = @Grade WHERE Id = @Id", item);
            }
        }

        public void Delete(int id)
        {
            using (IDbConnection db = new SqlConnection(_connectionString))
            {
                db.Execute("DELETE FROM Films WHERE Id = @Id", new { Id = id });
            }
        }
    }
}
