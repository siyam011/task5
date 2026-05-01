
using Task5.Models;
using Task5.Services;

namespace Task5.Services
{
    public class SongService : ISongService
    {
        private static readonly string[] EnTitles =
  {
    "Midnight Dreams", "Lost in Silence", "Neon Skies", "Broken Rhythm",
    "Summer Echo", "City Lights", "Falling Stars", "Empty Roads",
    "Silent Waves", "Electric Heart", "Frozen Time", "Golden Hour",
    "Dark Paradise", "Blue Horizon", "Shadow Dance", "Endless Night",
    "Burning Soul", "Rainy Memories", "Digital Love", "Skyfall Motion",
    "Urban Pulse", "Lost Frequency", "Crystal Sound", "Moonlight Drive",
    "Fire in the Air", "Echo Valley", "Starlight Ride", "Broken Dreams",
    "Night Runner", "Future Echo", "Soft Lightning", "Dream Chaser",
    "Ocean Whisper", "High Voltage", "Lonely Beat", "Space Drift",
    "Winter Flame", "Neon Rain", "Silent Storm", "Golden Noise",
    "Deep Horizon", "Velocity Heart", "Shadow Light", "Crystal Night",
    "Electric Dreams", "Lost Paradise", "Midnight Echo", "Frozen Beat",
    "Skyline Motion", "Last Frequency"
};

        private static readonly string[] EnArtists =
    {
    "John Rivers", "The Night Walkers", "Echo Band", "Luna Sky",
    "Mike Storm", "Dream Project", "Silent Beats", "Neo Pulse",
    "Arctic Flame", "Sky Riders", "Urban Echo", "Dark Waves",
    "Golden Noise", "Future Souls", "Blue Motion", "Night Bloom",
    "Shadow Crew", "Electric Vibe", "Crystal Sky", "Lost Signal",
    "Nova Beats", "Deep Vision", "Starline Crew", "Broken Minds",
    "Cloud Nine", "Silent Horizon", "Fire Echo", "Dream Pulse",
    "Midnight Crew", "Neon Souls", "Alpha Sound", "Frozen Echo",
    "Wave Riders", "Digital Storm", "Soul Motion", "Echo Vision",
    "Night Pulse", "Sky Echo", "Urban Flame", "Lunar Drift",
    "Sound Theory", "Infinite Loop", "Black Horizon", "White Noise",
    "Skyline Band", "Voltage Crew", "Dream Signal", "Echo Rise",
    "Silent Project", "Storm Riders"
};

        private static readonly string[] DeTitles =
  {
    "Nacht Klang", "Stille Straße", "Mond Licht", "Verlorene Zeit",
    "Sommer Regen", "Stadt Schatten", "Ewige Reise", "Herz Echo",
    "Dunkle Nacht", "Goldene Stunde", "Kaltes Feuer", "Blauer Horizont",
    "Stiller Fluss", "Letzter Traum", "Neue Welt", "Alte Erinnerung",
    "Schatten Tanz", "Licht Spur", "Endlos Weg", "Regen Lied",
    "Stadt Licht", "Mond Reise", "Gefrorene Zeit", "Leise Stimme",
    "Nebel Klang", "Helle Nacht", "Sturm Herz", "Verlorene Seele",
    "Goldener Regen", "Ewiger Schatten", "Stille Bewegung", "Kalte Sonne",
    "Dunkler Himmel", "Glas Herz", "Zeit Echo", "Stadt Puls",
    "Nacht Fahrt", "Traum Klang", "Weite Reise", "Schatten Licht",
    "Leerer Raum", "Letzter Klang", "Mond Schatten", "Stille Welle",
    "Feuer Spur", "Kristall Nacht", "Verlorene Spur", "Neue Hoffnung",
    "Eis Herz", "Stadt Traum"
};

        private static readonly string[] DeArtists =
    {
    "Die Sterne", "Klang Gruppe", "Nova Band", "Berlin Echo",
    "Licht Musik", "Nord Wind", "Silber Ton", "Alpha Klang",
    "Stadt Klang", "Mond Crew", "Dunkel Projekt", "Eis Band",
    "Gold Licht", "Zeit Echo", "Schatten Crew", "Himmel Ton",
    "Nacht Reise", "Blitz Klang", "Seele Band", "Leise Gruppe",
    "Sturm Klang", "Regen Echo", "Glas Musik", "Kalte Seele",
    "Ewige Band", "Licht Reise", "Dunkel Licht", "Ton Projekt",
    "Nord Klang", "Stern Echo", "Stadt Projekt", "Feuer Klang",
    "Mond Licht", "Klang Reise", "Zeit Band", "Silber Echo",
    "Stille Crew", "Himmel Band", "Traum Klang", "Schatten Ton",
    "Eis Echo", "Goldene Gruppe", "Nacht Licht", "Stadt Sound",
    "Weite Klang", "Kristall Band", "Letzte Stimme", "Neue Klang",
    "Alte Band", "Echo Projekt"
};

        private static readonly string[] Genres =
  {
    "Pop", "Rock", "Jazz", "EDM", "Hip Hop", "Indie", "Soul",
    "R&B", "Classical", "Trap", "Techno", "House", "Funk",
    "Blues", "Metal", "Reggae", "Country", "Lo-fi", "Ambient",
    "Disco", "Synthwave", "K-Pop", "J-Pop", "Latin", "Afrobeat",
    "Drum & Bass", "Dubstep", "Punk", "Alternative", "Opera",
    "Folk", "Grunge", "Electro", "Chillout", "Deep House",
    "Hard Rock", "Progressive", "Instrumental", "Vocal Pop",
    "Acoustic", "Future Bass", "Garage", "Trance", "Minimal",
    "Experimental", "World Music", "Cinematic", "Soft Rock", "Neo Soul"
};

        // 🎵 MAIN GENERATION METHOD
        public List<Song> GenerateSongs(long seed, int page, int pageSize, string region, double avgLikes)
        {
            var songs = new List<Song>();

            for (int i = 0; i < pageSize; i++)
            {
                int index = (page - 1) * pageSize + i + 1;

                var rng = CreateRandom(seed, page, index);

                songs.Add(new Song
                {
                    SerialNo = index,
                    Index = index,
                    Language = region,

                    Title = GenerateTitle(rng, region),
                    Artist = GenerateArtist(rng, region),
                    Album = rng.Next(0, 10) > 7 ? "Single" : GenerateAlbum(rng),
                    Genre = Genres[rng.Next(Genres.Length)],

                    Likes = GenerateLikes(rng, avgLikes),
                    Review = GenerateReview(rng),

                    Seed = seed,
                    AudioId = $"AUD-{seed}-{index}",

                    CoverUrl = GenerateCoverUrl(seed, index)
                });
            }

            return songs;
        }

        // 🔐 deterministic random generator
        private Random CreateRandom(long seed, int page, int index)
        {
            unchecked
            {
                int hash = (int)(seed * 31 + page * 131 + index * 17);
                return new Random(hash);
            }
        }

        private string GenerateTitle(Random rng, string region)
        {
            return region == "de"
                ? DeTitles[rng.Next(DeTitles.Length)]
                : EnTitles[rng.Next(EnTitles.Length)];
        }

        private string GenerateArtist(Random rng, string region)
        {
            return region == "de"
                ? DeArtists[rng.Next(DeArtists.Length)]
                : EnArtists[rng.Next(EnArtists.Length)];
        }

        private string GenerateAlbum(Random rng)
        {
            return "Album " + rng.Next(1, 50);
        }

        //probabilistic likes system
        private int GenerateLikes(Random rng, double avgLikes)
        {
            if (avgLikes <= 0) return 0;
            if (avgLikes >= 10) return 10;

            int baseLikes = (int)avgLikes;
            double fraction = avgLikes - baseLikes;

            return rng.NextDouble() < fraction ? baseLikes + 1 : baseLikes;
        }

        private string GenerateReview(Random rng)
        {
            string[] reviews =
            {
                "Amazing sound quality!",
                "Very emotional and deep.",
                "Nice rhythm and melody.",
                "Could listen all day.",
                "Super catchy tune!"
            };

            return reviews[rng.Next(reviews.Length)];
        }

        // 🖼️ cover image generator
        private string GenerateCoverUrl(long seed, int index)
        {
            int imgId = (int)((seed + index * 7) % 1000);
            return $"https://picsum.photos/seed/{imgId}/400/400";
        }
    }
}
