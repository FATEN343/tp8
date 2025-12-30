using System.Collections.Generic;
using GestionCour.Models;

namespace GestionCour.Models
{
    public class Diplome
    {
        public string Code { get; set; }
        public string Nom { get; set; }
        public int Niveau { get; set; }
        public List<Promotion> Promotions { get; set; } = new List<Promotion>();

        public override string ToString()
        {
            return Nom;
        }
    }
}
