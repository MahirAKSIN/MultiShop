using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using MultiShop.Comment.Entities;
using System.Collections.Generic;
using System.Data;

namespace MultiShop.Comment.Context
{
    public class CommentContext:DbContext
    {
        private readonly IConfiguration _configuration;
        private readonly string _connectionString;

        public CommentContext(IConfiguration configuration)
        {
            _configuration = configuration;
            _connectionString = _configuration.GetConnectionString("DefaultConnection");
        }
                  
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=localhost,1442;Initial Catalog=MultiShopCommentDb;User Id=sa;Password=MHRm1858!;TrustServerCertificate=True");
        }
        public DbSet<UserComment> UserComments { get; set; }
        public IDbConnection createConnection() => new SqlConnection(_connectionString);
    }
}
