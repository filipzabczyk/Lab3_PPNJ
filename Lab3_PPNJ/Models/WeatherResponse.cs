using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3_PPNJ.Models
{
    public class WeatherResponse
    {
        public MainData Main { get; set; }
        public List<WeatherData> Weather { get; set; }
        public string Name { get; set; }
    }
}