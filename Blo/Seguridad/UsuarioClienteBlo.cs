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
   public class UsuarioClienteBlo : GenericBlo<SEG_USUARIOS_CLIENTES>, IUsuarioClienteBlo
   {
       private IUsuarioClienteDao _usuarioClienteDao;
       
          public UsuarioClienteBlo(IUsuarioClienteDao usuarioClienteDao)
          : base(usuarioClienteDao)
          {
              _usuarioClienteDao =usuarioClienteDao;
          }
   }
}
