using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Administracion
{
   public class AdmQREstadoCuenta 
    {
        
        
        public byte[] QR { get; set; }
        
        public string BASE64
        {
            get { return "data:image/png;base64," + Convert.ToBase64String(this.QR); }
        }
    }
}
