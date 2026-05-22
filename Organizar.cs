//clase Organizar
public class Organizar{                                                         
    public String[] equipo = {"A", "B", "C", "D", "E", "F", "M", "P", "G", "H", "L", "Y"};      //Variables de nombre de los equipo
    public int[] win = new int[12];                                                             //victorias de los equipo
    public int[] lose = new int[12];                                                            //derrotas de los equipo
    public int[] care = new int[12];                                                            //carreras de los equipos
    public String CHA = " ";                                                                    //variable vacio
    public int vac = 0;                                                                         //variable cero
    public int valA, valB,var1 =2, var2 = 3;                                                    //variable contadores
    public String[] pos = {"1ro", "2do", "3ro", "4to", "5to", "6to", "7mo", "8vo"};             //Variables de posiciones

    public void Ordenar(){                                      //Metodo para organizar los equipo en orden
        for (int cont = 0; cont <= 11; cont++)
        {
            valA = 0; valB = 1;
            for (int sum = 0; sum <= 10; sum++)
            {
                if (win[valA] < win[valB] || win[valA] == win[valB] && care[valA] < care[valB])
                {
                    CHA = equipo[valA]; equipo[valA] = equipo[valB]; equipo[valB] = CHA;
                    vac = win[valA]; win[valA] = win[valB]; win[valB] = vac;
                    vac = care[valA]; care[valA] = care[valB]; care[valB] = vac;
                }
                valA++; valB++;
            }
        }
        for (int cont = 0; cont <= 11; cont++) { lose[cont] = win[cont] - 17; }             //contador para contar las derratas de c/a team
        
    }//fin del metodo Ordenar

    public void Mostrar(){                                      //Metodo para mostrar los equipo
        Console.WriteLine("\nOrdenado");
        for (int cont = 0; cont <= 11; cont++) { Console.WriteLine(equipo[cont] + ": " + win[cont] + "W" + lose[cont] + "L " + care[cont] + "C"); }
        
    }//fin del metodo Mostrar

    public void Nombrar(){                                       //Metodo para Nombrar los equipo

        for (int cont = 0; cont <= 7; cont++){
            if (equipo[cont] == "A") { equipo[cont] = "Anahen"; }            if (equipo[cont] == "B") { equipo[cont] = "Baltimore"; }
            if (equipo[cont] == "C") { equipo[cont] = "Colorado"; }            if (equipo[cont] == "D") { equipo[cont] = "Dallas"; }

            if (equipo[cont] == "E") { equipo[cont] = "Eugene"; }            if (equipo[cont] == "F") { equipo[cont] = "Florida"; }
            if (equipo[cont] == "M") { equipo[cont] = "Miami"; }            if (equipo[cont] == "P") { equipo[cont] = "Pittsburgh"; }

            if (equipo[cont] == "G") { equipo[cont] = "Georgia"; }            if (equipo[cont] == "H") { equipo[cont] = "Houston"; }
            if (equipo[cont] == "L") { equipo[cont] = "Los Angeles"; }            if (equipo[cont] == "Y") { equipo[cont] = "Yankee"; }
        }
    }//fin del metodo Nombrar

    public void Clasificado() {                                  //Metodo para mostrar los clasificados de c/a team
        Console.WriteLine("\nClasificados");
        for (int cont = 0; cont <= 7; cont++) { Console.WriteLine(pos[cont] + ": " + equipo[cont]); }
    }//fin del metodo Clasificado
    

    
}//fin de la clase Organizar