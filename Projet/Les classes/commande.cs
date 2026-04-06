using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



    namespace Projet.Les_classes
    {
        public class Commande
        {
            private static int compteur = 0;

            public int Id { get; set; }
            public Client Client { get; set; }
            public Vendeur Vendeur { get; set; }
            public List<Article> Articles { get; set; } = new();
            public string Statut { get; set; } = "En attente";

            public float MontantTotal => Articles.Sum(a => a.Prix);

            public Commande(Client client, Vendeur vendeur)
            {
                Client = client;
                Vendeur = vendeur;
                Id = ++compteur;
            }

            public void Valider()
            {
                Statut = "Validée";
                Console.WriteLine($"Commande #{Id} validée. Montant total : {MontantTotal}$");
            }

            public void Annuler()
            {
                Statut = "Annulée";
                Console.WriteLine($"Commande #{Id} annulée.");
            }

            public void AfficherContenu()
            {
                Console.WriteLine($"Commande #{Id} - Client : {Client.Prenom} {Client.Nom}, Vendeur : {Vendeur.Prenom} {Vendeur.Nom}");
                foreach (var article in Articles)
                {
                    Console.WriteLine($"- {article.Nom} : {article.Prix}$");
                }
                Console.WriteLine($"Total : {MontantTotal}$ | Statut : {Statut}");
            }
        }
    }
