using LoginApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoginApp.Models
{
    public class ResponseProfile
    {
        public List<Profile> Profiles { get; set; }
        public string Info { get; set; }
    }
}
