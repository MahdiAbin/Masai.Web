using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Persistent.Dapper
{
    public class DapperContext
    {
        private readonly string _connectionString;

        public DapperContext(string connectionString)
        {
            _connectionString = connectionString;
        }

        public  IDbConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        }

        public string OrderItems => "[order].Items";
        public string UserAddrss => "[user].Addresses";
    }
}
