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
    }
}
