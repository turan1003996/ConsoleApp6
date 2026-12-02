using System.Text.Json;

namespace ConsoleApp6
{
    internal class Program
    {
        class Student
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Surname { get; set; }

            public Student(int id, string name, string surname)
            {
                Id = id;
                Name = name;
                Surname = surname;
            }

            public override string ToString()
            {
                return $"Id:{Id}\nName:{Name}\nSurname:{Surname}";
            }
        }

        class Country
        {
            public string name { get; set; }
            public string code { get; set; }
            public string capital { get; set; }
            public string region { get; set; }
            public long population { get; set; }
            public string currency { get; set; }

            public override string ToString()
            {
                return $"name:{name}\ncode:{code}\ncapital:{capital}\nregion:{region}\npopulation:{population}\ncurrency:{currency}\n";
            }
        }

        static void Main(string[] args)
        {
            string filePath = "countries.json";
            List<Country> list = new List<Country>();

            if (File.Exists(filePath))
            {
                var file = File.ReadAllText(filePath);
                list = JsonSerializer.Deserialize<List<Country>>(file) ?? new List<Country>();
            }
            else
            {
                Console.WriteLine("countries.json fayli tapilmadi, bos siyahı ile baslanilir.");
            }

            JsonSerializerOptions options = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            while (true)
            {
                Console.WriteLine("1. Olke add etmek");
                Console.WriteLine("2. Olke cedvelden cixartmaq ByName");
                Console.WriteLine("3. Olke update etmek ByName");
                Console.WriteLine("4. name gore axtaris");
                Console.WriteLine("5. butun olkeleri goster");
                Console.WriteLine("0. Cixis");
                Console.Write("Secim edin: ");

                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        Country newCountry = new Country();

                        Console.Write("Enter name: ");
                        newCountry.name = Console.ReadLine();

                        Console.Write("Enter code: ");
                        newCountry.code = Console.ReadLine();

                        Console.Write("Enter capital: ");
                        newCountry.capital = Console.ReadLine();

                        Console.Write("Enter region: ");
                        newCountry.region = Console.ReadLine();

                        Console.Write("Enter population: ");
                        long.TryParse(Console.ReadLine(), out long pop);
                        newCountry.population = pop;

                        Console.Write("Enter currency: ");
                        newCountry.currency = Console.ReadLine();

                        list.Add(newCountry);
                        File.WriteAllText(filePath, JsonSerializer.Serialize(list, options));
                        Console.WriteLine("Olke elave edildi.\n");
                        break;

                    case "2":
                        Console.Write("Silinecek olkenin adini daxil edin: ");
                        string removeName = Console.ReadLine();

                        int removedCount = list.RemoveAll(c =>
                            c.name != null &&
                            removeName != null &&
                            c.name.Equals(removeName, StringComparison.OrdinalIgnoreCase));

                        if (removedCount > 0)
                        {
                            File.WriteAllText(filePath, JsonSerializer.Serialize(list, options));
                            Console.WriteLine("Olke siyahidan cixarildi.\n");
                        }
                        else
                        {
                            Console.WriteLine("Bu adda olke tapilmadi.\n");
                        }
                        break;

                    case "3":
                        Console.Write("Yenilenecek olkenin adini daxil edin: ");
                        string updateName = Console.ReadLine();

                        Country countryToUpdate = list.Find(c =>
                            c.name != null &&
                            updateName != null &&
                            c.name.Equals(updateName, StringComparison.OrdinalIgnoreCase));

                        if (countryToUpdate != null)
                        {
                            Console.Write("Yeni code: ");
                            countryToUpdate.code = Console.ReadLine();

                            Console.Write("Yeni capital: ");
                            countryToUpdate.capital = Console.ReadLine();

                            Console.Write("Yeni region: ");
                            countryToUpdate.region = Console.ReadLine();

                            Console.Write("Yeni population: ");
                            if (long.TryParse(Console.ReadLine(), out long updatedPop))
                            {
                                countryToUpdate.population = updatedPop;
                            }

                            Console.Write("Yeni currency: ");
                            countryToUpdate.currency = Console.ReadLine();

                            File.WriteAllText(filePath, JsonSerializer.Serialize(list, options));
                            Console.WriteLine("Olke melumatlari yenilendi.\n");
                        }
                        else
                        {
                            Console.WriteLine("Bu adda olke tapilmadi.\n");
                        }
                        break;

                    case "4":
                        Console.Write("Axtarilan olke adini daxil edin: ");
                        string searchName = Console.ReadLine();
                        bool found = false;

                        foreach (var item in list)
                        {
                            if (item.name != null &&
                                !string.IsNullOrEmpty(searchName) &&
                                item.name.Contains(searchName, StringComparison.OrdinalIgnoreCase))
                            {
                                Console.WriteLine(item);
                                found = true;
                            }
                        }

                        if (!found)
                        {
                            Console.WriteLine("Uygun olke tapilmadi.\n");
                        }
                        break;

                    case "5":
                        if (list.Count == 0)
                        {
                            Console.WriteLine("Siyahida olke yoxdur.\n");
                        }
                        else
                        {
                            foreach (var item in list)
                            {
                                Console.WriteLine(item);
                            }
                        }
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Yanlis secim etdiniz.\n");
                        break;
                }
            }
        }
    }
}
