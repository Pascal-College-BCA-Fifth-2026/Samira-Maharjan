using System;
using System.Collections.Generic;
public class Collection
{
    public string[] GetAnimals()
    {
        return new string[]
        {
            "Dog",
            "Cat",
            "Elephant"
        };
    }

    public List<string> FetchSongs()
    {
        return new List<string>()
        {
            "Counting Stars - Alternative Rock",
            "Thunder - Rock",
            "Shape of You - Pop"
        };
    }

    public List<string> FetchSongs(bool includeArtist)
    {
        return new List<string>()
        {
            "Counting Stars - Alternative Rock - OneRepublic",
            "Thunder - Rock - Imagine Dragons",
            "Shape of You - Pop - Ed Sheeran"
        };
    }
}