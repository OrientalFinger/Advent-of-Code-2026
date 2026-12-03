using System.Runtime.InteropServices;

namespace AdventOfCode
{
    class Program
    {
        static void Main()
        {
            //Day2P1(); // Works
            //Day2P2(); // Does not Work
            Day3P1(); // Works
        }

        static void Day2P1()
        {
            char[] colours = new char[7];
            colours = ['r', 'o', 'y', 'g', 'b', 'v'];
            string command =
                "vgrgbgrrbgrobgbrvrgrbrooggrggggoggrorrgvvgrrovgvgbgbrgvbrgoroggrrrrorrrogbrogogrggbrrrovggbrrvrogvrgbboogrbbvvoorvggrbbooorbbovroobrorrgogbgggggorbogbbrbrooogbrvgvoogovvobborgvgvgovrgbvobgogrvroorbgrbgrroogorvggrogvrrvoogooggobobrrgborgvrogbgbvvrvgvoobrborrbgrbrbgvvgogoovbooororovgrrgrgbbgggroovoorrrrorvbrbrrobrggrrrbgogogggvvgrvbbrooggbbbobrroggggorovbbrgrovggogogogrbgvgbgobvrbbobgogvorvbbogorobvvovrorvororgbogorggvgborrrrrvoggoogogrvogorrggrrgbvbobgovrrbrrrbrgorbrvogovvgrgvbrbvbbbbrvoobogrbrogbgroborbrrobrgoorbrovorvobgbggbbgoborggorgorovrbobgbggogoogrborrorvrggbggobbbrbgrrggbggrrggvrbvrroovvgrrbbrrororgbbgobvogoorogvgogvgrorrogrgbrgroggovborgbrobbgogvvvbrgrrgbbrvrorrvvbrvorgbbbooroobbbooorvrgvgbggogggorgrrgrbgbbooobgbrrgrbrbbobvbobrgvroooovorvgggbgobbbbbbgorrrvvrrggvbggobroggoggrrogvoogorrgrgrbggbbggbrrobbrrbrggogorvgggvrgoggbrooggovorggoorvrgooovbggorvggrbrorbbrvoovogobgobgvbgbggrrgorrrorvogbrobogggrrgorgbrooorgrvrgrggobggrgrrbggobrrvrgbrbobbvorrbboobbrgvoogrrrrgoorgbobvbvgbrvggvoorvggvorgggvrrbgbroborgrgggoooobborggorvbgvrrvbgobogbogogrrgoggvbogrbvgvg";
            int pointer = 0;
            int distance = 0;
            foreach(char character in command)
            {
                bool match = false;
                while (!match)
                {
                    distance = distance + 1;
                    pointer = (pointer + 1) % 6;
                    if (colours[pointer] == character)
                    {
                        match = true;
                    }
                }
            }
            Console.WriteLine(distance);
        }

        static void Day2P2()
        {
            char[] colours = new char[7];
            colours = ['r', 'o', 'y', 'g', 'b', 'v'];
            string command =
                "vgrgbgrrbgrobgbrvrgrbrooggrggggoggrorrgvvgrrovgvgbgbrgvbrgoroggrrrrorrrogbrogogrggbrrrovggbrrvrogvrgbboogrbbvvoorvggrbbooorbbovroobrorrgogbgggggorbogbbrbrooogbrvgvoogovvobborgvgvgovrgbvobgogrvroorbgrbgrroogorvggrogvrrvoogooggobobrrgborgvrogbgbvvrvgvoobrborrbgrbrbgvvgogoovbooororovgrrgrgbbgggroovoorrrrorvbrbrrobrggrrrbgogogggvvgrvbbrooggbbbobrroggggorovbbrgrovggogogogrbgvgbgobvrbbobgogvorvbbogorobvvovrorvororgbogorggvgborrrrrvoggoogogrvogorrggrrgbvbobgovrrbrrrbrgorbrvogovvgrgvbrbvbbbbrvoobogrbrogbgroborbrrobrgoorbrovorvobgbggbbgoborggorgorovrbobgbggogoogrborrorvrggbggobbbrbgrrggbggrrggvrbvrroovvgrrbbrrororgbbgobvogoorogvgogvgrorrogrgbrgroggovborgbrobbgogvvvbrgrrgbbrvrorrvvbrvorgbbbooroobbbooorvrgvgbggogggorgrrgrbgbbooobgbrrgrbrbbobvbobrgvroooovorvgggbgobbbbbbgorrrvvrrggvbggobroggoggrrogvoogorrgrgrbggbbggbrrobbrrbrggogorvgggvrgoggbrooggovorggoorvrgooovbggorvggrbrorbbrvoovogobgobgvbgbggrrgorrrorvogbrobogggrrgorgbrooorgrvrgrggobggrgrrbggobrrvrgbrbobbvorrbboobbrgvoogrrrrgoorgbobvbvgbrvggvoorvggvorgggvrrbgbroborgrgggoooobborggorvbgvrrvbgobogbogogrrgoggvbogrbvgvg";
            int pointer = 0;
            int distance = 0;
            Dictionary<char, int> timesAppears = new Dictionary<char, int>();
            foreach(char character in command)
            {
                if(timesAppears.ContainsKey(character))
                {
                    timesAppears[character]++;
                    continue;
                }
                timesAppears.Add(character, 1);
            }
            bool done = false;
            pointer = 0;
            while (true)
            {
                if (timesAppears.Count == 0)
                {
                    break;
                }
                if (timesAppears.ContainsKey(colours[pointer]))
                {
                    distance = distance + (timesAppears[colours[pointer]]-1)*6;
                    timesAppears.Remove(colours[pointer]);
                }

                if (timesAppears.ContainsKey(colours[(pointer + 5)%6]))
                {
                    Console.WriteLine("Adding 5");
                    distance = distance + 5;
                    pointer = (pointer + 5)%6;
                }
                else
                {
                    if (timesAppears.Count == 0)
                    {
                        break;
                    }
                    Console.WriteLine("Adding 4");
                    distance = distance + 4;
                    pointer = (pointer + 4) % 6;
                }
                Console.WriteLine(pointer);
            }
            Console.WriteLine(distance);
        }

        static void Day3P1()
        {
            StreamReader reader = new StreamReader("/home/orientalfinger/Documents/inputD3P1.txt");
            int x = -1;
            int y = -1;
            List<Tuple<int, int>> CoordsList = new List<Tuple<int, int>>();
            while (!reader.EndOfStream)
            {
                y = y + 1;
                string Line = reader.ReadLine();
                Console.WriteLine(Line);
                foreach (char character in Line)
                {
                    //Console.WriteLine(Line);
                    x = x + 1;
                    if (character == '#')
                    {
                        Tuple<int, int> tuple = new Tuple<int, int>(x, y);
                        CoordsList.Add(tuple);
                    }
                }
                x = -1;
            }
            int squares = 0;
            foreach (Tuple<int, int> tuple in CoordsList) // Is always top left
            {
                bool found = false;
                x = tuple.Item1;
                y = tuple.Item2;
                x = x + 1;
                y = y + 1;
                while(x<141)
                {
                    foreach (Tuple<int, int> tuple2 in CoordsList)
                    {
                        //Console.WriteLine($"Checking {tuple}, {tuple2}. X = {x}, Y = {y}");
                        if (tuple.Equals(tuple2))
                        {
                            continue;
                        }
                        if (tuple2.Item1 == x && tuple2.Item2 == y) // Bottom Right
                        {
                            foreach (Tuple<int, int> tuple3 in CoordsList)
                            {
                                //Console.WriteLine($"Checking {tuple}, {tuple2}, {tuple3}. X: {x}, Y: {y} ");
                                if (tuple.Equals(tuple3))
                                {
                                    continue;
                                }
                                if (tuple3.Item1 == tuple.Item1 && tuple3.Item2 == y) //Bottom Left
                                {
                                    foreach (Tuple<int, int> tuple4 in CoordsList)
                                    {
                                        //Console.WriteLine($"Checking {tuple}, {tuple2}, {tuple3}, {tuple4}");
                                        if (tuple.Equals(tuple4))
                                        {
                                            continue;
                                        }

                                        if (tuple4.Item1 == x && tuple4.Item2 == tuple.Item2)
                                        {
                                            squares++;
                                            Console.WriteLine(squares);
                                        }
                                    }
                                }
                            }
                        }
                    }
                    x = x + 1;
                    y = y + 1;
                }
            }
            Console.WriteLine(squares);
        }
    }
}
