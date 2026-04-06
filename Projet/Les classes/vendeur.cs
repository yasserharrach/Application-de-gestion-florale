using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projet.Les_classes
{
    public class Vendeur : Utilisateur
    {
        public string NumEmploye { get; set; }

        public Vendeur(string nom, string prenom, string email, string numEmploye)
            : base(nom, prenom, email, "Vendeur")
        {
            NumEmploye = numEmploye;
        }

        public void GérerCommande(Commande commande)
        {
            Console.WriteLine($"Vendeur {Prenom} {Nom} gère la commande #{commande.Id}.");
        }

        public void ValiderCommande(Commande commande)
        {
            Console.WriteLine($"Commande #{commande.Id} validée par {Prenom} {Nom}.");
            
        }

        public void AnnulerCommande(Commande commande)
        {
            Console.WriteLine($"Commande #{commande.Id} annulée par {Prenom} {Nom}.");
            
        }
    }
}
