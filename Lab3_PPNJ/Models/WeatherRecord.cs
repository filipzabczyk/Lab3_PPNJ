using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3_PPNJ.Models
{
    internal class WeatherRecord
    {
        public int Id { get; set; }

        public double Temperature { get; set; }
        public int Humidity { get; set; }
        public string Description { get; set; }

        public DateTime DownloadDate { get; set; }

        public int CityId { get; set; }
        public City City { get; set; }
    }
}
