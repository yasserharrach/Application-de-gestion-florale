using Projet.Les_classes;
using Projet.CSV_Json;
using System.Globalization;
using System.IO;

Console.WriteLine("🌸 Application de gestion des fleurs - Démonstration complète 🌸");

try
{
    
    string basePath = AppDomain.CurrentDomain.BaseDirectory;
    string projectPath = Path.GetFullPath(Path.Combine(basePath, @"..\..\..\"));
    string cheminCsv = Path.Combine(projectPath, "CSV-Json", "fleurs_db.csv");
    string cheminJson = Path.Combine(projectPath, "CSV-Json", "factures.json");

    if (!File.Exists(cheminCsv))
    {
        Console.WriteLine($"❌ Le fichier CSV est introuvable : {cheminCsv}");
        return;
    }

    List<Fleur> fleurs = new();
    var lignes = File.ReadAllLines(cheminCsv);

    for (int i = 1; i < lignes.Length; i++)
    {
        var champs = lignes[i].Split(',');
        string nom = champs[0];
        float prix = float.Parse(champs[1], CultureInfo.InvariantCulture);
        string couleur = champs[2];
        string description = champs[3];

        fleurs.Add(new Fleur(nom, couleur, prix, description));
    }

    Console.WriteLine("\n✅ Fleurs importées :\n");
    foreach (var fleur in fleurs)
        Console.WriteLine($"• {fleur.Nom} ({fleur.Couleur}) - {fleur.Prix}$ - {fleur.Description}");

    
    var client = new Client("Yasser", "Harrach", "yasser@email.com", "123 rue des Roses");
    var vendeur = new Vendeur("Serine", "Ait Djoudi Oufella", "Serine@email.com", "EMP001");

    
    var bouquet = new Bouquet();
    bouquet.Fleurs.Add(fleurs[0]); 
    bouquet.Fleurs.Add(fleurs[1]); 
    bouquet.Message = "Joyeux anniversaire, maman !";

   
    var commande = new Commande(client, vendeur);
    commande.Articles.Add(bouquet);
    commande.Valider();

    
    var facture = new Facture(commande, MoyenPaiement.Credit);

   
    List<Facture> factures = new() { facture };
    JsonHelper.SauvegarderEnJson(cheminJson, factures);

    
    Console.WriteLine("\n🧾 Facture générée :\n");
    facture.AfficherFacture();

    Console.WriteLine($"\n📁 Facture sauvegardée dans : {cheminJson}");
}
catch (Exception ex)
{
    Console.WriteLine($"\n❌ Erreur : {ex.Message}");
}
