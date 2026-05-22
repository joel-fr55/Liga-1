//clase Playoffs
public class Playoffs{
    public String[] Clasificados = new string[8];                                       //variables para los nombres de los team
    public String[] Ganador = new string[7];                                            //variables para definir los ganadores
    public int V, H;                                                                    //variables para contar las victorias y derrotas
    public int WinV, WinH;                                                              //variables para contar las victorias y derrotas V/H
    public String Visit = " ", Home = " ";                                              //variables de los nombre de equipos HOME Y VISIT de c/a game

    public void LosPlayoffs(){                                                         //metodo para Mostrar los Playoffs
        Console.WriteLine("\n********************************* THE PLAYOFF ***********************************");
        Console.WriteLine("{0}\t{1} {2} {3}\t\t{4}", "(1 Clasification)",  Clasificados[0], "-" , Clasificados[7], "(8 Clasification)");
        Console.WriteLine("{0}\t{1} {2} {3}\t\t{4}", "(4 Clasification)",  Clasificados[3], "-" , Clasificados[4], "(5 Clasification)");
        Console.WriteLine("{0}\t{1} {2} {3}\t\t{4}", "(2 Clasification)",  Clasificados[1], "-" , Clasificados[6], "(7 Clasification)");
        Console.WriteLine("{0}\t{1} {2} {3}\t\t{4}\n", "(3 Clasification)",  Clasificados[2], "-" , Clasificados[5], "(6 Clasification)");

    }//fin del metodo LosPlayoffs

    public void Contar(){                                                               //metodo para contar las carreras
        Random numerosAleatorios = new Random();
        { do { V = numerosAleatorios.Next(0, 10); H = numerosAleatorios.Next(0, 10); } while (V == H); }     
    }//fin del metodo Contar
    
    public void Reiniciar() { WinV = 0; WinH = 0; }                                //metodo para Reiniciar las victorias y derrotas
    
    public void Versus(String team1, String team2){                                //metodo para Mostrar los Versus de c/a partido
        Visit = team1; Home = team2;
        Contar();
        Console.WriteLine(Visit + ":" + V + " VS " + Home + ":" + H);
    }

    public void Round1(){                                                         //metodo para Jugar el Round 1
        Console.WriteLine("\n\tROUND 1");

        do{ Versus(Clasificados[0], Clasificados[7]);
            if (V >= H) { WinV++; } if (H >= V) { WinH++; }
            Console.ReadKey(); 
        } while (WinV <= 2 && WinH <= 2);
        if (WinV >= WinH) { Ganador[0] = Visit; } else { Ganador[0] = Home; }
        Console.WriteLine("\nGanador: " + Ganador[0] + "\t");
        Console.WriteLine(WinV + " - " + WinH + "\n");
        Reiniciar();
        //---------------------------------------------------------------------------------------------------------------
        Console.ReadKey();
        do{ Versus(Clasificados[3], Clasificados[4]);
            if (V >= H) { WinV++; } if (H >= V) { WinH++; }
            Console.ReadKey(); 
        } while (WinV <= 2 && WinH <= 2);
        if (WinV >= WinH) { Ganador[1] = Visit; } else { Ganador[1] = Home; }
        Console.WriteLine("\nGanador: " + Ganador[1] + "\t");
        Console.WriteLine(WinV + " - " + WinH + "\n");
        Reiniciar();
        //---------------------------------------------------------------------------------------------------------------
        Console.ReadKey();
        do{ Versus(Clasificados[1], Clasificados[6]);
            if (V >= H) { WinV++; } if (H >= V) { WinH++; }
            Console.ReadKey(); 
        } while (WinV <= 2 && WinH <= 2);
        if (WinV >= WinH) { Ganador[2] = Visit; } else { Ganador[2] = Home; }
        Console.WriteLine("\nGanador: " + Ganador[2] + "\t");
        Console.WriteLine(WinV + " - " + WinH + "\n");
        Reiniciar();
        //---------------------------------------------------------------------------------------------------------------
        Console.ReadKey();
        do{ Versus(Clasificados[2], Clasificados[5]);
            if (V >= H) { WinV++; } if (H >= V) { WinH++; }
            Console.ReadKey(); 
        } while (WinV <= 2 && WinH <= 2);
        if (WinV >= WinH) { Ganador[3] = Visit; } else { Ganador[3] = Home; }
        Console.WriteLine("\nGanador: " + Ganador[3] + "\t");
        Console.WriteLine(WinV + " - " + WinH + "\n");
        Reiniciar();
    
    }//fin del metodo Round1

    public void Round2(){                                                         //metodo para Jugar el Round 2
        Console.WriteLine("\n*********************** ROUND 2 ***************************");
        Console.WriteLine("{0}\t{1} {2} {3}", "(1 Semifinal)",  Ganador[0], "-", Ganador[1]);
        Console.WriteLine("{0}\t{1} {2} {3}\t\t\n\n", "(2 Semifinal)",  Ganador[2], "-", Ganador[3]);

        Console.ReadKey();
        do{ Versus(Ganador[0], Ganador[1]);
            if (V >= H) { WinV++; } if (H >= V) { WinH++; }
            Console.ReadKey(); 
        } while (WinV <= 2 && WinH <= 2);
        if (WinV >= WinH) { Ganador[4] = Visit; } else { Ganador[4] = Home; }
        Console.WriteLine("\nGanador: " + Ganador[4] + "\t");
        Console.WriteLine(WinV + " - " + WinH + "\n");
        Reiniciar();
        
        Console.ReadKey();
        do{ Versus(Ganador[2], Ganador[3]);
            if (V >= H) { WinV++; } if (H >= V) { WinH++; }
            Console.ReadKey(); 
        } while (WinV <= 2 && WinH <= 2);
        if (WinV >= WinH) { Ganador[5] = Visit; } else { Ganador[5] = Home; }
        Console.WriteLine("\nGanador: " + Ganador[5] + "\t");
        Console.WriteLine(WinV + " - " + WinH + "\n");
        Reiniciar();
    }//fin del metodo Round2

    public void Final(){                                                         //metodo para Jugar la Final
        Console.WriteLine("\n*********************** GRAN FINAL ***************************");
        Console.WriteLine("\t\t{0}{1} {2} {3}\n", "     ", Ganador[4], "-", Ganador[5]);

        Console.ReadKey();
        do{ Versus(Ganador[4], Ganador[5]);
            if (V >= H) { WinV++; } if (H >= V) { WinH++; }
            Console.ReadKey(); 
        } while (WinV <= 3 && WinH <= 3);
        if (WinV >= WinH) { Ganador[6] = Visit; } else { Ganador[6] = Home; }
        //Reiniciar();
    }//fin del metodo Final

    public void NombreCompleto(){                                                   //metodo nombrar nombre completo del team
        if (Ganador[6] == "Anahen") { Ganador[6] = "Anahen Autentic"; } if (Ganador[6] == "Baltimore") { Ganador[6] = "Baltimore Bat"; }
        if (Ganador[6] == "Colorado") { Ganador[6] = "Colorado Cobra"; } if (Ganador[6] == "Dallas") { Ganador[6] = "Dallas Dinamic Dragonfly"; }
        if (Ganador[6] == "Eugene") { Ganador[6] = "Eugene Extraordinari Eangle"; }  if (Ganador[6] == "Florida") { Ganador[6] = "Florida Fantastic Fish"; }
        if (Ganador[6] == "Georgia") { Ganador[6] = "Georgia Gians"; } if (Ganador[6] == "Houston") { Ganador[6] = "Houston House"; }
        if (Ganador[6] == "Los Angeles") { Ganador[6] = "Los Angeles Lion"; } if (Ganador[6] == "Miami") { Ganador[6] = "Miami Marine"; }
        if (Ganador[6] == "Pittsburgh") { Ganador[6] = "Pittsburgh Pirahna "; } if (Ganador[6] == "Yankee") { Ganador[6] = "Yankee Yet"; } 
    }//fin del metodo nombreCompleto

    public void Winner(){                                                        //metodo para Anunciar el Ganador de esta Playoff
        Console.WriteLine("\n{0} {1}\n{2} {3} {4}\n", "El Gran ganador es:", Ganador[6], WinV, "-", WinH);
    }//fin del metodo Winner

    public void Mostrar(){                                                       //metodo para mostrar los metodos en Orden
        LosPlayoffs();        Console.ReadKey();
        Round1();        Console.ReadKey();
        Round2();        Console.ReadKey();
        Final();        
        NombreCompleto();
        Winner();
        Console.ReadKey();
        Console.WriteLine("FIN");
    }//fin del metodo Mostrar

}//fin de la clase Playoffs