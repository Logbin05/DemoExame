using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FullDemo2.Models
{
    public partial class DeliveryPoint { 
        public string FullAddress { 
            get
            {
                return $"{MailIndex}, {City}, {Street}, {House}";
            }
        }
    }
}
