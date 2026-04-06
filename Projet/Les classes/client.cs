using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projet.Les_classes
{
    public class Client : Utilisateur
    {
        public string Adresse { get; set; }

        public Client(string nom, string prenom, string email, string adresse)
            : base(nom, prenom, email, "Client")
        {
            Adresse = adresse;
        }

        public void Commander(Bouquet bouquet)
        {
            Console.WriteLine($"{Prenom} {Nom} a commandé le bouquet {bouquet.Nom} à {bouquet.Prix} $.");
        }
    }
}

