namespace demoproject1
{
    
    static class Db
    {
        const string Server = @"(localdb)\MSSQLLocalDB";

        
        public const string ConnectionString =
            "Data Source=" + Server + ";Initial Catalog=winformdb;Integrated Security=True;Trust Server Certificate=True";

        
        public const string MasterConnectionString =
            "Data Source=" + Server + ";Initial Catalog=master;Integrated Security=True;Trust Server Certificate=True";
    }
}