using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace TorneosFut
{
    class csOrganizador
    {
        csConexion csConexion;
        public csOrganizador(string u, string c)
        {
            csConexion = new csConexion(u, c);
        }
        private string _idOrganizador;
        private string _nombreEmpresa;
        private string _telefono;
        private string _correo;

        public string IDOrganizador
        {
            get => _idOrganizador;
            set => _idOrganizador = value;
        }

        public string NombreEmpresa
        {
            get => _nombreEmpresa;
            set => _nombreEmpresa = value;
        }

        public string Telefono
        {
            get => _telefono;
            set => _telefono = value;
        }

        public string Correo
        {
            get => _correo;
            set => _correo = value;
        }
        public DataTable Listaorganizadores()
        {
            DataTable dt = csConexion.ListDGV("Select * from Organizador");
            return dt;
        }
        public string GenerarNuevoIDOrganizador()
        {
            string nuevoID = "ORG1"; // Valor inicial
            string consulta = "SELECT MAX(IDOrganizador) FROM Organizador WHERE IDOrganizador LIKE 'ORG%'";

            DataTable dt = csConexion.ListDGV(consulta);

            if (dt.Rows.Count > 0 && dt.Rows[0][0] != DBNull.Value)
            {
                string ultimoID = dt.Rows[0][0].ToString(); // Último ID obtenido (ej. "ORG5")

                // Extraer número y generar el siguiente
                if (int.TryParse(ultimoID.Substring(3), out int numero))
                {
                    nuevoID = "ORG" + (numero + 1); // Formato "ORGX"
                }
            }

            return nuevoID;
        }

        #region Insertar
        public bool AgregarOrganizador(string nombreEmpresa, string telefono, string correo)
        {
            IDOrganizador = GenerarNuevoIDOrganizador();
            NombreEmpresa = nombreEmpresa;
            Telefono = telefono;
            Correo = correo;
            XElement xmlOrganizador = new XElement("Organizadores",
                new XElement("Organizador",
                    new XElement("IDOrganizador", IDOrganizador),
                    new XElement("NombreEmpresa", NombreEmpresa),
                    new XElement("Telefono", telefono),
                    new XElement("Correo", correo)));
            return csConexion.Consulta("EXEC spRegistrarOrganizador @Datos",
                new SqlParameter("@Datos", xmlOrganizador.ToString()));
        }
        #endregion
        #region Actualizar
        public bool EditarOrganizador(string id, string nombreEmpresa, string telefono, string correo)
        {
            IDOrganizador = id;
            NombreEmpresa = nombreEmpresa;
            Telefono = telefono;
            Correo = correo;
            XElement xmlOrganizador = new XElement("Organizadores",
                new XElement("Organizador",
                    new XElement("IDOrganizador", IDOrganizador),
                    new XElement("NombreEmpresa", NombreEmpresa),
                    new XElement("Telefono", Telefono),
                    new XElement("Correo", Correo)));
            return csConexion.Consulta("EXEC spEditarOrganizador @Datos",
                new SqlParameter("@Datos", xmlOrganizador.ToString()));
        }
        #endregion
        public string NombreOrganizador(string ID)
        {
            DataTable dt = csConexion.ListDGV($"select NombreEmpresa from Organizador where IDOrganizador='{ID}'");
            if (dt.Rows.Count > 0)
            {
                return dt.Rows[0][0].ToString();
            }
            else return "";
        }
        public string TelefonoOrganizador(string ID)
        {
            DataTable dt = csConexion.ListDGV($"select Telefono from Organizador where IDOrganizador='{ID}'");
            if (dt.Rows.Count > 0)
            {
                return dt.Rows[0][0].ToString();
            }
            else return "";
        }
        public string CorreoOrganizador(string ID)
        {
            DataTable dt = csConexion.ListDGV($"select Correo from Organizador where IDOrganizador='{ID}'");
            if (dt.Rows.Count > 0)
            {
                return dt.Rows[0][0].ToString();
            }
            else return "";
        }
    }
}
