using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoginApp
{
    public class ResponseModel
    {
        public class Response_Profiles
        {
            public List<Models.Profile>  ListProfiles { get; set; }
            public string Info { get; set; }
        }
        public class Response_USers
        {
            public List<Models.User> ListUsers { get; set; }
            public string Info { get; set; }
        }

        public class Response_Products
        {
            // complete the response model for products so that it has a list of products and an info string
        }
    }
}
