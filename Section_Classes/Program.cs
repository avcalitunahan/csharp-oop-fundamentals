namespace Section_Classes
{
    class Program
    {
        static void Main(string[] args)
        {
            Character npc = new Character();
            Character warrior = new Character("Warrior");
            Character boss = new Character("Boss", 250);
            boss.Inventory.Add("Sword");

            Console.WriteLine($"Name: {npc.Name}, Health: {npc.Health}");
            Console.WriteLine($"Name: {warrior.Name}, Health: {warrior.Health}");
            Console.WriteLine($"Name: {boss.Name}, Health: {boss.Health}, Inventory: {string.Join(",", boss.Inventory)}");
            


          

        }
    }
}

