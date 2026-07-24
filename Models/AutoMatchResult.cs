using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HOMOLOGATION_TOOL.Models
{
    public class AutoMatchResult
    {

        public int FCC_DOM { get; set; }
        public int FCC_CEA { get; set; }
        public string PACKCODE { get; set; }

        public string pack_name { get; set; }
        public string product { get; set; }
        public string org_name { get; set; }

        public decimal MATCH_SCORE { get; set; }
        public string DECISION_TYPE { get; set; }

    }
}