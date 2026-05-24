using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace IA2026
{
    //h
    public partial class FRMOchoPuzzle : Form
    {
        private int contador = 0;
        private String pos0;
        private String[,] posiciones;
        private List<CLEstado> Resultado = new List<CLEstado>();
        private int tamañoResultado = 0;
        private int tamañoResultado2 = 0;
        private int aux = 0;
        public FRMOchoPuzzle()
        {
            InitializeComponent();
        }

        private void LBL00_Click(object sender, EventArgs e)
        {
            if (LBL10.Text == "0")
            {
                LBL10.Text = LBL00.Text;
                LBL00.Text = "0";
            }
            else if (LBL01.Text == "0")
            {
                LBL01.Text = LBL00.Text;
                LBL00.Text = "0";
            }
        }

        private void LBL10_Click(object sender, EventArgs e)
        {
            if (LBL00.Text == "0")
            {
                LBL00.Text = LBL10.Text;
                LBL10.Text = "0";
            }
            else if (LBL11.Text == "0")
            {
                LBL11.Text = LBL10.Text;
                LBL10.Text = "0";
            }
            else if (LBL20.Text == "0")
            {
                LBL20.Text = LBL10.Text;
                LBL10.Text = "0";
            }
        }

        private void LBL20_Click(object sender, EventArgs e)
        {
            if (LBL10.Text == "0")
            {
                LBL10.Text = LBL20.Text;
                LBL20.Text = "0";
            }
            else if (LBL21.Text == "0")
            {
                LBL21.Text = LBL20.Text;
                LBL20.Text = "0";
            }
        }

        private void LBL01_Click(object sender, EventArgs e)
        {
            if (LBL00.Text == "0")
            {
                LBL00.Text = LBL01.Text;
                LBL01.Text = "0";
            }
            else if (LBL11.Text == "0")
            {
                LBL11.Text = LBL01.Text;
                LBL01.Text = "0";
            }
            else if (LBL02.Text == "0")
            {
                LBL02.Text = LBL01.Text;
                LBL01.Text = "0";
            }
        }

        private void LBL11_Click(object sender, EventArgs e)
        {
            if (LBL01.Text == "0")
            {
                LBL01.Text = LBL11.Text;
                LBL11.Text = "0";
            }
            else if (LBL10.Text == "0")
            {
                LBL10.Text = LBL11.Text;
                LBL11.Text = "0";
            }
            else if (LBL21.Text == "0")
            {
                LBL21.Text = LBL11.Text;
                LBL11.Text = "0";
            }
            else if (LBL12.Text == "0")
            {
                LBL12.Text = LBL11.Text;
                LBL11.Text = "0";
            }
        }

        private void LBL21_Click(object sender, EventArgs e)
        {
            if (LBL11.Text == "0")
            {
                LBL11.Text = LBL21.Text;
                LBL21.Text = "0";
            }
            else if (LBL20.Text == "0")
            {
                LBL20.Text = LBL21.Text;
                LBL21.Text = "0";
            }
            else if (LBL22.Text == "0")
            {
                LBL22.Text = LBL21.Text;
                LBL21.Text = "0";
            }
        }

        private void LBL02_Click(object sender, EventArgs e)
        {
            if (LBL01.Text == "0")
            {
                LBL01.Text = LBL02.Text;
                LBL02.Text = "0";
            }
            else if (LBL12.Text == "0")
            {
                LBL12.Text = LBL02.Text;
                LBL02.Text = "0";
            }
        }

        private void LBL12_Click(object sender, EventArgs e)
        {
            if (LBL11.Text == "0")
            {
                LBL11.Text = LBL12.Text;
                LBL12.Text = "0";
            }
            else if (LBL22.Text == "0")
            {
                LBL22.Text = LBL12.Text;
                LBL12.Text = "0";
            }
            else if (LBL02.Text == "0")
            {
                LBL02.Text = LBL12.Text;
                LBL12.Text = "0";
            }
        }

        private void LBL22_Click(object sender, EventArgs e)
        {
            if (LBL21.Text == "0")
            {
                LBL21.Text = LBL22.Text;
                LBL22.Text = "0";
            }
            else if (LBL12.Text == "0")
            {
                LBL12.Text = LBL22.Text;
                LBL22.Text = "0";
            }
        }

        private void BTNDesordenar_Click(object sender, EventArgs e)
        {
            TMRReloj.Enabled = true;
        }

        private void TMRReloj_Tick(object sender, EventArgs e)
        {
            posiciones = new string[3, 3];

            posiciones[0, 0] = LBL00.Text;
            posiciones[0, 1] = LBL01.Text;
            posiciones[0, 2] = LBL02.Text;
            posiciones[1, 0] = LBL10.Text;
            posiciones[1, 1] = LBL11.Text;
            posiciones[1, 2] = LBL12.Text;
            posiciones[2, 0] = LBL20.Text;
            posiciones[2, 1] = LBL21.Text;
            posiciones[2, 2] = LBL22.Text;



            if (contador < 50)
            {
                contador++;
                LBLContador.Text = contador.ToString();

                for (int i = 0; i < 3; i++)
                {
                    for (int j = 0; j < 3; j++)
                    {
                        if (posiciones[i, j] == "0")
                        {
                            pos0 = i.ToString() + j.ToString();
                        }

                    }
                }

                Random rn = new Random();
                int aleatorio = 0;
                switch (pos0)
                {
                    case "00":
                        aleatorio = rn.Next(1, 3);
                        if (aleatorio == 1)
                        {
                            LBL00.Text = LBL10.Text;
                            LBL10.Text = "0";
                        }
                        else
                        {
                            LBL00.Text = LBL01.Text;
                            LBL01.Text = "0";
                        }

                        break;
                    case "01":

                        aleatorio = rn.Next(1, 4);
                        if (aleatorio == 1)
                        {
                            LBL01.Text = LBL00.Text;
                            LBL00.Text = "0";
                        }
                        else
                        {
                            if (aleatorio == 2)
                            {
                                LBL01.Text = LBL11.Text;
                                LBL11.Text = "0";
                            }
                            else
                            {
                                LBL01.Text = LBL02.Text;
                                LBL02.Text = "0";

                            }
                        }

                        break;
                    case "02":
                        aleatorio = rn.Next(1, 3);
                        if (aleatorio == 1)
                        {
                            LBL02.Text = LBL01.Text;
                            LBL01.Text = "0";
                        }
                        else
                        {
                            LBL02.Text = LBL12.Text;
                            LBL12.Text = "0";
                        }

                        break;
                    case "10":
                        aleatorio = rn.Next(1, 4);
                        if (aleatorio == 1)
                        {
                            LBL10.Text = LBL00.Text;
                            LBL00.Text = "0";
                        }
                        else
                        {
                            if (aleatorio == 2)
                            {
                                LBL10.Text = LBL11.Text;
                                LBL11.Text = "0";
                            }
                            else
                            {
                                LBL10.Text = LBL20.Text;
                                LBL20.Text = "0";

                            }
                        }

                        break;
                    case "11":
                        aleatorio = rn.Next(1, 5);
                        if (aleatorio == 1)
                        {
                            LBL11.Text = LBL01.Text;
                            LBL01.Text = "0";
                        }
                        else
                        {
                            if (aleatorio == 2)
                            {
                                LBL11.Text = LBL12.Text;
                                LBL12.Text = "0";

                            }
                            else
                            {
                                if (aleatorio == 3)
                                {
                                    LBL11.Text = LBL21.Text;
                                    LBL21.Text = "0";
                                }
                                else
                                {
                                    LBL11.Text = LBL10.Text;
                                    LBL10.Text = "0";

                                }
                            }
                        }

                        break;
                    case "12":
                        aleatorio = rn.Next(1, 4);
                        if (aleatorio == 1)
                        {
                            LBL12.Text = LBL02.Text;
                            LBL02.Text = "0";
                        }
                        else
                        {
                            if (aleatorio == 2)
                            {
                                LBL12.Text = LBL11.Text;
                                LBL11.Text = "0";
                            }
                            else
                            {
                                LBL12.Text = LBL22.Text;
                                LBL22.Text = "0";

                            }
                        }

                        break;
                    case "20":
                        aleatorio = rn.Next(1, 3);
                        if (aleatorio == 1)
                        {
                            LBL20.Text = LBL10.Text;
                            LBL10.Text = "0";
                        }
                        else
                        {
                            LBL20.Text = LBL21.Text;
                            LBL21.Text = "0";
                        }

                        break;
                    case "21":
                        aleatorio = rn.Next(1, 4);
                        if (aleatorio == 1)
                        {
                            LBL21.Text = LBL20.Text;
                            LBL20.Text = "0";
                        }
                        else
                        {
                            if (aleatorio == 2)
                            {
                                LBL21.Text = LBL11.Text;
                                LBL11.Text = "0";
                            }
                            else
                            {
                                LBL21.Text = LBL22.Text;
                                LBL22.Text = "0";

                            }
                        }

                        break;
                    case "22":

                        aleatorio = rn.Next(1, 3);
                        if (aleatorio == 1)
                        {
                            LBL22.Text = LBL21.Text;
                            LBL21.Text = "0";
                        }
                        else
                        {
                            LBL22.Text = LBL12.Text;
                            LBL12.Text = "0";
                        }

                        break;
                }

            }
            else
            {
                TMRReloj.Enabled = false;
                MessageBox.Show("Reloj apagado");
                LBLContador.Text = "";
                contador = 0;
            }
        }

        private void BTNGenerarHijos_Click(object sender, EventArgs e)
        {
            CLEstado Inicial = new CLEstado(Convert.ToInt32(LBL00.Text),
                                            Convert.ToInt32(LBL01.Text),
                                            Convert.ToInt32(LBL02.Text),
                                            Convert.ToInt32(LBL10.Text),
                                            Convert.ToInt32(LBL11.Text),
                                            Convert.ToInt32(LBL12.Text),
                                            Convert.ToInt32(LBL20.Text),
                                            Convert.ToInt32(LBL21.Text),
                                            Convert.ToInt32(LBL22.Text)
                                            );
            List<CLEstado> Hijos = Inicial.GenerarHijos();
            FRMHijos A = new FRMHijos();
            A.Hijos = Hijos;
            A.ShowDialog();
        }

        private void BTNEsFinal_Click(object sender, EventArgs e)
        {
            CLEstado Inicial = new CLEstado(Convert.ToInt32(LBL00.Text),
                                            Convert.ToInt32(LBL01.Text),
                                            Convert.ToInt32(LBL02.Text),
                                            Convert.ToInt32(LBL10.Text),
                                            Convert.ToInt32(LBL11.Text),
                                            Convert.ToInt32(LBL12.Text),
                                            Convert.ToInt32(LBL20.Text),
                                            Convert.ToInt32(LBL21.Text),
                                            Convert.ToInt32(LBL22.Text)
                                            );
            if (Inicial.EsFinal())
            {
                MessageBox.Show("ES el estado FINAL");
            }
            else 
            {
                MessageBox.Show("NO ES el estado FINAL");
            }
        }

        private void BTNAnchuraPrioritaria_Click(object sender, EventArgs e)
        {
              CLEstado Inicial = new CLEstado(Convert.ToInt32(LBL00.Text),
                                            Convert.ToInt32(LBL01.Text),
                                            Convert.ToInt32(LBL02.Text),
                                            Convert.ToInt32(LBL10.Text),
                                            Convert.ToInt32(LBL11.Text),
                                            Convert.ToInt32(LBL12.Text),
                                            Convert.ToInt32(LBL20.Text),
                                            Convert.ToInt32(LBL21.Text),
                                            Convert.ToInt32(LBL22.Text)
                                            );
            Resultado=CLAlgoritmosDeBusqueda.AnchuraPrioritaria(Inicial);
           

              if (Resultado.Count > 0)
              {

                tamañoResultado = Resultado.Count-2;
                tamañoResultado2 = Resultado.Count;
                

                MessageBox.Show("Solucion Encontrada en el nivel en el  nivel "+(tamañoResultado+1));
                timer1.Enabled = true;
       

            


              }
              else
              { 
                  MessageBox.Show("Solucion No Encontrada"); 

              }
           
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
           
            String pos = "";
            int valor = 0;
            CLEstado estado = new CLEstado();
            if (tamañoResultado >=0)
                
            { 
                estado = Resultado[tamañoResultado];
                for (int i = 0; i < 3; i++)
                {
                    for (int j = 0; j < 3; j++)
                    {
                       pos = i.ToString()+ j.ToString();
                       valor = estado.tablero[i, j];
                       MostrarTablero(pos, valor);

                }
                        
                }
                tamañoResultado--;
            }
            else
            {
                timer1.Enabled = false;
                MessageBox.Show("Ejercicio Resuelto");
                //timer2.Enabled = true;
                

                            
            }
           
            
        }
        private void timer2_Tick(object sender, EventArgs e)
        {
            String pos = "";
            int valor = 0;
            CLEstado estado = new CLEstado();
            if (aux < tamañoResultado2)
            {
                estado = Resultado[aux];
                for (int i = 0; i < 3; i++)
                {
                    for (int j = 0; j < 3; j++)
                    {
                        pos = i.ToString() + j.ToString();
                        valor = estado.tablero[i, j];
                        MostrarTablero(pos, valor);

                    }

                }
                aux++;
            }
            else
            {
                timer2.Enabled = false;
            }
        }
        public void MostrarTablero(string pos, int valor)
        {
            switch (pos)
            {
                case "00":
                    LBL00.Text = valor.ToString();
                    break;
                case "01":
                    LBL01.Text = valor.ToString();
                    break;
                case "02":
                    LBL02.Text = valor.ToString();
                    break;
                case "10":
                    LBL10.Text = valor.ToString();
                    break;
                case "11":
                    LBL11.Text = valor.ToString();
                    break;
                case "12":
                    LBL12.Text = valor.ToString();
                    break;
                case "20":
                    LBL20.Text = valor.ToString();
                    break;
                case "21":
                    LBL21.Text = valor.ToString();
                    break;
                case "22":
                    LBL22.Text = valor.ToString();
                    break;

            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            int num = Convert.ToInt32(cajaNumero.Text);
            CLEstado Inicial = new CLEstado(Convert.ToInt32(LBL00.Text),
                                            Convert.ToInt32(LBL01.Text),
                                            Convert.ToInt32(LBL02.Text),
                                            Convert.ToInt32(LBL10.Text),
                                            Convert.ToInt32(LBL11.Text),
                                            Convert.ToInt32(LBL12.Text),
                                            Convert.ToInt32(LBL20.Text),
                                            Convert.ToInt32(LBL21.Text),
                                            Convert.ToInt32(LBL22.Text)
                                            );
            Resultado = CLAlgoritmosDeBusqueda.ProfundidadLimitada(Inicial, num);

            if (Resultado.Count > 0)
            {

                tamañoResultado = Resultado.Count - 2;
                tamañoResultado2 = Resultado.Count;


                MessageBox.Show("Solucion Encontrada en el nivel en el  nivel " + (tamañoResultado + 1));
                timer1.Enabled = true;





            }
            else
            {
                MessageBox.Show("Solucion No Encontrada");

            }
        }

        private void domainUpDown1_SelectedItemChanged(object sender, EventArgs e)
        {

        }

        private void cajaNumero_SelectedItemChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            // Búsqueda en profundidad iterativa
            int limite = 0;
            if (!int.TryParse(cajaNumero.Text, out limite) || limite < 1)
            {
                MessageBox.Show("Introduzca un límite válido (entero >= 1)");
                return;
            }

            CLEstado Inicial = new CLEstado(Convert.ToInt32(LBL00.Text),
                                            Convert.ToInt32(LBL01.Text),
                                            Convert.ToInt32(LBL02.Text),
                                            Convert.ToInt32(LBL10.Text),
                                            Convert.ToInt32(LBL11.Text),
                                            Convert.ToInt32(LBL12.Text),
                                            Convert.ToInt32(LBL20.Text),
                                            Convert.ToInt32(LBL21.Text),
                                            Convert.ToInt32(LBL22.Text)
                                            );

            // Iterar profundidades desde 1 hasta limite
            for (int prof = 1; prof <= limite; prof++)
            {
                Resultado = CLAlgoritmosDeBusqueda.ProfundidadLimitada(Inicial, prof);

                if (Resultado != null && Resultado.Count > 0)
                {
                    tamañoResultado = Resultado.Count - 2;
                    tamañoResultado2 = Resultado.Count;
                    MessageBox.Show("Solucion Encontrada en el nivel " + (tamañoResultado + 1) + " (prof=" + prof + ")");
                    timer1.Enabled = true;
                    return;
                }
            }

            MessageBox.Show("Solucion No Encontrada hasta profundidad " + limite);
        }

        private void domainUpDown1_SelectedItemChanged_1(object sender, EventArgs e)
        {

        }
    }
}
