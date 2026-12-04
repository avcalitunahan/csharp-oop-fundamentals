namespace Section_Classes
{
    public class Character
    {
        public string Name;
        public int Health;
        public List<string> Inventory;

        public Character()
        {
            Inventory = new List<string>();
            this.Health = 100;

        }
        public Character(string name)
          : this()
        {
            this.Name = name;
        }

        public Character(string name, int health)
          : this(name)
        {
            this.Health = health;
        }
    }

    

}