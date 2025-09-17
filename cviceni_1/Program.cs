namespace cviceni_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int a = 5;
            int b = 2;


            double vysledek = Math.Pow(a, b);

            Console.WriteLine("Aplikace pro mocneni");
            // ^ - levý alt + num94
            // {} - alt gr + b / n
            // [] - alt gr + f / g
            Console.WriteLine($"Mocnina {a} na {b} = {vysledek}");

            string jmeno = "Honza";
            Console.WriteLine(jmeno);

            var list = new List<string>() { "Pepa", "Karel", "Mirek", "Krystof" };

            Console.WriteLine($"Seznam jmen: {string.Join(", ", list)}");
            Console.WriteLine($"Jmeno na pozici 1 = {list[0]}");
            Console.WriteLine($"Jmeno na pozici 2 = {list[1]}");

            list.Add("Jirka");

            string jmena = $"Seznam jmen: {string.Join(", ", list)}";

            Console.WriteLine(jmena);

            list.RemoveAt(0);
            jmena = $"Seznam jmen: {string.Join(", ", list)}";
            Console.WriteLine(jmena);

            list.Remove("Karel");
            jmena = $"Seznam jmen: {string.Join(", ", list)}";
            Console.WriteLine(jmena);

            var s1 = new Student("Jan", "Novak", 20);
            var s2 = new Student("Petr", "Svoboda", 22);
            var s3 = new Student("Eva", "Kralova", 19); 
            var s4 = new Student("Anna", "Bila", 21);

            Console.WriteLine(s1.jmeno);
            Console.WriteLine(s2.jmeno);
            Console.WriteLine(s1.prijmeni);


            var listStud = new List<Student>() {};
            listStud.Add(s1);
            listStud.Add(s2);
            listStud.Add(s3);
            listStud.Add(s4);

            foreach (var student in listStud)
            {
                Console.WriteLine($"Student: {student.jmeno} {student.prijmeni}, vek: {student.vek}");
            }

            var SeznamStudentu = new List<Student>();
            {
                new Student("Jan", "Lukav", 20);
                new Student("Marek", "Svoboda", 22);
                new Student("Martina", "Kralova", 19);
                new Student("Anna", "Cera", 21);
                new Student("Petr", "Bily", 23);
                new Student("Michal", "Kovar", 24);

            Console.WriteLine($"Pocet studentu: {SeznamStudentu.Count}");
                

            }
            ;

        }
    }

    public class Student
    {
        public Student() { }

        public string jmeno;
        public string prijmeni;
        public int vek;

        public Student(string jmeno, string prijmeni, int vek)
        {
            this.jmeno = jmeno;
            this.prijmeni = prijmeni;
            this.vek = vek;
        }

        public string Popis ()
        {
            return $"Student: {jmeno} {prijmeni}, vek: {vek}";
        }

        public string JinyZapisPopis() => $"Student: {jmeno} {prijmeni}, vek: {vek}";
    }
}

