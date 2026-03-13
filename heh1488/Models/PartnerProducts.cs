using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace heh1488.models
{
    public class PartnerProducts
    {
        public int Id { get; set; }
        public Products product {  get; set; }
        public Partners partnerName { get; set; }
        public int countProduct { get; set; }
        public DateTime dateSell { get; set; }
    }
}
