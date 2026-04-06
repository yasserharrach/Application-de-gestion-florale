using System;
using System.Collections.Generic;
using System.Linq;

namespace Projet.Les_classes
{
    public class Bouquet : Article
    {
        public List<Fleur> Fleurs { get; set; } = new();
        public string Message { get; set; }

        public override string Nom => "Bouquet personnalisé";

        public override float Prix =>
            Fleurs.Sum(f => f.Prix) + 2 + (string.IsNullOrWhiteSpace(Message) ? 0 : 1);

        public void EnregistrerModele(string nomModele)
        {
            
        }
    }
}
