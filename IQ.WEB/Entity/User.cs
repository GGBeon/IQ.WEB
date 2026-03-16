using SqlSugar;
using System.Diagnostics.CodeAnalysis;

namespace IQ.WEB.Entity
{
    [SugarTable("Users")]
    public class User
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public int Id { get; set; }

        public string Nickname { get; set; }

        public  string OpenId { get; set; }

  
    }
}
