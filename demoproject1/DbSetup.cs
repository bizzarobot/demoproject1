using Microsoft.Data.SqlClient;

namespace demoproject1
{
    
    static class DbSetup
    {
        public static void EnsureCreated()
        {
            
            using (SqlConnection con = new SqlConnection(Db.MasterConnectionString))
            {
                con.Open();
                new SqlCommand("IF DB_ID('winformdb') IS NULL CREATE DATABASE winformdb;", con)
                    .ExecuteNonQuery();
            }

            using (SqlConnection con = new SqlConnection(Db.ConnectionString))
            {
                con.Open();

                
                new SqlCommand(@"
                    IF OBJECT_ID('dbo.users') IS NULL
                    BEGIN
                        CREATE TABLE dbo.users (
                            id INT IDENTITY(1,1) PRIMARY KEY,
                            username VARCHAR(50) NOT NULL UNIQUE,
                            password VARCHAR(50) NOT NULL
                        );

                        INSERT INTO dbo.users (username, password) VALUES
                            ('admin',  '1234'),
                            ('rahim',  '1111'),
                            ('karim',  '2222'),
                            ('nusrat', '3333'),
                            ('sadia',  '4444'),
                            ('tanvir', '5555');
                    END", con).ExecuteNonQuery();
            }
        }
    }
}