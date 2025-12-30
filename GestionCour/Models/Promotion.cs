using System;
using System.Collections.Generic;
using GestionCour.Models;

namespace GestionCour.Models
{
    public class Promotion
    {
        public int Id { get; set; }
        public string Nom { get; set; }
        public DateTime Debut { get; set; }
        public DateTime Fin { get; set; }
        public string Adresse { get; set; }
        public Diplome Diplome { get; set; }
        public List<Eleve> Eleves { get; set; } = new List<Eleve>();

        public override string ToString()
        {
            return Nom;
        }
    }
}
