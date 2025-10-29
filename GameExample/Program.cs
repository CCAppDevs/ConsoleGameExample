namespace GameExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Player player = new Player();
            Enemy enemy = new Enemy();
            Enemy enemy1 = new Enemy();
            Enemy enemy2 = new Enemy();
            Enemy boss = new Enemy();

            Room entrance = new Room();
            Room room1 = new Room(enemy);
            Room room2 = new Room(enemy1);
            Room room3 = new Room(enemy2);
            Room bossRoom = new Room(boss);

            Game myGame = new Game(player);
            myGame.AddRoom(entrance);
            myGame.AddRoom(room1);
            myGame.AddRoom(room2);
            myGame.AddRoom(room3);
            myGame.AddRoom(bossRoom);

            myGame.StartGame();
        }
    }
}
