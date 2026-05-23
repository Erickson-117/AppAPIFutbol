using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppFutbol
{
    public class Team
    {
        public string name { get; set; }

        public int founded { get; set; }

        public string venue { get; set; }

        public string crest { get; set; }
        public Coach coach { get; set; }
    }
}
