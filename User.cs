using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaSerializacion
{
    public class User
    {
        public string Name { get; set; }
        public string Surname { get; set; }
        public string Birthday { get; set; }
        public string Sex { get; set; }
        public bool IsStudent { get; set; }
        public List<string> Skills { get; set; }

    }
}
