//Primera LIGA
Console.WriteLine("BIENVENIDO\n");

Liga1 myliga1 = new Liga1();
myliga1.Mostrar();
//myliga1.MostrarResultados();
Console.ReadKey();

//crear una clase para organizar los team
Organizar liga1org = new Organizar();

//asignando las victorias  
liga1org.win[0] = myliga1.A; liga1org.win[1] = myliga1.B; liga1org.win[2] = myliga1.C; liga1org.win[3] = myliga1.D;
liga1org.win[4] = myliga1.E; liga1org.win[5] = myliga1.F; liga1org.win[6] = myliga1.M; liga1org.win[7] = myliga1.P;
liga1org.win[8] = myliga1.G; liga1org.win[9] = myliga1.H; liga1org.win[10] = myliga1.L; liga1org.win[11] = myliga1.Y;

//asignando las carreras 
liga1org.care[0] = myliga1.CA; liga1org.care[1] = myliga1.CB; liga1org.care[2] = myliga1.CC; liga1org.care[3] = myliga1.CD;     
liga1org.care[4] = myliga1.CE; liga1org.care[5] = myliga1.CF; liga1org.care[6] = myliga1.CM; liga1org.care[7] = myliga1.CP;
liga1org.care[8] = myliga1.CG; liga1org.care[9] = myliga1.CH; liga1org.care[10] = myliga1.CL; liga1org.care[11] = myliga1.CY;

//AQUI MUESTRA LA ORGANIZACION DE DATOS
liga1org.Ordenar();
liga1org.Mostrar();
Console.ReadKey();

//AQUI MUESTRA LOS CLASIFICADOS
liga1org.Nombrar();
liga1org.Clasificado();
Console.ReadKey();

//crear una clase para losPlayoffs
Playoffs losPlayoffs = new Playoffs();

//asignando los Clasificados 
for (int cont = 0; cont <= 7; cont++) { losPlayoffs.Clasificados[cont] = liga1org.equipo[cont]; }

//AQUI MUESTRA LOS Playoffs
losPlayoffs.Mostrar();
Console.ReadKey();