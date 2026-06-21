using System;
using System.Collections.Generic;
using Npgsql;

namespace Millio.DataAccess
{
    public abstract class BaseRepository<T>
    {
        protected readonly DatabaseHelper Db = new DatabaseHelper();
        protected NpgsqlConnection OpenConnection() { var conn = Db.GetConnection(); conn.Open(); return conn; }

        protected int ExecuteNonQuery(string sql, params NpgsqlParameter[] parameters)
        {
            using (var conn = OpenConnection())
            using (var cmd = new NpgsqlCommand(sql, conn)) { cmd.Parameters.AddRange(parameters); return cmd.ExecuteNonQuery(); }
        }

        protected object ExecuteScalar(string sql, params NpgsqlParameter[] parameters)
        {
            using (var conn = OpenConnection())
            using (var cmd = new NpgsqlCommand(sql, conn)) { cmd.Parameters.AddRange(parameters); return cmd.ExecuteScalar(); }
        }

        protected List<T> ExecuteQuery(string sql, Func<NpgsqlDataReader, T> map, params NpgsqlParameter[] parameters)
        {
            var list = new List<T>();
            using (var conn = OpenConnection())
            using (var cmd = new NpgsqlCommand(sql, conn)) { cmd.Parameters.AddRange(parameters); using (var reader = cmd.ExecuteReader()) while (reader.Read()) list.Add(map(reader)); }
            return list;
        }

        public abstract List<T> GetAll();
        public abstract bool Create(T entity);
        public abstract bool Update(T entity);
        public abstract bool Delete(int id);
    }
}
