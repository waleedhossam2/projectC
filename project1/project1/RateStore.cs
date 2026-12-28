using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace project1
{
    public class DayRates
    {
        public DateTime Date { get; set; }
        public string Base { get; set; }
        public Dictionary<string, decimal> Rates { get; set; }
    }

    public static class RateStore
    {
        // الأرشيف مرتب حسب التاريخ
        public static SortedList<DateTime, DayRates> Archive = new SortedList<DateTime, DayRates>();

        // المفضلة (مؤقتة بالذاكرة)
        public static List<Tuple<string, string>> Favorites = new List<Tuple<string, string>>();

        public static DayRates Latest
        {
            get { return Archive.Count == 0 ? null : Archive.Values[Archive.Count - 1]; }
        }

        public static void LoadFolder()
        {
            string folder = Path.Combine(Application.StartupPath, "Data");
            if (!Directory.Exists(folder)) return;
            foreach (string file in Directory.GetFiles(folder, "*.json"))
                AddFile(file);
        }

        public static bool AddFile(string path)
        {
            try
            {
                DayRates day = JsonConvert.DeserializeObject<DayRates>(File.ReadAllText(path));
                if (day == null || day.Rates == null) return false;
                if (!day.Rates.ContainsKey("USD") || day.Rates["USD"] != 1m) return false;
                foreach (decimal r in day.Rates.Values)
                    if (r <= 0) return false;

                Archive[day.Date.Date] = day;   // يحدّث اليوم إذا موجود
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}