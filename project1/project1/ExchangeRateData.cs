using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
namespace project1
{
    public class ExchangeRateData
    {
        public DateTime Date { get; set; }
        public string Base { get; set; }
        public Dictionary<string, decimal> Rates { get; set; }
    }
}