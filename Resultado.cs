using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaseAlturaSuperficie20095036
{
    public class Resultado
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        // Cambiado de Numero1 a Base
        public string? Base { get; set; }

        // Cambiado de Numero2 a Altura
        public string? Altura { get; set; }

        // Cambiado de Suma a Area
        public string? Area { get; set; }
    }
}
