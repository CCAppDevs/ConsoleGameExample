using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameExample
{
    public class Room
    {
        private Enemy? EnemyRef { get; set; }

        public Room(Enemy enemy)
        {
            EnemyRef = enemy;
        }

        public Room()
        {
            EnemyRef = null;
        }

        public void GetRoomText()
        {
            Console.WriteLine("You have entered a room");
            if (EnemyRef != null)
            {
                Console.WriteLine($"You encounter a {EnemyRef.Name}");
            }
        }
    }
}
