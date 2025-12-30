using System;
using System.Linq;
using GestionCour.Models;

class Program
{
    static void Main(string[] args)
    {
        AnnuaireContext context = new AnnuaireContext();

        // 5️⃣ Diplômes sans promotion
        Console.WriteLine("Liste des diplômes sans promotion :");
        context.Diplomes
            .Where(d => d.Promotions.Count == 0)
            .ToList()
            .ForEach(d => Console.WriteLine(d));

        // 6️⃣ Nombre d’élèves par promotion
        Console.WriteLine("\nNombre d’élèves par promotion :");
        context.Promotions
            .ForEach(p => Console.WriteLine($"{p.Nom} : {p.Eleves.Count} élèves"));

        // 7️⃣ Promotion avec plus d’élèves
        var promoMax = context.Promotions
            .OrderByDescending(p => p.Eleves.Count)
            .FirstOrDefault();

        Console.WriteLine($"\nPromotion avec le plus d’élèves : {promoMax}");

        // 8️⃣ Élèves qui passent le titre CDA
        Console.WriteLine("\nÉlèves passant le titre CDA :");
        context.Eleves
            .Where(e => e.Promotion.Diplome.Code == "CDA")
            .ToList()
            .ForEach(e => Console.WriteLine(e));

        Console.ReadKey();
    }
}

