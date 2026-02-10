using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class Aluno : Base
    {
        public string? Name { get; set; }
        public string? Telefone { get; set; }
        public string? Email { get; set; }
    }
}
