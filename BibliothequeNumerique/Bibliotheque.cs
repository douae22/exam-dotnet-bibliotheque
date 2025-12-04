using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace BibliothequeNumerique
{
    public class Bibliotheque
    {
        private readonly List<Document> _documents = new List<Document>();

        public void AjouterDocument(Document d)
        {
            if (d == null) throw new ArgumentNullException(nameof(d));
            _documents.Add(d);
        }

        public void SupprimerDocument(Guid id)
        {
            var doc = _documents.Find(d => d.Id == id);
            if (doc == null)
            {
                throw new DocumentNonTrouveException($"Document avec Id {id} introuvable.");
            }

            _documents.Remove(doc);
        }

        public List<Document> Rechercher(string motCle)
        {
            motCle ??= string.Empty;
            motCle = motCle.Trim();

            var resultats = _documents.FindAll(d =>
                d.Titre.Contains(motCle, StringComparison.OrdinalIgnoreCase) ||
                d.Auteur.Contains(motCle, StringComparison.OrdinalIgnoreCase));

            if (resultats.Count == 0)
            {
                throw new DocumentNonTrouveException($"Aucun document ne correspond au mot-clé '{motCle}'.");
            }

            return resultats;
        }

        public void AfficherTous()
        {
            if (_documents.Count == 0)
            {
                Console.WriteLine("Aucun document dans la bibliothèque.");
                return;
            }

            foreach (var doc in _documents)
            {
                doc.AfficherDetails();
            }
        }

        // Sauvegarde CSV : Type;Id;Titre;Auteur;Annee;ProprieteSpecifique
        public void Sauvegarder(string cheminFichier)
        {
            try
            {
                using (FileStream fs = new FileStream(cheminFichier, FileMode.Create, FileAccess.Write))
                using (StreamWriter writer = new StreamWriter(fs))
                {
                    foreach (var doc in _documents)
                    {
                        string type;
                        string valeurSpecifique;

                        if (doc is Livre livre)
                        {
                            type = "LIVRE";
                            valeurSpecifique = livre.NombrePages.ToString();
                        }
                        else if (doc is Magazine magazine)
                        {
                            type = "MAGAZINE";
                            valeurSpecifique = magazine.Numero.ToString();
                        }
                        else if (doc is DocumentPDF pdf)
                        {
                            type = "PDF";
                            valeurSpecifique = pdf.TailleEnMo.ToString(CultureInfo.InvariantCulture);
                        }
                        else
                        {
                            continue;
                        }

                        string titre = doc.Titre.Replace(";", ",");
                        string auteur = doc.Auteur.Replace(";", ",");

                        string ligne = string.Join(";", new[]
                        {
                            type,
                            doc.Id.ToString(),
                            titre,
                            auteur,
                            doc.Annee.ToString(),
                            valeurSpecifique
                        });

                        writer.WriteLine(ligne);
                    }
                }

                Console.WriteLine($"Sauvegarde réussie vers '{cheminFichier}'.");
            }
            catch (IOException ioEx)
            {
                Console.WriteLine("Erreur d'accès au fichier lors de la sauvegarde : " + ioEx.Message);
            }
            catch (UnauthorizedAccessException uaEx)
            {
                Console.WriteLine("Droits insuffisants pour accéder au fichier : " + uaEx.Message);
            }
        }

        public void Charger(string cheminFichier)
        {
            if (!File.Exists(cheminFichier))
            {
                Console.WriteLine($"Fichier '{cheminFichier}' introuvable.");
                return;
            }

            try
            {
                using (FileStream fs = new FileStream(cheminFichier, FileMode.Open, FileAccess.Read))
                using (StreamReader reader = new StreamReader(fs))
                {
                    _documents.Clear();

                    string? ligne;
                    int numeroLigne = 0;
                    while ((ligne = reader.ReadLine()) != null)
                    {
                        numeroLigne++;
                        if (string.IsNullOrWhiteSpace(ligne))
                            continue;

                        string[] parties = ligne.Split(';');
                        if (parties.Length != 6)
                        {
                            Console.WriteLine($"Format de fichier incorrect à la ligne {numeroLigne}.");
                            continue;
                        }

                        string type = parties[0];
                        if (!Guid.TryParse(parties[1], out Guid id))
                        {
                            Console.WriteLine($"Identifiant invalide à la ligne {numeroLigne}.");
                            continue;
                        }

                        string titre = parties[2];
                        string auteur = parties[3];

                        if (!int.TryParse(parties[4], out int annee))
                        {
                            Console.WriteLine($"Année invalide à la ligne {numeroLigne}.");
                            continue;
                        }

                        try
                        {
                            Document? doc = null;
                            switch (type.ToUpperInvariant())
                            {
                                case "LIVRE":
                                    if (int.TryParse(parties[5], out int nbPages))
                                    {
                                        doc = new Livre(id, titre, auteur, annee, nbPages);
                                    }
                                    else
                                    {
                                        Console.WriteLine($"Nombre de pages invalide à la ligne {numeroLigne}.");
                                    }
                                    break;

                                case "MAGAZINE":
                                    if (int.TryParse(parties[5], out int numero))
                                    {
                                        doc = new Magazine(id, titre, auteur, annee, numero);
                                    }
                                    else
                                    {
                                        Console.WriteLine($"Numéro de magazine invalide à la ligne {numeroLigne}.");
                                    }
                                    break;

                                case "PDF":
                                    if (double.TryParse(parties[5], NumberStyles.Any, CultureInfo.InvariantCulture, out double tailleMo))
                                    {
                                        doc = new DocumentPDF(id, titre, auteur, annee, tailleMo);
                                    }
                                    else
                                    {
                                        Console.WriteLine($"Taille du PDF invalide à la ligne {numeroLigne}.");
                                    }
                                    break;

                                default:
                                    Console.WriteLine($"Type de document inconnu '{type}' à la ligne {numeroLigne}.");
                                    break;
                            }

                            if (doc != null)
                            {
                                _documents.Add(doc);
                            }
                        }
                        catch (FormatException)
                        {
                            Console.WriteLine($"Format de données incorrect à la ligne {numeroLigne}.");
                        }
                    }
                }

                Console.WriteLine($"Chargement terminé depuis '{cheminFichier}'.");
            }
            catch (IOException ioEx)
            {
                Console.WriteLine("Erreur d'accès au fichier lors du chargement : " + ioEx.Message);
            }
            catch (UnauthorizedAccessException uaEx)
            {
                Console.WriteLine("Droits insuffisants pour accéder au fichier : " + uaEx.Message);
            }
        }
    }
}
