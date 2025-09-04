using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PR_bonificacion
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            //Declaracion de variables
            int horasextras, horasnormales;
            double pagohnormal, pagohextra;
            byte nhijos;
            double sueldobruto, sueldoneto, bonificacion;
            Boolean marcado;
            //Entrada de datos
            horasnormales= Convert.ToInt32(txtHorasnormales.Text);
            horasextras= Convert.ToInt32(txtHorasextras.Text);
            pagohnormal = Convert.ToDouble(txtPagohnormal.Text);
            pagohextra=Convert.ToDouble(txtPagohextra.Text);
            nhijos= Convert.ToByte(npHijos.Value);
            marcado= Convert.ToBoolean (chkBonificacion.Checked);
            //Inicializar
            bonificacion = 0.0;
            //Proceso
            sueldobruto = (horasnormales * pagohnormal) + (horasextras * pagohextra);
            //Evaluamos si recibira la bonificacion respectiva
            if (marcado == true) ;
            {
                bonificacion = nhijos * 20; 
            }
            sueldoneto = sueldobruto + bonificacion;

            //Salida de informacion
            txtSueldobruto.Text = "$."+Convert.ToString(sueldobruto);
            txtBonificacion.Text= "$." + Convert.ToString(bonificacion);
            txtSueldoneto.Text= "$." + Convert.ToString(sueldoneto);


        }
    }
}
