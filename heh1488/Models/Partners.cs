using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace heh1488.models
{
    public class Partners
    {
        public int Id { get; set; }
        public string typePartner {  get; set; }
        public string namePartner { get; set; }
        public string surNamePartner { get; set; }
        public string emailPartner { get; set; }
        public string phonePartner { get; set; }
        public string UrAddresPartner { get; set; }
        public long INN { get; set; }
        public int rate { get; set; }
    }
}
