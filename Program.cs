using System;
using System.Collections.Generic;

namespace Zork
{
     class Program
    {
        private static Room CurrentRoom
        {
            get
            {
                return Rooms[Location.Row, Location.Column];
            }
        }


        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to Zork!");
            InitializeRoomDescriptions();
            
            Room previousRoom = null;
            ZorkCommands command = ZorkCommands.UNKNOWN;

            if (previousRoom != CurrentRoom)
            {
                Console.WriteLine(CurrentRoom.Description);
                previousRoom = CurrentRoom;
            }

            string outputString;

            while (command != ZorkCommands.QUIT)
            {
                Console.Write("> ");
                command = ToCommand(Console.ReadLine().Trim());

                

                switch (command)
                {

                    case ZorkCommands.QUIT:
                        outputString = "Thanks you for playing!";
                        break;

                    case ZorkCommands.LOOK:
                        Console.WriteLine(CurrentRoom.Description);
                        break;

                    case ZorkCommands.NORTH:
                    case ZorkCommands.SOUTH:
                    case ZorkCommands.WEST:
                    case ZorkCommands.EAST:


                        if(Move(command) == false)
                        {
                            Console.WriteLine("The way is shut!");
                        } else
                        {
                            Console.WriteLine(CurrentRoom.Name);
                        }
                        break;

                    default:
                        outputString = "Unknown command.";
                        break;
                    
                }

                  

            }

           
        }

        private static ZorkCommands ToCommand(string commandString) => Enum.TryParse(commandString, true, out ZorkCommands result) ? result : ZorkCommands.UNKNOWN;

        private static bool Move(ZorkCommands commands)
        {
            Assert.IsTrue(IsDirection(commands), "Invalid direction.");

            bool isValidMove = true;
            switch (commands)
            {
                case ZorkCommands.NORTH when Location.Row < Rooms.GetLength(0) - 1:
                    Location.Row++;
                    break;

                case ZorkCommands.SOUTH when Location.Row > 0:
                    Location.Row--;
                    break;

                case ZorkCommands.EAST when Location.Column < Rooms.GetLength(1) - 1:
                    Location.Column++;
                    break;
                
                case ZorkCommands.WEST when Location.Column > 0:
                    Location.Column--;
                    break;

                default:
                    isValidMove = false;
                    break;
            }

            return isValidMove;
        }

        private static bool IsDirection(ZorkCommands commands) => Directions.Contains(commands);

        private static readonly Room[,] Rooms =
        {
            { new Room("Rocky Trail"), new Room("South of House"), new Room("Canyon View") },
            { new Room("Forest"), new Room("West of House"), new Room("Behind House") },
            { new Room("Dense Woods"), new Room("North of House"), new Room("Clearing") }
        };

        private static void InitializeRoomDescriptions()
        {
            var roomMap = new Dictionary<string, Room>();

            foreach(Room room in Rooms)
            {
                roomMap[room.Name] = room;
            }

            roomMap["Rocky Trail"].Description = "You are on a rock-strewn trail.";
            roomMap["South of House"].Description = "You are facing the south side of a white house.\n There is no door here, and all the windows are barred.";
            roomMap["Canyon View"].Description = "You are at the top of the Great Canyon on its south wall.";
            roomMap["Forest"].Description = "This is a forest, with trees in all directions around you.";
            roomMap["West of House"].Description = "This is an open field west of a white house, with a boarded front door.";
            roomMap["Behind House"].Description = "You are behind the white house.\n In one corner of theh ouse there is small window which is slightly ajar.";
            roomMap["Dense Woods"].Description = "This is a dimly lit forest, with large trees all around.\n To the east, there appears to be sunlight.";
            roomMap["North of House"].Description = "You are facing the north side of a white house.\n There is no door here, and all windows are barred.";
            roomMap["Clearing"].Description = "You are in a clearing, with a forest surronding you on the west and south.";

        }

        private static readonly List<ZorkCommands> Directions = new List<ZorkCommands>
        {
            ZorkCommands.NORTH,
            ZorkCommands.SOUTH,
            ZorkCommands.WEST,
            ZorkCommands.EAST,
        };

        private static (int Row, int Column) Location = (1, 1);

    }
}