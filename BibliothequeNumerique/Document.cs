using System;

namespace BibliothequeNumerique
{
    public abstract class Document
    {
        public Guid Id { get; set; }
        public string Titre { get; set; }
        public string Auteur { get; set; }
        public int Annee { get; set; }

        protected Document(Guid id, string titre, string auteur, int annee)
        {
            Id = id;
            Titre = titre;
            Auteur = auteur;
            Annee = annee;
        }

        public abstract void AfficherDetails();

        public override string ToString()
        {
            return $"[{Id}] {Titre} - {Auteur} ({Annee})";
        }
    }
}
