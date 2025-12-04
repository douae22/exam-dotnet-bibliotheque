using System;
using System.Globalization;

namespace BibliothequeNumerique
{
    public class DocumentPDF : Document
    {
        public double TailleEnMo { get; set; }

        public DocumentPDF(Guid id, string titre, string auteur, int annee, double tailleEnMo)
            : base(id, titre, auteur, annee)
        {
            TailleEnMo = tailleEnMo;
        }

        public override void AfficherDetails()
        {
            Console.WriteLine($"[PDF] {ToString()}, Taille: {TailleEnMo.ToString("F2", CultureInfo.InvariantCulture)} Mo");
        }
    }
}
