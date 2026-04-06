using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projet.CSV_Json
{
    using System.Collections.Generic;
    using System.IO;
    using Newtonsoft.Json;

    public static class JsonHelper
    {
        public static void SauvegarderEnJson<T>(string cheminJson, List<T> objets)
        {
            string json = JsonConvert.SerializeObject(objets, Formatting.Indented);
            File.WriteAllText(cheminJson, json);
        }
    }

}
