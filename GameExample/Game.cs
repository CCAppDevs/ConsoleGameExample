using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameExample
{
    public class Game
    {
        private Player PlayerRef { get; set; }
        private List<Room> RoomList { get; set; }

        private bool IsPlaying { get; set; }

        public Game(Player player)
        {
            PlayerRef = player;
            RoomList = new List<Room>();
            IsPlaying = true;
        }

        public void AddRoom(Room room)
        {
            RoomList.Add(room);
        }

        public void StartGame()
        {
            Console.WriteLine("Starting game");
            // start game loop

            while (IsPlaying)
            {
                RoomList[0].GetRoomText();
                Console.ReadLine();
                RoomList.Remove(RoomList[0]);
            }
        }
    }
}
