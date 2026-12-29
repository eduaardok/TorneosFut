using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TorneosFut
{
    class csAuditorias
    {
        csConexion csConexion;
        public csAuditorias(string u, string c)
        {
            csConexion = new csConexion(u, c);
        }

        public DataTable ListaDeAuditoriaFiltro(bool audCambios, string filtro)
        {
            DataTable dt;
            if (audCambios)
            {
                if (csConexion.Usuario == "FutXpert")
                {
                    dt = csConexion.ListDGV("Select * from AuditoriaCambios where IDUsuario like '%' + @filtro + '%' or TipoCambio like '%' + @filtro + '%'" +
                                         " or TablaAfectada like '%' + @filtro + '%'",
                                         new SqlParameter("@filtro", filtro));
                }
                else
                {
                    dt = csConexion.ListDGV("Select * from AuditoriaCambios where IDUsuario like '%' + @usuario + '%' and (TipoCambio like '%' + @filtro + '%'" +
                                        " or TablaAfectada like '%' + @filtro + '%')",
                                        new SqlParameter("@usuario", csConexion.Usuario), new SqlParameter("@filtro", filtro));
                }
            }
            else
            {
                if (csConexion.Usuario == "FutXpert")
                {
                    dt = csConexion.ListDGV("Select * from AuditoriaSesion where Usuario like '%' + @filtro + '%'",
                                         new SqlParameter("@filtro", filtro));
                }
                else
                {
                    dt = csConexion.ListDGV($"Select * from AuditoriaSesion where Usuario like '%{csConexion.Usuario}%'");
                }
            }
            return dt;
        }
        public DataTable AuditoriaSesion()
        {
            DataTable dt;
            if (csConexion.Usuario == "FutXpert")
                dt = csConexion.ListDGV("Select * from AuditoriaSesion");
            else
                dt = csConexion.ListDGV($"Select * from AuditoriaSesion where Usuario like '%{csConexion.Usuario}%'");

            return dt;
        }
        public DataTable AuditoriaCambios()
        {
            DataTable dt;
            if (csConexion.Usuario == "FutXpert")
                dt = csConexion.ListDGV("Select * from AuditoriaCambios");
            else
                dt = csConexion.ListDGV($"Select * from AuditoriaCambios where IDUsuario like '%{csConexion.Usuario}%'");
            return dt;
        }
    }
}
