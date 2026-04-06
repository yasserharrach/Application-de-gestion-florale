using System;
using System.Linq;

namespace Projet.Les_classes
{
    public class Facture
    {
        
        public static int Compteur = 1;

       
        public int NumFacture { get; set; }
        public DateTime Date { get; set; }
        public Commande Commande { get; set; }
        public float Montant { get; set; }
        public MoyenPaiement MoyenPaiement { get; set; }

        
        public Facture(Commande commande, MoyenPaiement moyenPaiement)
        {
            Commande = commande;
            MoyenPaiement = moyenPaiement;
            NumFacture = Compteur++;
            Date = DateTime.Now;
            Montant = commande.Articles.Sum(a => a.Prix);
        }

        
        public void AfficherFacture()
        {
            Console.WriteLine();
            Console.WriteLine("═══════════════════════════════════════");
            Console.WriteLine($"FACTURE #{NumFacture} - {Date:yyyy-MM-dd}");
            Console.WriteLine("═══════════════════════════════════════");
            Console.WriteLine($"Client : {Commande.Client.Prenom} {Commande.Client.Nom}\n");

            Console.WriteLine("Articles commandés :");

            foreach (var article in Commande.Articles)
            {
                Console.WriteLine($"   • {article.Nom} ............. {article.Prix.ToString("0.00")}$");
            }

            Console.WriteLine("\n---------------------------------------");
            Console.WriteLine($"Montant total     : {Montant.ToString("0.00")}$");
            Console.WriteLine($"Mode de paiement  : {MoyenPaiement}");
            Console.WriteLine("═══════════════════════════════════════\n");
        }


    }
}
