using System.Collections.Generic;

namespace LoginApp.Models;

public class ResponseProfile
{
    public List<Profile> Profiles { get; set; }
    public string Info { get; set; }
}
