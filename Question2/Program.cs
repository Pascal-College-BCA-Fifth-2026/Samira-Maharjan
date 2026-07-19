class Program
{
    static void Main()
    {
        Collection obj = new Collection();

        // Call GetAnimals()
         Console.WriteLine("Animals:");
        string[] animals = obj.GetAnimals();

        foreach (string animal in animals)
        {
            Console.WriteLine(animal);
        }


//Call FetchSongs()
        Console.WriteLine("\nSongs:");
        foreach (string song in obj.FetchSongs())
        {
            Console.WriteLine(song);
        }

        //Call overloaded FetchSongs() method with includeArtist parameter

        Console.WriteLine("\nSongs with Artist:");
        foreach (string song in obj.FetchSongs(true))
        {
            Console.WriteLine(song);
        }
    }
}
    