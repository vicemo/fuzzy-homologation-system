using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HOMOLOGATION_TOOL.Models
{
    public class CatalogBusqueda
    {
        public int fcc_Cea { get; set; }

        public string pack_code_Cea { get; set; }
        public string pack_name_Cea { get; set; }

        public string product { get; set; }
        public string pack_generic_desc { get; set; }
        public string pack_size { get; set; }

        public string Manufacturer { get; set; }
        public string moleculas { get; set; }
    }
}