using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FullDemo2.Models
{
    public partial class User {
        public string FullName
        {
            get
            {
                var _fullName = $"{FName} {LName} {MName}";
                return _fullName;
            }
        }
    }
}
