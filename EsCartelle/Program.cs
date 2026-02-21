using System;

class Program
{
    static void Main()
    {
        Console.Write("Inserisci il percorso della cartella: ");
        string path = Console.ReadLine();

        if (!Directory.Exists(path))
        {
            Console.WriteLine("La cartella non esiste.");
            return;
        }

        long size = CalcolaDimensioneCartella(path);

        Console.WriteLine($"\nDimensione totale: {FormatBytes(size)}\n");

        Console.WriteLine("Sottocartelle:");
        StampaDimensioniSottocartelle(path, 0);
    }

    // Calcola la dimensione di una cartella (file + sottocartelle)
    static long CalcolaDimensioneCartella(string path)
    {
        long totalSize = 0;

        try
        {
            // Somma i file della cartella
            string[] files = Directory.GetFiles(path);
            foreach (string file in files)
            {
                FileInfo info = new FileInfo(file);
                totalSize += info.Length;
            }

            // Somma le sottocartelle
            string[] directories = Directory.GetDirectories(path);
            foreach (string dir in directories)
            {
                totalSize += CalcolaDimensioneCartella(dir);
            }
        }
        catch { }

        return totalSize;
    }

    // metodo per stampare la dimensione di ogni sottocartella
    static void StampaDimensioniSottocartelle(string path, int livello)
    {
        string[] directories = Directory.GetDirectories(path);

        foreach (string dir in directories)
        {
            long size = CalcolaDimensioneCartella(dir);

            for (int i = 0; i < livello; i++)
                Console.Write(" ");

            Console.WriteLine($"{Path.GetFileName(dir)} → {FormatBytes(size)}");

            // Ricorsione per le sottocartelle
            StampaDimensioniSottocartelle(dir, livello + 1);
        }
    }

    // Converte i byte in formato leggibile
    static string FormatBytes(long bytes)
    {
        double kb = bytes / 1024.0;
        double mb = kb / 1024.0;
        double gb = mb / 1024.0;

        if (gb >= 1)
            return $"{gb:F2} GB";
        else if (mb >= 1)
            return $"{mb:F2} MB";
        else if (kb >= 1)
            return $"{kb:F2} KB";
        else
            return $"{bytes} B";
    }
}
