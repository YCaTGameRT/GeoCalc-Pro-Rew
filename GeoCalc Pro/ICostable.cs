using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeoCalc_Pro {
    interface ICostable {
        double CalculateMaterialCost(double pricePerUnit);
    }
}
