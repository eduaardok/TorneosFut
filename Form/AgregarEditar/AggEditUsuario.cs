
using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TorneosFut;
namespace Usuarios
{
    public partial class AggEditUsuario: Form
    {
        static bool agg = true;
        static string id;
        //csConexion conexion;
        csEncriptar csEncriptar;
        csDatos csDatos;
        csValidaciones csValidaciones;
        Guna.UI2.WinForms.Guna2MessageDialog msg = new Guna.UI2.WinForms.Guna2MessageDialog();
        public AggEditUsuario(bool a, string i, string u, string c)
        {
            //conexion = new csConexion(u,c);
            csDatos = new csDatos(u, c);
            csValidaciones = new csValidaciones(u, c);
            agg = a;
            id = i;
            InitializeComponent();
        }
        private void btngSalir_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btngEnviar_Click(object sender, EventArgs e)
        {
            txtNombre.Text = txtNombre.Text.Trim();
            txtUsuarioApp.Text = txtUsuarioApp.Text.Trim();
            txtClaveApp.Text = txtClaveApp.Text.Trim();
            txtCorreo.Text = txtCorreo.Text.Trim();
            txtUsuarioBD.Text = txtUsuarioBD.Text.Trim();
            txtClaveBD.Text = txtClaveBD.Text.Trim();
            if (Validaciones())
            {
                string claveApp = csEncriptar.Encriptar(txtClaveApp.Text, "futxpert");
                string claveBD = csEncriptar.Encriptar(txtClaveBD.Text, "futxpert");
                if (agg)
                {
                    if (csDatos.InsertarUsuario(txtNombre.Text, txtUsuarioApp.Text, claveApp, txtCorreo.Text + cmbCorreos.Text, txtUsuarioBD.Text, claveBD, txtClaveBD.Text))
                    {
                        //csDatos.CrearLoginBD(txtUsuarioBD.Text, txtClaveBD.Text);
                        msg.Text = "Usuario agregado";
                        msg.Show();
                        this.Close();
                    }
                }
                else
                {
                    if (csDatos.EditarUsuario(id, txtNombre.Text, txtUsuarioApp.Text, claveApp, txtCorreo.Text + cmbCorreos.Text, txtUsuarioBD.Text, claveBD))
                    {
                        //csDatos.ActualizarClaveBD(txtUsuarioBD.Text, txtClaveBD.Text);
                        msg.Text = "Usuario editado";
                        msg.Show();
                        this.Close();
                    }
                }
            }
            else
            {
                msg.Text = "Verifique los campos ingresados";
                msg.Show();
            }
        }
        private void AgregarUsuario_Load(object sender, EventArgs e)
        {

            Modo_oscuro.AplicarModoOscuro(this, GlobalSettings.ModoOscuro);
            if (!GlobalSettings.ModoOscuro)
            {
                panel1.BackColor = Color.FromArgb(251, 3, 140);
                panel2.BackColor = Color.FromArgb(251, 3, 140);
                panel3.BackColor = Color.FromArgb(251, 3, 140);
                panel4.BackColor = Color.FromArgb(251, 3, 140);
            }
            msg.Buttons = MessageDialogButtons.OK;
            msg.Icon = MessageDialogIcon.Information;
            msg.Style = MessageDialogStyle.Light;
            msg.Parent = this;
            if (GlobalSettings.ModoOscuro)
            {
                msg.Style = MessageDialogStyle.Dark;

            }
            csEncriptar = new csEncriptar();
            Editar();
        }
        void Editar()
        {
            if(!agg)
            {
                lblEncabezado.Text = "EDICIÓN DE USUARIO";
                txtUsuarioBD.ReadOnly = true;
                btngEnviar.Text = "EDITAR";
                DataRow usuario = csDatos.ObtenerUsuarioPorID(id);
                if (usuario == null)
                {
                    msg.Text = "No se pudo cargar el usuario.";
                    msg.Show();
                    Close();
                    return;
                }

                txtNombre.Text = usuario["Nombres"].ToString();
                txtUsuarioApp.Text = usuario["NombreUsuario"].ToString();
                txtClaveApp.Text = csEncriptar.Desencriptar(usuario["ClaveUsuario"].ToString(), "futxpert");
                string correo = usuario["Correo"].ToString();
                if (correo.Contains('@'))
                {
                    string[] c = correo.Split('@');
                    txtCorreo.Text = c[0];
                    int index = cmbCorreos.Items.IndexOf("@" + c[1]);
                    if (index >= 0)
                        cmbCorreos.SelectedIndex = index; // Selecciona el dominio si está en la lista
                    else
                        cmbCorreos.SelectedIndex = -1; // Deja en blanco si no está en la lista
                }
                txtUsuarioBD.Text = usuario["NombreUsuarioBD"].ToString();
                txtClaveBD.Text = csEncriptar.Desencriptar(usuario["ClaveBD"].ToString(), "futxpert");
            }
        }

        private bool Validaciones()
        {
            LimpiarAvisos();
            return ValidarNombre()
                && ValidarUsuarioApp()
                && ValidarUsuarioBD()
                && ValidarCorreo()
                && ValidarLongitud(txtClaveApp.Text, lblaClaveApp)
                && ValidarLongitud(txtClaveBD.Text, lblaClaveBD);
        }

        private void LimpiarAvisos()
        {
            lblaNombre.Text = lblaUsuarioApp.Text = lblaUsuarioBD.Text = "*";
            lblaCorreo.Text = lblaMail.Text = "*";
            lblaClaveApp.Text = lblaClaveBD.Text = "*";
        }

        private static bool ValidarLongitud(string texto, Label aviso)
        {
            const int minimo = 5;
            if (texto.Length >= minimo)
                return true;

            aviso.Text = $"Longitud mínima: {minimo} caracteres";
            return false;
        }

        private bool ValidarNombre()
        {
            if (!ValidarLongitud(txtNombre.Text, lblaNombre))
                return false;
            if (csValidaciones.ValidarNombre(txtNombre.Text, id))
                return true;

            lblaNombre.Text = "El nombre ya está en uso";
            return false;
        }

        private bool ValidarUsuarioApp()
        {
            if (!ValidarLongitud(txtUsuarioApp.Text, lblaUsuarioApp))
                return false;
            if (csValidaciones.ValidarUsuario(txtUsuarioApp.Text, id))
                return true;

            lblaUsuarioApp.Text = "El nombre de usuario ya está en uso";
            return false;
        }

        private bool ValidarUsuarioBD()
        {
            if (!ValidarLongitud(txtUsuarioBD.Text, lblaUsuarioBD))
                return false;
            if (csValidaciones.ValidarUsuarioBD(txtUsuarioBD.Text, id))
                return true;

            lblaUsuarioBD.Text = "El nombre de usuario ya está en uso";
            return false;
        }

        private bool ValidarCorreo()
        {
            if (!ValidarLongitud(txtCorreo.Text, lblaCorreo))
                return false;
            if (cmbCorreos.SelectedIndex == -1)
            {
                lblaMail.Text = "Seleccione un tipo de correo";
                return false;
            }
            if (csValidaciones.ValidarCorreo(txtCorreo.Text + cmbCorreos.Text, id))
                return true;

            lblaCorreo.Text = "El correo ya está en uso";
            return false;
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
