using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoginApp.Models
{
    public class ResponseUser
    {
        public List<User> Users { get; set; }
        public string Info { get; set; }
    }
}
