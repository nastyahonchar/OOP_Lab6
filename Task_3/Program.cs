using System;

public class InvalidSongException : Exception
{
    public InvalidSongException(string message = "Invalid song.") : base(message) { }
}

public class InvalidArtistNameException : InvalidSongException
{
    public InvalidArtistNameException() : base("Artist name should be between 3 and 20 symbols.") { }
}

public class InvalidSongNameException : InvalidSongException
{
    public InvalidSongNameException() : base("Song name should be between 3 and 30 symbols.") { }
}

public class InvalidSongLengthException : InvalidSongException
{
    public InvalidSongLengthException(string message = "Invalid song length.") : base(message) { }
}

public class InvalidSongMinutesException : InvalidSongLengthException
{
    public InvalidSongMinutesException() : base("Song minutes should be between 0 and 14.") { }
}

public class InvalidSongSecondsException : InvalidSongLengthException
{
    public InvalidSongSecondsException() : base("Song seconds should be between 0 and 59.") { }
}

class Song
{
    private string artistName;
    private string songName;
    private int minutes;
    private int seconds;

    public Song(string artistName, string songName, string length)
    {
        this.ArtistName = artistName;
        this.SongName = songName;

        ParseAndValidateLength(length);
    }

    public string ArtistName
    {
        get
        {
            return this.artistName;
        }
        set
        {
            if (value.Length < 3 || value.Length > 20)
                throw new InvalidArtistNameException();
            this.artistName = value;
        }
    }

    public string SongName
    {
        get
        {
            return this.songName;
        }
        set
        {
            if (value.Length < 3 || value.Length > 30)
                throw new InvalidSongNameException();
            this.songName = value;
        }
    }

    private void ParseAndValidateLength(string length)
    {
        string[] info = length.Split(':');
        if (info.Length != 2)
            throw new InvalidSongLengthException();

        int mins = int.Parse(info[0].Trim());
        int secs = int.Parse(info[1].Trim());

        if (mins < 0 || mins > 14)
            throw new InvalidSongMinutesException();

        if (secs < 0 || secs > 59)
            throw new InvalidSongSecondsException();

        minutes = mins;
        seconds = secs;
    }

    public int GetTotalSeconds() {
        return minutes * 60 + seconds;
    }
}

public class Program
{
    public static void Main()
    {
        int n = int.Parse(Console.ReadLine());
        List<Song> playlist = new List<Song>();
        int totalSeconds = 0;

        for (int i = 0; i < n; i++)
        {
            string line = Console.ReadLine();
            try
            {
                if (string.IsNullOrWhiteSpace(line))
                    throw new InvalidSongException();

                string[] info = line.Split(';');
                if (info.Length != 3)
                    throw new InvalidSongException();

                string artist = info[0].Trim();
                string name = info[1].Trim();
                string length = info[2].Trim();

                Song song = new Song(artist, name, length);
                playlist.Add(song);
                totalSeconds += song.GetTotalSeconds();
                Console.WriteLine("Song added.");
            }
            catch (InvalidSongException e)
            {
                Console.WriteLine(e.Message);
            }
        }

        int hours = totalSeconds / 3600;
        int minutes = (totalSeconds % 3600) / 60;
        int seconds = totalSeconds % 60;

        Console.WriteLine($"Songs added: {playlist.Count}");
        Console.WriteLine($"Playlist length: {hours}h {minutes}m {seconds}s");
    }
}