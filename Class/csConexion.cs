using Guna.UI2.WinForms;
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Windows.Forms;

namespace TorneosFut
{
    internal class csConexion
    {
        private SqlConnection conec;
        private readonly string _server = ConfigurationManager.AppSettings["Servidor"];
        private readonly string _database = ConfigurationManager.AppSettings["BaseDatos"];
        private string _usuario;
        private string _clave;

        public string Usuario
        {
            get => _usuario;
            set => _usuario = value;
        }
        public string Clave
        {
            get => _clave;
            set => _clave = value;
        }
        public SqlConnection Conexion
        {
            get => conec;
            set => conec = value;
        }
        public string CadenaConexion
        {
            get => $"Server={_server}; Database={_database}; User id={_usuario}; Password={_clave};";
        }

        // Cuenta inicial: la usan el inicio de sesión y los reportes
        public csConexion()
        {
            _usuario = ConfigurationManager.AppSettings["UsuarioInicial"];
            _clave = ConfigurationManager.AppSettings["ClaveInicial"];
        }
        public csConexion(string us, string cl)
        {
            _usuario = us;
            _clave = cl;
        }

        public bool AbrirCon()
        {
            conec = new SqlConnection(CadenaConexion);
            try
            {
                conec.Open();
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error al abrir conexión: " + ex.Message);
                AvisarSinConexion();
                return false;
            }
        }
        private void AvisarSinConexion()
        {
            Guna2MessageDialog msg = new Guna2MessageDialog();
            msg.Caption = "SIN CONEXIÓN";
            msg.Text = "No se pudo conectar con el servidor. Compruebe que SQL Server esté encendido y revise la configuración de conexión.";
            msg.Buttons = MessageDialogButtons.OK;
            msg.Icon = MessageDialogIcon.Error;
            msg.Style = MessageDialogStyle.Dark;
            msg.Parent = Form.ActiveForm;
            msg.Show();
        }
        public bool CerrarCon()
        {
            if (conec != null && conec.State == ConnectionState.Open)
            {
                conec.Close();
            }
            return true;
        }

        public DataTable ListDGV(string consul, params SqlParameter[] parametros)
        {
            DataTable data = new DataTable();
            if (!AbrirCon())
                return data;

            try
            {
                using (SqlDataAdapter sqlData = new SqlDataAdapter(consul, conec))
                {
                    sqlData.SelectCommand.Parameters.AddRange(parametros);
                    sqlData.Fill(data);
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error de SQL Server: " + ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                CerrarCon();
            }

            return data;
        }
        public bool Consulta(string consul, params SqlParameter[] parametros)
        {
            if (!AbrirCon())
                return false;

            try
            {
                using (SqlCommand consulta = new SqlCommand(consul, conec))
                {
                    consulta.Parameters.AddRange(parametros);
                    consulta.ExecuteNonQuery();
                }
                return true;
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error de SQL Server: " + ex.Message);
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }
            finally
            {
                CerrarCon();
            }
        }

        public void RegistrarAuditoriaInicioSesion()
        {
            Consulta("EXEC spRegistrarInicioDeSesion");
        }
        public void RegistrarAuditoriaCierreSesion()
        {
            Consulta("EXEC spRegistrarCierreDeSesion");
        }
    }
}
