using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace login
{
    public class Modelo
    {
        public class Usuario
        {
            public int Id { get; set; }
            public int Login { get; set; }
            public int SenhaHash { get; set; }

        }
    }
}
