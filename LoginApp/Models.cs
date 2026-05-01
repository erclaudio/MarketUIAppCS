using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoginApp
{
    public class Models
    {
        public class Profile
        {
            public int ID { get; set; }
            public string Type { get; set; }
            public string Description { get; set; }
        }
        public class User
        {
            public int ID { get; set; }
            public string Name { get; set; }
            public string Surname { get; set; }
            public string UserType { get; set; }
            public string Passwords { get; set; }
            public int Profile { get; set; }
            public bool Active { get; set; }
        }

        public class Product
        {
            //complete teh product class so that items have ID, name, category, price and quantity
        }
    }
}
