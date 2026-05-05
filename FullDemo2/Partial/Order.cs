using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FullDemo2.Models
{
    public partial class Order {
        public string Status
        {
            get
            {
                return StatusOrder.Name;
            }
        }
    }
}
