using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HOMOLOGATION_TOOL.Models
{
    public class HomologationResult
    {
        public int FCC_DOM { get; set; }
        public int FCC_CEA { get; set; }

        public string PACKCODE_DOM { get; set; }
        public string PACKCODE_CEA { get; set; }

        public string PACKNAME_DOM { get; set; }
        public string PACKNAME_CEA { get; set; }

        public string ORG_DOM { get; set; }
        public string ORG_CEA { get; set; }

        public decimal MATCH_SCORE { get; set; }
        public string DECISION_TYPE { get; set; }
    }

}