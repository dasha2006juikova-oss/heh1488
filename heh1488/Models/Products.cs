using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Storage.Json;

namespace heh1488.models
{
    public class Products
    {
        public int Id {  get; set; }
        public ProductType productType { get; set; }
        public string nameProduct { get; set; }
        public int art {  get; set; }
        public double minSumn { get; set; }
    }
}
