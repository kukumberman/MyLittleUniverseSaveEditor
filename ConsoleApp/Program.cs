using System;
using MyLittleUniverse;

namespace ConsoleApp
{
    class Program
    {
        static void Main(string[] args)
        {
            var game = new Game(
                @"C:\Users\User\AppData\LocalLow\SAYGAMES LTD\My Little Universe\Saves\Remote\1"
            );

            var resources = game.ReadJson<ResourceSave>("ResourcesSaveData.json");

            //Console.WriteLine(game.ReadRawJson("ResourcesSaveData.json"));
            //Console.WriteLine(game.JsonStringify(resources));

            resources.GetResource(ResourceType.Wood).Amount += 1_000_000;

            game.SaveJson(resources, "ResourcesSaveData.json");

            Console.ReadKey();
        }
    }
}
