using System;
using System.Collections.Generic;

class HAssetPiemers
{
    public static void Main()
    {
        // Izveidojam kopu ar nosaukumu "hs" un datu tipu "int" nu cipa HASset... nekā tuvāk c# nav
        HashSet<int> hs = new HashSet<int>();

        // Pieliekam elementus HashSet
        hs.Add(10);
        hs.Add(20);
        hs.Add(30);
        hs.Add(10);// Šis elements netiks pievienots, jo HashSet neļauj dublikātus
        hs.Remove(20);// Noņemam elementu 20 no HashSet

        // izvadām elementus no HashSet
        Console.WriteLine("Elementi kopā: ");
        foreach (int number in hs)
        {
            Console.WriteLine(number);
        }
        Console.WriteLine("ievadi skaitli, lai pārbaudītu, vai tas ir kopā: ");
        int input = Convert.ToInt32(Console.ReadLine());
        if (hs.Contains(input))// pārbaude vai skaitlis ir kopā
        {
            Console.WriteLine("Skaitlis " + input + " ir kopā.");
        }
        else// ja nav kopā, tad atgriež false un izpilda darbību
        {
            Console.WriteLine("Skaitlis " + input + " nav kopā.");
        }
        Console.WriteLine("ievadi skaitli ko pielikt kopā: ");
        int input2 = Convert.ToInt32(Console.ReadLine());
        if (hs.Add(input2))// ja izdodas veiksmīgi pievienot tad atgriež true un izpilda darbību
        {
            Console.WriteLine("Skaitlis " + input2 + " tika pievienots kopā.");
        }
        else// ja neizdodas pievienot, jo jau ir kopā, tad atgriež false un izpilda darbību
        {
            Console.WriteLine("Skaitlis " + input2 + " jau ir kopā, nevar pievienot.");
        }
        Console.WriteLine("Kuru kopas elementu izvadīt? ");
        int input3 = Convert.ToInt32(Console.ReadLine());
        if (hs.Contains(input3))// pārbaude vai skaitlis ir kopā
        {
            hs.Remove(input3);// ja ir kopā, tad noņemam elementu no kopas
        }
        else// ja nav kopā, tad atgriež false un izpilda darbību
        {
            Console.WriteLine("Skaitlis " + input3 + " nav kopā.");
        }
    }
}