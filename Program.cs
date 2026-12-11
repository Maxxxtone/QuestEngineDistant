using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuestEngineDistant
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] roomNames = { "А", "Б", "В" };
            string[] roomsDescriptions = { "О1", "О2", "О3" };
            // top, right, bottom, left
            int[,] exits = new int[,]
            {
                { -1, -1, -1, 1 },
                { -1, 0, -1, 2 },
                { -1, 1, -1, -1 }
            };
            int currentRoomIndex = 0;
            string playerCommand;
            do
            {
                Console.WriteLine(roomNames[currentRoomIndex]);
                Console.WriteLine(roomsDescriptions[currentRoomIndex]);
                // TODO: карта или выходы
                Console.Write("Выберите действие: ");
                playerCommand = Console.ReadLine();
                if (playerCommand.ToLower() == "уйти")
                {
                    Console.WriteLine("Куда?");
                    string[] exitsData = new string[4];
                    for (int i = 0; i < exits.GetLength(1); i++)
                    {
                        exitsData[i] = String.Empty;
                        int exitState = exits[currentRoomIndex, i];
                        if (exitState != -1)
                        {
                            exitsData[i] = $"{exitState};{roomNames[exitState]}";
                            Console.WriteLine(roomNames[exitState]);
                        }
                    }
                    bool isRoomFound = false;
                    do
                    {
                        // ввод комнаты, куда хотим пойти
                        playerCommand = Console.ReadLine();
                        for (int i = 0; i < exitsData.Length; i++)
                        {
                            if (string.IsNullOrEmpty(exitsData[i]))
                                continue;
                            var parsedData = exitsData[i].Split(';');
                            if (parsedData[1].ToLower() == playerCommand)
                            {
                                currentRoomIndex = int.Parse(parsedData[0]);
                                isRoomFound = true;
                                break;
                            }
                        }
                    } while (!isRoomFound);
                }
            } while (playerCommand.ToLower() != "выход");
        }
    }
}
