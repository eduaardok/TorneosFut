using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using System.Windows.Forms;

namespace TorneosFut.Class
{
    class csEstadio
    {
        csConexion csConexion;
        csImagenes csImagenes;
        public csEstadio(string u, string c)
        {
            csImagenes = new csImagenes();
            csConexion = new csConexion(u, c);
        }
        private string _idEstadio;
        private string _nombreEstadio;
        private string _ubicacion;
        private string _imagenEstadio;

        public string IDEstadio
        {
            get => _idEstadio;
            set => _idEstadio = value;
        }

        public string NombreEstadio
        {
            get => _nombreEstadio;
            set => _nombreEstadio = value;
        }

        public string Ubicacion
        {
            get => _ubicacion;
            set => _ubicacion = value;
        }

        public string ImagenEstadio
        {
            get => _imagenEstadio;
            set => _imagenEstadio = value;
        }
        #region Listas
        public DataTable ListaDeEstadiosFiltro(string filtro)
        {
            DataTable dt;
            dt = csConexion.ListDGV("select IDEstadio, NombreEstadio, Ubicacion from Estadio where IDEstadio like '%' + @filtro + '%' or NombreEstadio like '%' + @filtro + '%'",
                new SqlParameter("@filtro", filtro));
            return dt;
        }
        public DataTable ListaDeEstadios()
        {
            DataTable dt = csConexion.ListDGV("select IDEstadio, NombreEstadio, Ubicacion from Estadio");
            return dt;
        }

        #endregion
        #region ObtenerDatos
        public void Cargar(DataGridView dgvEntrenador, PictureBox ptb)
        {
            string consul = "select IDEstadio, NombreEstadio, Ubicacion from Estadio";
            DataTable dt = csConexion.ListDGV(consul);
            dgvEntrenador.DataSource = dt;
            MostrarImagen(dt.Rows[0]["IDEstadio"].ToString(), ptb);
            Modo_oscuro.EstiloDGV(dgvEntrenador);
        }

        public void MostrarImagen(string id, PictureBox ptb)
        {
            DataTable datat = csConexion.ListDGV($"select ImagenEstadio from Estadio where IDEstadio = {id}");

            if (datat != null && datat.Rows.Count > 0)
            {
                string nombreIMG = datat.Rows[0]["ImagenEstadio"].ToString();
                csImagenes.CargarImagen(nombreIMG, ptb);
            }
        }
        public string IDEstadioSeleccionado(DataGridView dgv)
        {
            return dgv.Rows[dgv.CurrentRow.Index].Cells["IDEstadio"].Value.ToString();
        }
        public string NombreEstadioDeID(string id)
        {

            DataTable dt = csConexion.ListDGV($"select NombreEstadio from Estadio where IDEstadio={id}");
            if (dt.Rows.Count > 0)
            {
                return dt.Rows[0][0].ToString();
            }
            else return "";
        }
        public string UbicacionEstadioDeID(string id)
        {
            DataTable dt = csConexion.ListDGV($"select Ubicacion from Estadio where IDEstadio={id}");
            return dt.Rows[0][0].ToString();
        }
        public string NombrePatrocinador(string id)
        {

            DataTable dt = csConexion.ListDGV($"select NombreEmpresa from Patrocinador where IDPatrocinador='{id}'");
            if (dt.Rows.Count > 0)
            {
                return dt.Rows[0][0].ToString();
            }
            else return "";
        }
        public string DescripcionPatrocinador(string id)
        {

            DataTable dt = csConexion.ListDGV($"select NombreContacto from Patrocinador where IDPatrocinador='{id}'");
            if (dt.Rows.Count > 0)
            {
                return dt.Rows[0][0].ToString();
            }
            else return "";
        }
        public string TelePatrocinador(string id)
        {

            DataTable dt = csConexion.ListDGV($"select Telefono from Patrocinador where IDPatrocinador='{id}'");
            if (dt.Rows.Count > 0)
            {
                return dt.Rows[0][0].ToString();
            }
            else return "";
        }
        #endregion
        #region Insertar
        public string GenerarNuevoIDEstadio()
        {
            DataTable dt = csConexion.ListDGV("SELECT ISNULL(MAX(IDEstadio), 0) + 1 FROM Estadio");
            return dt.Rows[0][0].ToString();
        }
        public bool AgregarEstadio(string id, string nombre, string ubicacion, string imagen)
        {
            IDEstadio = GenerarNuevoIDEstadio();
            NombreEstadio = nombre;
            Ubicacion = ubicacion;
            ImagenEstadio = imagen;

            XElement xmlEstadio = new XElement("Estadios",
                new XElement("Estadio",
                    new XElement("IDEstadio", IDEstadio),
                    new XElement("NombreEstadio", NombreEstadio),
                    new XElement("Ubicacion", Ubicacion),
                    new XElement("ImagenEstadio", ImagenEstadio)));
            return csConexion.Consulta("EXEC spRegistrarEstadio @Datos",
                new SqlParameter("@Datos", xmlEstadio.ToString()));
        }
        #endregion
        #region Actualizar
        public bool ActualizarEstadio(string id, string nombre, string ubicacion, string imagen)
        {
            IDEstadio = id;
            NombreEstadio = nombre;
            Ubicacion = ubicacion;
            ImagenEstadio = imagen;
            XElement xmlEstadio = new XElement("Estadios",
                new XElement("Estadio",
                    new XElement("IDEstadio", IDEstadio),
                    new XElement("NombreEstadio", NombreEstadio),
                    new XElement("Ubicacion", Ubicacion),
                    new XElement("ImagenEstadio", ImagenEstadio)));
            return csConexion.Consulta("EXEC spEditarEstadio @Datos",
                new SqlParameter("@Datos", xmlEstadio.ToString()));
        }

        #endregion
    }
}
