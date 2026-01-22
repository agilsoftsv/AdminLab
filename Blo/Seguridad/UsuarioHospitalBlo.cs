using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;
using Ninject;
using Dao.Seguridad;

namespace Blo.Seguridad
{
   public class UsuarioHospitalBlo : GenericBlo<SEG_USUARIOS_HOSPITALES>, IUsuarioHospitalBlo
   {
       private IUsuarioHospitalDao _usuarioHospitalDao;
       
          public UsuarioHospitalBlo(IUsuarioHospitalDao usuarioHospitalDao)
          : base(usuarioHospitalDao)
          {
              _usuarioHospitalDao =usuarioHospitalDao;
          }
   }
}
