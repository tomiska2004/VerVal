using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatesAndStuff
{
    public class Employer
    {
        string taxId;
        string address;
        string ownername;
        List<int> activityDomains;

        public Employer(
            string taxId,
            string address,
            string ownername,
            List<int> activityDomains)
        {
            this.taxId = taxId;
            this.address = address;
            this.ownername = ownername;
            this.activityDomains = activityDomains;
        }

        internal Employer Clone()
        {
            return new Employer(taxId, address, ownername, new List<int>(activityDomains));
        }
    }
}


// class Test {
//     private int MyValue = 5;
//     private int _myField = 5;
//
//     public int GetValue()
//     {_myField=7;
//             MyValue = 0; return _myField;
//     } // warning: "use 'this.myField'"
//     public int GetValue2() {_myField=7;
//             //MyValue = 0;
//             return MyValue;
//     }
//
// }
internal class Test
{
    private int value = 3;

    public int GetValue() 
    {
        return value; // Itt warning kell legyen: nincs "this."
    }
}
