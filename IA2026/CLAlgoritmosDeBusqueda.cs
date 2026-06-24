using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IA2026
{
    public static class CLAlgoritmosDeBusqueda
    {
        public static List<CLEstado> AnchuraPrioritaria(CLEstado Inicial)
        { 
            
            List<CLEstado> Solucion= new List<CLEstado>();
            List<CLEstado> Abiertos = new List<CLEstado>();
            List<CLEstado> Cerrados = new List<CLEstado>();
            List<CLEstado> Hijos = new List<CLEstado>();
            CLEstado Actual= new CLEstado();
           
            Abiertos.Add(Inicial);
            Actual = Abiertos[0];
            while (!Actual.EsFinal()&&Abiertos.Count>0) 
            { 
                Cerrados.Add(Actual);
                Abiertos.RemoveAt(0);
                Hijos = Actual.GenerarHijos();
                Hijos = TratarRepetidos(Hijos, Abiertos, Cerrados);
                foreach (CLEstado a in Hijos)
                    Abiertos.Add(a);
                Actual = Abiertos[0];
            }
            if (Actual.EsFinal())
            {
                Solucion.Add(Actual);
                while (Actual.padre != null)
                { 
                    Solucion.Add(Actual.padre);
                    Actual=Actual.padre;
                }                
            }            
            return Solucion;                            
        }

        // A* general que permite escoger heurística: 1->h1, 2->h2, 3->h3
        public static List<CLEstado> AEstrella(CLEstado Inicial, int modoHeuristica)
        {
            List<CLEstado> Solucion = new List<CLEstado>();
            List<CLEstado> Abiertos = new List<CLEstado>();
            List<CLEstado> Cerrados = new List<CLEstado>();
            Abiertos.Add(Inicial);

            while (Abiertos.Count > 0)
            {
                // seleccionar el nodo con menor f = g + h
                CLEstado Actual = Abiertos[0];
                int mejorF = Actual.nivel + CalcularHeuristica(Actual, modoHeuristica);
                for (int i = 1; i < Abiertos.Count; i++)
                {
                    int f = Abiertos[i].nivel + CalcularHeuristica(Abiertos[i], modoHeuristica);
                    if (f < mejorF)
                    {
                        mejorF = f;
                        Actual = Abiertos[i];
                    }
                }

                if (Actual.EsFinal())
                {
                    Solucion.Add(Actual);
                    while (Actual.padre != null)
                    {
                        Solucion.Add(Actual.padre);
                        Actual = Actual.padre;
                    }
                    return Solucion;
                }

                Abiertos.Remove(Actual);
                Cerrados.Add(Actual);

                List<CLEstado> Hijos = Actual.GenerarHijos();
                // eliminar repetidos básicos respecto a abiertos/cerrados
                Hijos = TratarRepetidos(Hijos, Abiertos, Cerrados);
                foreach (var hijo in Hijos)
                {
                    // comprobar cerrados: si existe, comparar f
                    int indiceCerrado = -1;
                    for (int ci = 0; ci < Cerrados.Count; ci++)
                    {
                        if (hijo.EsIgual(Cerrados[ci]))
                        {
                            indiceCerrado = ci; break;
                        }
                    }

                    int fHijo = hijo.nivel + CalcularHeuristica(hijo, modoHeuristica);
                    if (indiceCerrado != -1)
                    {
                        int fC = Cerrados[indiceCerrado].nivel + CalcularHeuristica(Cerrados[indiceCerrado], modoHeuristica);
                        if (fHijo < fC)
                        {
                            // Reabrir: eliminar de cerrados y permitir su inserción en abiertos con nuevo coste
                            Cerrados.RemoveAt(indiceCerrado);
                        }
                        else
                        {
                            // coste no mejor -> ignorar
                            continue;
                        }
                    }

                    // comprobar abiertos
                    bool enAbiertos = false;
                    for (int i = 0; i < Abiertos.Count; i++)
                    {
                        if (hijo.EsIgual(Abiertos[i]))
                        {
                            enAbiertos = true;
                            int fA = Abiertos[i].nivel + CalcularHeuristica(Abiertos[i], modoHeuristica);
                            if (fHijo < fA)
                            {
                                // reemplazar con el nuevo coste (posible reordenación implícita)
                                Abiertos[i] = hijo;
                            }
                            break;
                        }
                    }
                    if (!enAbiertos)
                    {
                        Abiertos.Add(hijo);
                    }
                }
            }

            return Solucion;
        }

        private static int CalcularHeuristica(CLEstado estado, int modo)
        {
            switch (modo)
            {
                case 1: return CalcularH1(estado);
                case 2: return CalcularH2(estado);
                case 3: return CalcularH3(estado);
                default: return CalcularH2(estado);
            }
        }

        public static List<CLEstado> ProfundidadLimitada(CLEstado Inicial, int Limite)
        {
            
            List<CLEstado> Solucion = new List<CLEstado>();
            List<CLEstado> Abiertos = new List<CLEstado>();
            List<CLEstado> Cerrados = new List<CLEstado>();
            List<CLEstado> Hijos = new List<CLEstado>();
            CLEstado Actual = null;
            
            Abiertos.Add(Inicial);
            while (Abiertos.Count > 0)
            {
                Actual = Abiertos[Abiertos.Count - 1];
                if (Actual.EsFinal())
                    break;
                Cerrados.Add(Actual);
                Abiertos.RemoveAt(Abiertos.Count - 1);
                if (Actual.nivel <= Limite)
                {
                    Hijos = Actual.GenerarHijos();
                    Hijos = TratarRepetidosProfundidad(Hijos, Abiertos, Cerrados);
                    foreach (CLEstado a in Hijos)
                        Abiertos.Add(a);
                }
            }
            if (Actual != null && Actual.EsFinal())
            {
                Solucion.Add(Actual);
                while (Actual.padre != null)
                {
                    Solucion.Add(Actual.padre);
                    Actual = Actual.padre;
                }
            }
            return Solucion;
        }
        private static List<CLEstado> TratarRepetidos(List<CLEstado> hijos, List<CLEstado> abiertos, List<CLEstado> cerrados)
        {
            List<CLEstado> HijosDepurado = new List<CLEstado>();
            bool encontrado=false;
            foreach (CLEstado hijo in hijos)
            {
                encontrado = false;
                // comparar con abiertos
                foreach (var a in abiertos)
                {
                    if (hijo.EsIgual(a))
                    {
                        encontrado = true; break;
                    }
                }

                if (encontrado) continue;

                
                foreach (var c in cerrados)
                {
                    if (hijo.EsIgual(c))
                    {
                        encontrado = true; break;
                    }
                }

                if (!encontrado)
                {
                    HijosDepurado.Add(hijo);
                }
            }

            return HijosDepurado;
        }

        
        private static int HeuristicaMalColocadas(CLEstado estado)
        {
            int[,] t = estado.tablero;
            int contador = 0;
            int[,] objetivo = new int[3, 3] { { 1, 2, 3 }, { 4, 5, 6 }, { 7, 8, 0 } };
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    if (t[i, j] != 0 && t[i, j] != objetivo[i, j]) contador++;
                }
            }
            return contador;
        }

      
        public static int CalcularH1(CLEstado estado)
        {
            return HeuristicaMalColocadas(estado);
        }

        
        public static int CalcularH2(CLEstado estado)
        {
            return estado.h2();
        }

        
        public static int CalcularS(CLEstado estado)
        {
            int[,] t = estado.tablero;
            int suma = 0;
            for (int i = 1; i <= 8; i++)
            {
                
                int ri = -1, ci = -1;
                for (int r = 0; r < 3; r++)
                    for (int c = 0; c < 3; c++)
                        if (t[r, c] == i) { ri = r; ci = c; }

                if (ri == 1 && ci == 1)
                {
                    suma += 1; 
                }
                else
                {
                    int sucesora = (i == 8) ? 0 : i + 1;
                    
                    int rs = -1, cs = -1;
                    for (int r = 0; r < 3; r++)
                        for (int c = 0; c < 3; c++)
                            if (t[r, c] == sucesora) { rs = r; cs = c; }

                    // posición final de la sucesora
                    int objetivoRow, objetivoCol;
                    if (sucesora == 0)
                    {
                        objetivoRow = 2; objetivoCol = 2;
                    }
                    else
                    {
                        objetivoRow = (sucesora - 1) / 3;
                        objetivoCol = (sucesora - 1) % 3;
                    }

                    if (rs == objetivoRow && cs == objetivoCol)
                        suma += 0;
                    else
                        suma += 2;
                }
            }
            return suma;
        }

        
        public static int CalcularH3(CLEstado estado)
        {
            return estado.h3();
        }

        
        public static List<CLEstado> AEstrellaMalColocadas(CLEstado Inicial)
        {
            List<CLEstado> Solucion = new List<CLEstado>();
            List<CLEstado> Abiertos = new List<CLEstado>();
            List<CLEstado> Cerrados = new List<CLEstado>();
            Abiertos.Add(Inicial);

            while (Abiertos.Count > 0)
            {
                
                CLEstado Actual = Abiertos[0];
                int mejorF = Actual.nivel + HeuristicaMalColocadas(Actual);
                for (int i = 1; i < Abiertos.Count; i++)
                {
                    int f = Abiertos[i].nivel + HeuristicaMalColocadas(Abiertos[i]);
                    if (f < mejorF)
                    {
                        mejorF = f;
                        Actual = Abiertos[i];
                    }
                }

                if (Actual.EsFinal())
                {
                    Solucion.Add(Actual);
                    while (Actual.padre != null)
                    {
                        Solucion.Add(Actual.padre);
                        Actual = Actual.padre;
                    }
                    return Solucion;
                }

                Abiertos.Remove(Actual);
                Cerrados.Add(Actual);

                List<CLEstado> Hijos = Actual.GenerarHijos();
                foreach (var hijo in Hijos)
                {
                    bool saltar = false;
                    
                    foreach (var c in Cerrados)
                    {
                        if (hijo.EsIgual(c))
                        {
                            int fHijo = hijo.nivel + HeuristicaMalColocadas(hijo);
                            int fC = c.nivel + HeuristicaMalColocadas(c);
                            if (fHijo >= fC) { saltar = true; break; }
                        }
                    }
                    if (saltar) continue;

                    bool enAbiertos = false;
                    for (int i = 0; i < Abiertos.Count; i++)
                    {
                        if (hijo.EsIgual(Abiertos[i]))
                        {
                            enAbiertos = true;
                            int fHijo = hijo.nivel + HeuristicaMalColocadas(hijo);
                            int fA = Abiertos[i].nivel + HeuristicaMalColocadas(Abiertos[i]);
                            if (fHijo < fA)
                            {
                          
                                Abiertos[i] = hijo;
                            }
                            break;
                        }
                    }
                    if (!enAbiertos)
                    {
                        Abiertos.Add(hijo);
                    }
                }
            }

            return Solucion;
        }

        private static List<CLEstado> TratarRepetidosProfundidad(List<CLEstado> hijos, List<CLEstado> abiertos, List<CLEstado> cerrados)
        {
            List<CLEstado> HijosDepurado = new List<CLEstado>();
            bool encontrado = false;
            foreach (CLEstado hijo in hijos)
            {
                encontrado = false;
            
                foreach (var a in abiertos)
                {
                    if (hijo.EsIgual(a))
                    {
                        encontrado = true; break;
                    }
                }

                if (encontrado) continue;

                foreach (var c in cerrados)
                {
                    if (hijo.EsIgual(c))
                    {
                        if (hijo.nivel>=c.nivel)
                            encontrado = true; break;
                    }
                }

                if (!encontrado)
                {
                    HijosDepurado.Add(hijo);
                }
            }

            return HijosDepurado;
        }
    }
}
