using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace yeniProje
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> todos = new List<string>();

            while (true)
            {
                Console.WriteLine("***** YAPILACAKLAR LİSTESİ *****");
                Console.WriteLine("1) GÖREV EKLE: ");
                Console.WriteLine("2) GÖREVLERİ LİSTELE: ");
                Console.WriteLine("0) ÇIKIŞ");
                Console.Write("SEÇİM: ");

                string secim = Console.ReadLine();

                if (secim == "1")
                {
                    Console.WriteLine("GÖREV YAZ: ");               
                    string gorev = Console.ReadLine();

                    if (!string.IsNullOrWhiteSpace(gorev))
                        todos.Add(gorev.Trim());
                }
                else if (secim == "2")
                {
                    Console.WriteLine("***** GÖREVLER *****");

                    if (todos.Count == 0)
                    {
                        Console.WriteLine("Henüz Görev Yok");
                    }
                    else
                    {
                        for (int i = 0; i < todos.Count; i++)
                        {
                            Console.WriteLine($"{i + 1}) {todos[i]}");
                        }
                    }
                }
                else if (secim == "0")
                {
                    break;
                }

                Console.WriteLine("Devam Etmek İçin Tıkla: ");

                Console.ReadLine();

            }

        }
    }
}
