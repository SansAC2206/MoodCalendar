using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestPr.Models
{
    public class MonthStats
    {
        public int Happy { get; set; }
        public int Sad { get; set; }
        public int Angry { get; set; }
        public int Neutral { get; set; }
        public DateTime Month { get; set; }
    }
}
