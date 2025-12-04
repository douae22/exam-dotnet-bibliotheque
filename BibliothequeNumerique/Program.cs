using System;
using System.Globalization;

namespace BibliothequeNumerique
{
    public static class Program
    {
        private static readonly Bibliotheque Bibliotheque = new Bibliotheque();

        public static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            bool quitter = false;

            while (!quitter)
            {
                AfficherMenu();
                Console.Write("Votre choix : ");
                string? choix = Console.ReadLine();

                Console.WriteLine();

                switch (choix)
                {
                    case "1":
                        AjouterDocumentDepuisSaisie();
                        break;
                    case "2":
                        Bibliotheque.AfficherTous();
                        break;
                    case "3":
                        RechercherParMotCle();
                        break;
                    case "4":
                        SupprimerDocumentParId();
                        break;
                    case "5":
                        SauvegarderBibliotheque();
                        break;
                    case "6":
                        ChargerBibliotheque();
                        break;
                    case "7":
                        quitter = true;
                        Console.WriteLine("Au revoir.");
                        break;
                    default:
                        Console.WriteLine("Choix invalide, veuillez réessayer.");
                        break;
                }

                Console.WriteLine();
            }
        }

        private static void AfficherMenu()
        {
            Console.WriteLine("===== MINI BIBLIOTHÈQUE NUMÉRIQUE =====");
            Console.WriteLine("1. Ajouter un document");
            Console.WriteLine("2. Afficher tous les documents");
            Console.WriteLine("3. Rechercher par mot-clé");
            Console.WriteLine("4. Supprimer un document");
            Console.WriteLine("5. Sauvegarder dans un fichier");
            Console.WriteLine("6. Charger depuis un fichier");
            Console.WriteLine("7. Quitter");
            Console.WriteLine("=======================================");
        }

        private static void AjouterDocumentDepuisSaisie()
        {
            try
            {
                Console.WriteLine("Type de document à ajouter :");
                Console.WriteLine("1. Livre");
                Console.WriteLine("2. Magazine");
                Console.WriteLine("3. Document PDF");
                Console.Write("Votre choix : ");
                string? choixType = Console.ReadLine();

                Console.Write("Titre : ");
                string? titre = Console.ReadLine() ?? string.Empty;

                Console.Write("Auteur : ");
                string? auteur = Console.ReadLine() ?? string.Empty;

                Console.Write("Année : ");
                if (!int.TryParse(Console.ReadLine(), out int annee))
                {
                    Console.WriteLine("Année invalide.");
                    return;
                }

                Guid id = Guid.NewGuid();

                switch (choixType)
                {
                    case "1":
                        Console.Write("Nombre de pages : ");
                        if (!int.TryParse(Console.ReadLine(), out int nbPages))
                        {
                            Console.WriteLine("Nombre de pages invalide.");
                            return;
                        }
                        var livre = new Livre(id, titre, auteur, annee, nbPages);
                        Bibliotheque.AjouterDocument(livre);
                        Console.WriteLine("Livre ajouté avec succès.");
                        break;

                    case "2":
                        Console.Write("Numéro de magazine : ");
                        if (!int.TryParse(Console.ReadLine(), out int numero))
                        {
                            Console.WriteLine("Numéro invalide.");
                            return;
                        }
                        var magazine = new Magazine(id, titre, auteur, annee, numero);
                        Bibliotheque.AjouterDocument(magazine);
                        Console.WriteLine("Magazine ajouté avec succès.");
                        break;

                    case "3":
                        Console.Write("Taille en Mo : ");
                        if (!double.TryParse(Console.ReadLine(), NumberStyles.Any, CultureInfo.InvariantCulture, out double tailleMo))
                        {
                            Console.WriteLine("Taille invalide.");
                            return;
                        }
                        var pdf = new DocumentPDF(id, titre, auteur, annee, tailleMo);
                        Bibliotheque.AjouterDocument(pdf);
                        Console.WriteLine("Document PDF ajouté avec succès.");
                        break;

                    default:
                        Console.WriteLine("Type de document invalide.");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur lors de l'ajout du document : " + ex.Message);
            }
        }

        private static void RechercherParMotCle()
        {
            Console.Write("Mot-clé (titre ou auteur) : ");
            string? motCle = Console.ReadLine();

            try
            {
                var resultats = Bibliotheque.Rechercher(motCle ?? string.Empty);
                Console.WriteLine($"{resultats.Count} document(s) trouvé(s) :");
                foreach (var doc in resultats)
                {
                    doc.AfficherDetails();
                }
            }
            catch (DocumentNonTrouveException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur lors de la recherche : " + ex.Message);
            }
        }

        private static void SupprimerDocumentParId()
        {
            Console.Write("Id du document à supprimer : ");
            string? idTexte = Console.ReadLine();

            if (!Guid.TryParse(idTexte, out Guid id))
            {
                Console.WriteLine("Identifiant invalide.");
                return;
            }

            try
            {
                Bibliotheque.SupprimerDocument(id);
                Console.WriteLine("Document supprimé avec succès.");
            }
            catch (DocumentNonTrouveException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur lors de la suppression : " + ex.Message);
            }
        }

        private static void SauvegarderBibliotheque()
        {
            Console.Write("Chemin du fichier de sauvegarde (ex: bibliotheque_sauvegarde.txt) : ");
            string? chemin = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(chemin))
            {
                Console.WriteLine("Chemin invalide.");
                return;
            }

            Bibliotheque.Sauvegarder(chemin);
        }

        private static void ChargerBibliotheque()
        {
            Console.Write("Chemin du fichier à charger : ");
            string? chemin = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(chemin))
            {
                Console.WriteLine("Chemin invalide.");
                return;
            }

            Bibliotheque.Charger(chemin);
        }
    }
}
