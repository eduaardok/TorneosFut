using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Xml.Linq;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI.WebControls;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using static TheArtOfDevHtmlRenderer.Adapters.RGraphicsPath;


namespace TorneosFut
{
    class csUsuario
    {
        private string _idUsuario;
        private string _nombres;
        private string _nombreUsuario;
        private string _claveUsuario;
        private string _correo;
        private string _nombreUsuarioBD;
        private string _claveBD;
        private csConexion csConexion;
        public csUsuario(string u, string c)
        {
            csConexion = new csConexion(u, c);
        }
        public string IDUsuario
        {
            get => _idUsuario;
            set => _idUsuario = value;
        }
        public string Nombres
        {
            get => _nombres;
            set => _nombres = value;
        }
        public string NombreUsuario
        {
            get => _nombreUsuario;
            set => _nombreUsuario = value;
        }
        public string ClaveUsuario
        {
            get => _claveUsuario;
            set => _claveUsuario = value;
        }
        public string Correo
        {
            get => _correo;
            set => _correo = value;
        }
        public string NombreUsuarioBD
        {
            get => _nombreUsuarioBD;
            set => _nombreUsuarioBD = value;
        }
        public string ClaveBD
        {
            get => _claveBD;
            set => _claveBD = value;
        }
        #region Login
        public string UsuarioBDDeNombreUsuario(string u)
        {
            DataTable dt = csConexion.ListDGV("select NombreUsuarioBD from Usuario where NombreUsuario = @usuario",
                new SqlParameter("@usuario", SqlDbType.VarChar) { Value = u ?? string.Empty });
            return dt.Rows[0][0].ToString();
        }
        public string ClaveBDDeNombreUsuario(string u)
        {
            DataTable dt = csConexion.ListDGV("select ClaveBD from Usuario where NombreUsuario = @usuario",
                new SqlParameter("@usuario", SqlDbType.VarChar) { Value = u ?? string.Empty });
            return dt.Rows[0][0].ToString();
        }
        #endregion

        private static SqlParameter ParametroId(string id)
        {
            return new SqlParameter("@id", SqlDbType.Int) { Value = int.Parse(id) };
        }

        #region DevolverCampo
        public string IDUsuarioSeleccionado(DataGridView dgv)
        {
            return dgv.Rows[dgv.CurrentRow.Index].Cells[0].Value.ToString();
        }
        public int IDUsuarioDeNombreUsuario(string nombreusuario)
        {
            DataTable dt = csConexion.ListDGV("select IDUsuario from Usuario where NombreUsuario = @usuario",
                new SqlParameter("@usuario", SqlDbType.VarChar) { Value = nombreusuario ?? string.Empty });
            return int.Parse(dt.Rows[0][0].ToString());
        }
        public string ClaveUsuarioDeNombreUsuario(string nombreusuario)
        {
            DataTable dt = csConexion.ListDGV("select ClaveUsuario from Usuario where NombreUsuario = @usuario",
                new SqlParameter("@usuario", SqlDbType.VarChar) { Value = nombreusuario ?? string.Empty });
            if (dt.Rows.Count > 0)
                return dt.Rows[0][0].ToString();
            else
                return null;
        }
        public string NombreDeID(string id)
        {
            DataTable dt = csConexion.ListDGV("select Nombres from Usuario where IDUsuario = @id",
                ParametroId(id));
            return dt.Rows[0][0].ToString();
        }
        public string UsuarioDeID(string id)
        {
            DataTable dt = csConexion.ListDGV("select NombreUsuario from Usuario where IDUsuario = @id",
                ParametroId(id));
            return dt.Rows[0][0].ToString();
        }
        public string ClaveDeID(string id)
        {
            DataTable dt = csConexion.ListDGV("select ClaveUsuario from Usuario where IDUsuario = @id",
                ParametroId(id));
            return dt.Rows[0][0].ToString();
        }
        public string CorreoDeID(string id)
        {
            DataTable dt = csConexion.ListDGV("select Correo from Usuario where IDUsuario = @id",
                ParametroId(id));
            return dt.Rows[0][0].ToString();
        }
        public string UsuarioBDDeID(string id)
        {
            DataTable dt = csConexion.ListDGV("select NombreUsuarioBD from Usuario where IDUsuario = @id",
                ParametroId(id));
            return dt.Rows[0][0].ToString();
        }
        public string ClaveBDDeID(string id)
        {
            DataTable dt = csConexion.ListDGV("select ClaveBD from Usuario where IDUsuario = @id",
                ParametroId(id));
            return dt.Rows[0][0].ToString();
        }
        public string UsuarioDeCorreo(string correo)
        {
            DataTable dt = csConexion.ListDGV("select NombreUsuario from Usuario where Correo = @correo",
                new SqlParameter("@correo", SqlDbType.VarChar) { Value = correo ?? string.Empty });
            if (dt.Rows.Count > 0)
                return dt.Rows[0][0].ToString();
            else
                return "UsuarioNoExistente";
        }
        public string ClaveoDeCorreo(string correo)
        {
            DataTable dt = csConexion.ListDGV("select ClaveUsuario from Usuario where Correo = @correo",
                new SqlParameter("@correo", SqlDbType.VarChar) { Value = correo ?? string.Empty });
            if (dt.Rows.Count > 0)
                return dt.Rows[0][0].ToString();
            else
                return "UsuarioNoExistente";
        }
        #endregion

        #region ListasParaValidaciones
        public DataTable ListaNombres()
        {
            return csConexion.ListDGV("select Nombres from Usuario");
        }
        public DataTable ListaUsuarios()
        {
            return csConexion.ListDGV("select NombreUsuario from Usuario");
        }
        public DataTable ListaUsuariosBD()
        {
            return csConexion.ListDGV("select NombreUsuarioBD from Usuario");
        }
        public DataTable ListaCorreos()
        {
            return csConexion.ListDGV("select Correo from Usuario");
        }
        #endregion

        #region Listas
        public DataTable ListaDeUsuarios()
        {
           DataTable dt = csConexion.ListDGV("Select IDUsuario, Nombres, NombreUsuario, Correo, NombreUsuarioBD from Usuario");
           return dt;
        }
        public DataTable ListaDeUsuariosFiltro(bool m, string filtro)
        {
            const string condiciones = " where IDUsuario like @filtro or Nombres like @filtro" +
                                       " or NombreUsuario like @filtro or NombreUsuarioBD like @filtro";
            string consulta = m
                ? "select * from Usuario"
                : "select IDUsuario, Nombres, NombreUsuario, Correo, NombreUsuarioBD from Usuario";

            return csConexion.ListDGV(consulta + condiciones,
                new SqlParameter("@filtro", SqlDbType.VarChar) { Value = "%" + filtro + "%" });
        }
        #endregion

        #region Inserts
        public bool AgregarUsuario(string nombre, string nombreusuario, string clave, string correo, string nombreusuariobd, string clavebd, string bdNoEnc)
        {
            Nombres = nombre;
            NombreUsuario = nombreusuario;
            ClaveUsuario = clave;
            Correo = correo;
            NombreUsuarioBD = nombreusuariobd;
            ClaveBD = clavebd;
            XElement datos = DatosUsuario(new XElement("BD", bdNoEnc));
            return csConexion.Consulta("EXEC spRegistrarUsuario @datos",
                new SqlParameter("@datos", SqlDbType.VarChar, -1) { Value = datos.ToString(SaveOptions.DisableFormatting) });
        }
        #endregion

        #region Updates
        public bool ActualizarUsuario(string id, string nombre, string nombreusuario, string clave, string correo, string nombreusuariobd, string clavebd)
        {
            IDUsuario = id;
            Nombres = nombre;
            NombreUsuario = nombreusuario;
            ClaveUsuario = clave;
            Correo = correo;
            NombreUsuarioBD = nombreusuariobd;
            ClaveBD = clavebd;
            XElement datos = DatosUsuario(new XElement("IDUsuario", int.Parse(id)));
            return csConexion.Consulta("EXEC spEditarUsuario @datos",
                new SqlParameter("@datos", SqlDbType.Xml) { Value = datos.ToString(SaveOptions.DisableFormatting) });
        }

        private XElement DatosUsuario(XElement campoAdicional)
        {
            return new XElement("Usuarios",
                new XElement("Usuario",
                    new XElement("Nombres", Nombres),
                    new XElement("NombreUsuario", NombreUsuario),
                    new XElement("ClaveUsuario", ClaveUsuario),
                    new XElement("Correo", Correo),
                    new XElement("NombreUsuarioBD", NombreUsuarioBD),
                    new XElement("ClaveBD", ClaveBD),
                    campoAdicional));
        }

        public bool NuevaClaveUsuario(string clave, string id)
        {
            return csConexion.Consulta("update Usuario set ClaveUsuario = @clave where IDUsuario = @id",
                new SqlParameter("@clave", SqlDbType.VarChar) { Value = clave },
                ParametroId(id));
        }
        #endregion
    }
}
