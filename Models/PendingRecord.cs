using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HOMOLOGATION_TOOL.Models
{
    public class PendingRecord
    {
        public string ctry_group { get; set; }

        public int fcc { get; set; }   

        public string pack_code { get; set; }
        public string pack_name { get; set; }

        public string product { get; set; }
        public string pack_generic_desc { get; set; }

        public string long_desc { get; set; }   

        public string pack_size { get; set; }

        public string Manufacturer { get; set; } 
        //public string ATC-4 
        public string moleculas { get; set; }   
    }
}