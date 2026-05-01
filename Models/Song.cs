namespace Task5.Models
{
    public class Song
    {
        public int SerialNo { get; set; }

        public int Index { get; set; }   // IMPORTANT for seed-based generation

        public string Title { get; set; } = "";

        public string Artist { get; set; } = "";

        public string Album { get; set; } = "";

        public string Genre { get; set; } = "";

        public string Language { get; set; } = "";

        public double Likes { get; set; }

        public string? Review { get; set; }

        public long Seed { get; set; }    // unified seed (cover + audio + consistency)

        public string AudioId { get; set; } = "";

        public bool IsSingle { get; set; }

        public string CoverUrl { get; set; } = "";
    }
}