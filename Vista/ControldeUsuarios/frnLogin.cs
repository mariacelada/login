using Modelo;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Vista.ControldeUsuarios
{
    public partial class frnLogin : UserControl
    {
        public frnLogin()
        {
            InitializeComponent();
        }

        private void btnIniciarSesion_Click(object sender, EventArgs e)
        {

            if (!(string.IsNullOrEmpty(txtCorreo.Text) || string.IsNullOrEmpty(txtClave.Text)))
            {
                string clave = txtClave.Text;
                string correo = txtCorreo.Text;

                Usuario usuario = new Usuario();
                if (usuario.VerificarLogin(correo, clave))
                {
                    MessageBox.Show("Inicio de sesión exitoso");
                    Dashboard dashboard = new Dashboard();
                    dashboard.Show();
                    Form parentForm = this.FindForm();
                    if (parentForm != null)
                    {
                        parentForm.Hide();
                    }



                }
                else
                {

                    MessageBox.Show("Datos incorrectos");
                }
            }
            else {
                MessageBox.Show("Por favor llena los campos requeridos");
            
            }
            
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            panel2.Controls.Clear();
           frmCambiarContra frcontra= new frmCambiarContra();
           panel2.Controls.Add(frcontra);

            //frmCambiarContra  frmCambiarContra = new frmCambiarContra();
            //frmCambiarContra.ShowDialog();
            //this.Hide();
           
        }

        private void frnLogin_Load(object sender, EventArgs e)
        {

        }
    }
}
