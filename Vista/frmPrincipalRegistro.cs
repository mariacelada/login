using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Vista.ControldeUsuarios;

namespace Vista
{
    public partial class frmPrincipalRegistro : Form
    {
        frmRegistarUsuario frmRegistarUsuario = new frmRegistarUsuario();
        frnLogin frnLogin = new frnLogin();
        public frmPrincipalRegistro()
        {
            InitializeComponent();
           
        }

        private void btnCrearCuenta_Click(object sender, EventArgs e)
        {
            panel2.Controls.Clear();
            panel2.Controls.Add(frmRegistarUsuario);



        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            panel2.Controls.Clear();
            frnLogin frnLogin = new frnLogin();
            panel2.Controls.Add(frnLogin);




        
        }

        private void frmPrincipalRegistro_Load(object sender, EventArgs e)
        {
            panel2.Controls.Clear();
            panel2.Controls.Add(frnLogin);
        }
    }
}
