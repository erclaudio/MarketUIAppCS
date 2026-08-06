using System.Collections.Generic;

namespace LoginApp.Models;

public class ResponseUser
{
    public List<User> Users { get; set; }
    public string Info { get; set; }
}
