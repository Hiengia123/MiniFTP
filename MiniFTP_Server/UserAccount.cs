using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniFTP_Server
{
    public class UserAccount
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string RootPath { get; set; }
        public string Permission { get; set; }
    }
}
