using System;
using System.Collections.Generic;
using System.Linq;
using GestionCour.Models;

namespace GestionCour.Models
{
    public class AnnuaireContext
    {
        public List<Diplome> Diplomes { get; set; } = new();
        public List<Promotion> Promotions { get; set; } = new();
        public List<Eleve> Eleves { get; set; } = new();

        public AnnuaireContext()
        {
            // Diplomes
            var d1 = new Diplome { Code = "TSR", Nom = "Technicien Supérieur Systèmes et Réseaux", Niveau = 5 };
            var d2 = new Diplome { Code = "DWM", Nom = "Développeur Web et Web Mobile", Niveau = 5 };
            var d3 = new Diplome { Code = "CDA", Nom = "Concepteur Développeur d’Applications", Niveau = 6 };

            Diplomes.AddRange(new[] { d1, d2, d3 });

            // Promotions
            var p1 = new Promotion { Id = 1, Nom = "CDA_001", Debut = DateTime.Now, Fin = DateTime.Now.AddMonths(6), Diplome = d3 };
            var p2 = new Promotion { Id = 2, Nom = "DWM_001", Debut = DateTime.Now, Fin = DateTime.Now.AddMonths(6), Diplome = d2 };

            Promotions.AddRange(new[] { p1, p2 });
            d3.Promotions.Add(p1);
            d2.Promotions.Add(p2);

            // Eleves
            Eleves.Add(new Eleve { Id = 1, Nom = "Sara", Email = "sara@gmail.com", Ville = "Casablanca", Promotion = p1 });
            Eleves.Add(new Eleve { Id = 2, Nom = "Omar", Email = "omar@gmail.com", Ville = "Rabat", Promotion = p1 });
            Eleves.Add(new Eleve { Id = 3, Nom = "Yassine", Email = "yas@gmail.com", Ville = "Marrakech", Promotion = p2 });

            p1.Eleves.AddRange(Eleves.Where(e => e.Promotion == p1));
            p2.Eleves.AddRange(Eleves.Where(e => e.Promotion == p2));
        }
    }
}
