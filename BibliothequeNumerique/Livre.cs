using System;

namespace BibliothequeNumerique
{
    public class Livre : Document
    {
        public int NombrePages { get; set; }

        public Livre(Guid id, string titre, string auteur, int annee, int nombrePages)
            : base(id, titre, auteur, annee)
        {
            NombrePages = nombrePages;
        }

        public override void AfficherDetails()
        {
            Console.WriteLine($"[LIVRE] {ToString()}, Pages: {NombrePages}");
        }
    }
}
