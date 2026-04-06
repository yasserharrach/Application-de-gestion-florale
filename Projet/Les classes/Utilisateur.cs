using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projet.Les_classes
{
    public abstract class Utilisateur
    {
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public string Email { get; set; }
        public string TypeUtilisateur { get; set; }

        public Utilisateur(string nom, string prenom, string email, string typeUtilisateur)
        {
            Nom = nom;
            Prenom = prenom;
            Email = email;
            TypeUtilisateur = typeUtilisateur;
        }

        public virtual void Login()
        {
            Console.WriteLine($"{TypeUtilisateur} {Prenom} {Nom} s'est connecté.");
        }

        public virtual void Logout()
        {
            Console.WriteLine($"{TypeUtilisateur} {Prenom} {Nom} s'est déconnecté.");
        }
    }
}
