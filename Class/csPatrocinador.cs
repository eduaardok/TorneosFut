using Guna.UI2.WinForms.Suite;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using TorneosFut.Class;

namespace TorneosFut
{
    class csPatrocinador
    {

        csConexion csConexion;
        public csPatrocinador(string u, string c)
        {
            csConexion = new csConexion(u, c);
        }
        private string _idPatrocinador;
        private string _nombreEmpresa;
        private string _nombreContacto;

        public string IDPatrocinador
        {
            get => _idPatrocinador;
            set => _idPatrocinador = value;
        }

        public string NombreEmpresa
        {
            get => _nombreEmpresa;
            set => _nombreEmpresa = value;
        }

        public string Contacto
        {
            get => _nombreContacto;
            set => _nombreContacto = value;
        }
        public string GenerarNuevoIDPatrocinador()
        {
            string nuevoID = "PAT1"; // Valor inicial
            string consulta = "SELECT MAX(IDPatrocinador) FROM Patrocinador WHERE IDPatrocinador LIKE 'PAT%'";
            DataTable dt = csConexion.ListDGV(consulta);
            string resultado = dt.Rows[0][0].ToString();
            try
            {
                if (!string.IsNullOrEmpty(resultado) && resultado != DBNull.Value.ToString())
                {
                    string ultimoID = resultado; 
                    if (int.TryParse(ultimoID.Substring(3), out int numero))
                    {
                        nuevoID = "PAT" + (numero + 1);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al generar ID: " + ex.Message);
            }

            return nuevoID;
        }


        #region Listas
        public DataTable ListaDePatrocinadoresFiltro(string filtro)
        {
            DataTable dt;
            dt = csConexion.ListDGV("select * from Patrocinador where IDPatrocinador like '%' + @filtro + '%' or NombreEmpresa like '%' + @filtro + '%'",
                new SqlParameter("@filtro", filtro));
            return dt;
        }
        public DataTable ListaDePatrocinadores()
        {
            DataTable dt = csConexion.ListDGV("select * from Patrocinador");
            return dt;
        }
        #endregion


        private string CrearXmlPatrocinador(string telefono)
        {
            XElement patrocinadores = new XElement("Patrocinadores",
                new XElement("Patrocinador",
                    new XElement("IDPatrocinador", IDPatrocinador),
                    new XElement("NombreEmpresa", NombreEmpresa),
                    new XElement("NombreContacto", Contacto),
                    new XElement("Telefono", telefono)));
            return patrocinadores.ToString();
        }

        #region Insertar
        public bool AgregarPatrocinador(string id, string nombre, string contacto, string telefono)
        {
            IDPatrocinador = GenerarNuevoIDPatrocinador();
            NombreEmpresa = nombre;
            Contacto = contacto;
            return csConexion.Consulta("exec spRegistrarPatrocinador @cadenaa;", new SqlParameter("@cadenaa", CrearXmlPatrocinador(telefono)));
        }

        #endregion
        #region Actualizar
        public bool EditarPatrocinador(string id, string nombre, string contacto, string telefono)
        {
            IDPatrocinador = id;
            NombreEmpresa = nombre;
            Contacto = contacto;
            return csConexion.Consulta("exec spEditarPatrocinador @cadenaa;", new SqlParameter("@cadenaa", CrearXmlPatrocinador(telefono)));
        }
        public bool AsignarPatrocinador(string idPatrocinaddor, int IDTorneo, string tipoPatrocinio, decimal precioPatrocinio, string estado)
        {
            XElement xmlPatrocinio = new XElement("PatrocinadorTorneos",
                new XElement("PatrocinadorTorneo",
                    new XElement("IDPatrocinador", idPatrocinaddor),
                    new XElement("IDTorneo", IDTorneo),
                    new XElement("TipoPatrocinio", tipoPatrocinio),
                    new XElement("PrecioPatrocinio", precioPatrocinio.ToString("F2").Trim()),
                    new XElement("Estado", estado)));

            return csConexion.Consulta("exec spRegistraPatrocinadorTorneo @cadenaa;", new SqlParameter("@cadenaa", xmlPatrocinio.ToString()));
        }

        #endregion
    }
}
