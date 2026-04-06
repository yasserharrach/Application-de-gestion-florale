using System;

namespace Projet.Les_classes
{
    public class Fleur : Article
    {
        public override string Nom { get; } 
        public string Couleur { get; set; }
        public string Description { get; set; }
        private float _prix;

        public Fleur() { }

        public Fleur(string nom, string couleur, float prix, string description)
        {
            Nom = nom;
            Couleur = couleur;
            _prix = prix;
            Description = description;
        }

        public override float Prix => _prix;
    }
}
