namespace MovieManager.Models
{
    public class Character
    {
        public int ID { get; set; }

        public int MovieID { get; set; }

        public Movie? Movie { get; set; }

        public int ActorID { get; set; }

        public Actor? Actor { get; set; }

        public string CharacterName { get; set; }

        public decimal Pay { get; set; }

        public int Screentime { get; set; }
    }
}