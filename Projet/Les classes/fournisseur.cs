using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projet.Les_classes
{
    public class Fournisseur : Utilisateur
    {
        public string Compagnie { get; set; }

        public Fournisseur(string nom, string prenom, string email, string compagnie)
            : base(nom, prenom, email, "Fournisseur")
        {
            Compagnie = compagnie;
        }

        public void FournirFleur(Fleur fleur)
        {
            Console.WriteLine($"Le fournisseur {Prenom} {Nom} ({Compagnie}) a fourni la fleur {fleur.Nom}.");
            
        }
    }
}
