using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Configuration;

namespace KrimIS.orm
{
    public class Database
    {
        private SqlConnection Connection {get; set;}
        private SqlTransaction sqlTransaction {get; set;}
        private string Language {get; set;}
        public Database()
        {
            Connection = new SqlConnection();
            Language = "en";
        }

        public bool Connect(string conString)
        {
            if(Connection.State != System.Data.ConnectionState.Open)
            {
                Connection.ConnectionString = conString;
                Connection.Open();
            }

            return true;
        }

        public bool Connect()
        {
            bool ret = true;
            if(Connection.State != System.Data.ConnectionState.Open)
            {
                ret = Connect(ConfigurationManager.ConnectionStrings["ConnectionStringMsSql"].ConnectionString);
            }

            return ret;
        }

        public void Close()
        {
            Connection.Close();
        }

        public void BeginTransaction()
        {
            sqlTransaction = Connection.BeginTransaction(IsolationLevel.Serializable);
        }

        public void EndTransaction()
        {
            sqlTransaction.Commit();
        }

        public void Rollback()
        {
            sqlTransaction.Rollback();
        }

        public SqlDataReader Select(SqlCommand command)
        {
            SqlDataReader sqlreader = command.ExecuteReader();
            return sqlreader;
        }

        public int ExecuteNonQuery(SqlCommand command)
        {
            int rowNumber = 0;
            rowNumber = command.ExecuteNonQuery();
            return rowNumber;
        }

        public int ExecuteScalar(SqlCommand command)
        {
            int value = 0;
            value = (int)command.ExecuteScalar();
            return value;
        }

        public SqlCommand CreateCommand(string strCommand)
        {
            SqlCommand command = new SqlCommand(strCommand, Connection);
            if (sqlTransaction != null)
            {
                command.Transaction = sqlTransaction;
            }

            return command;
        }

        public static Database Connect(Database pDb)
        {
            Database db;
            if (pDb == null)
            {
                db = new Database();
                db.Connect();
            } else
            {
                db = pDb;
            }
            return db;
        }

        public static void Close(Database pDb, Database db)
        {
            if (pDb == null)
            {
                db.Close();
            }
        }
    }    
}
