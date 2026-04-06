using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projet.Les_classes
{
    public class Proprietaire : Utilisateur
    {
        public Proprietaire(string nom, string prenom, string email)
            : base(nom, prenom, email, "Propriétaire")
        {
        }

        public void GererMagasin()
        {
            Console.WriteLine($"Le propriétaire {Prenom} {Nom} gère la boutique.");
        }
    }
}
