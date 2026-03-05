using clsDatos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace clsNegocio
{
    public class clsReniec_CN
    {
        private clsApiReniec apiReniec = new clsApiReniec();

        public async Task<(string nombres, string apellidoPaterno, string apellidoMaterno)> BuscarPorDNI(string dni)
        {
            return await apiReniec.BuscarPorDNI(dni);
        }
    }
}
