using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace calculadoradepromedioacademico.cs
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
                double n1 = Convert.ToDouble(txtNota1.Text);
                double n2 = Convert.ToDouble(txtNota2.Text);
                double n3 = Convert.ToDouble(txtNota3.Text);
                double n4 = Convert.ToDouble(txtNota4.Text);

                Evaluacion eval = new Evaluacion();
                eval.EstablecerNotas(n1, n2, n3, n4);

                if (!eval.NotasValidas())
                {
                    MessageBox.Show("Todas las notas deben estar entre 0 y 100.");
                    return;
                }

                double promedio = eval.CalcularPromedio();
                string estado = eval.ObtenerEstado();

                lblPromedio.Text = "Promedio: " + promedio.ToString("0.00");
                lblEstado.Text = "Estado: " + estado;
            }
        }
    }

    
