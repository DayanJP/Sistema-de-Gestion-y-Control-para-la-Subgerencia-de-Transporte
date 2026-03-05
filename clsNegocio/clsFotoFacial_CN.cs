using System.Collections.Generic;
using System;
using clsDatos;

namespace clsNegocio
{
    public class clsFotoFacial_CN
    {
        private clsFotoFacial_DB db = new clsFotoFacial_DB();

        public void GuardarFoto(int idUsuario, byte[] fotoBytes)
        {
            db.GuardarFoto(idUsuario, fotoBytes);
        }

        public List<Tuple<int, byte[]>> ObtenerFotos()
        {
            return db.ObtenerFotos();
        }

        public bool EliminarFotosPorUsuario(int idUsuario)
        {
            return db.EliminarFotosPorUsuario(idUsuario);
        }

    }
}