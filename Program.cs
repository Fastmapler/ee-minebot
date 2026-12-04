using System; //Initilize very important whatever they are called.
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Threading;
using PlayerIOClient;

namespace EEDigbotTwo
{

    /*
     *REFRENCE LIST 
     * var item = userstats.FirstOrDefault(o => o.userid == m.GetInt(0)); - Gets the players stat via ID.
     * tonextlevel += Convert.ToInt32(Math.Floor(tonextlevel * (Math.Pow(1.1, currentlevel)))); formula for leveling up
     */

    public class plyrstat //Initilize the player stat DataType.
    {
        public int userid { get; set; }
        public string name { get; set; }
        public int gold { get; set; }
        public int dirt { get; set; }
        public int mission { get; set; }
        public bool cannotusetutorial { get; set; }
        public int picklvl { get; set; }
        public int picklife { get; set; }
        public bool canupgradepick { get; set; }
        public bool posioningwarning { get; set; }
        public int damagemod { get; set; }
        public int oremod { get; set; }
        public int radlvl { get; set; }
        public int radlife { get; set; }
        public int radpoison { get; set; }
        public DateTime latestradeath { get; set; }
        public bool canupgraderadsuit { get; set; }
        public int[] oreInvent = new int[18];
        public bool[] seenOre = new bool[18];
        public int x { get; set; }
        public int y { get; set; }
        public int[] sellData = new int[2];
        public int[] buyData = new int[2];
        public int[] smeltData = new int[2];
        public int[] itemsellData = new int[2];
        public List<itemdata> itemInvent = new List<itemdata>();
    }

    public class oredata
    {
        public int brickid { get; set; }
        public string name { get; set; }
        public int maxHP { get; set; }
        public int tier { get; set; }
        public int oreid { get; set; }
        public int sellprice { get; set; }
        public int radpoion { get; set; }
    }

    public class emptyore
    {
        public int brickid { get; set; }
        public string name { get; set; }
        public int maxHP { get; set; }
        public int tier { get; set; }
        public int oreid { get; set; }
    }

    public class oreownerdata
    {
        public int blockid { get; set; }
        public int userid { get; set; }
        public int position { get; set; }
        public DateTime time { get; set; }
    }

    public class itemdata
    {
        public int itemtype { get; set; }
        public int itemid { get; set; }
        public string name { get; set; }
        public string orever { get; set; }
        public int sellprice { get; set; }
        public int usesleft { get; set; }
        public int damagemod { get; set; }
        public int oremod { get; set; }
        public bool supermine { get; set; }
        public int[,] smeltRecipe { get; set; }

    }
    class Program
    {

        #region Variables
        public static Connection conn; //Initilize our server variables.
        public static Client client;

        public static bool isConnected;

        public static List<plyrstat> userstats = new List<plyrstat>();
        public static uint[, ,] roomData = new uint[2, 200, 400];
        public static int[,] blockHpData = new int[200, 400];
        public static List<oredata> oreDef = new List<oredata>();
        public static List<itemdata> itemDef = new List<itemdata>();
        public static List<string> EMPTY_STR_LIST = new List<string>();
        public static List<Thread> threads = new List<Thread>();
        public static emptyore voidore = new emptyore();

        public static oredata oreleft = new oredata();
        public static oredata oreright = new oredata();
        public static oredata oreup = new oredata();
        public static oredata oredown = new oredata();

        public static Dictionary<string, int> recipeData = new Dictionary<string, int>();
        public static Dictionary<int, DateTime> justmine = new Dictionary<int, DateTime>(); //For reducing mining speed
        public static Dictionary<int, DateTime> justshop = new Dictionary<int, DateTime>();
        public static Dictionary<int, DateTime> minecheck = new Dictionary<int, DateTime>();
        public static Dictionary<int, DateTime> shopcheck = new Dictionary<int, DateTime>();
        //public static Dictionary<int, DateTime>[,] oreownercheck = new Dictionary<int, DateTime>[200, 400];
        public static List<oreownerdata> oreownercheck = new List<oreownerdata>();
        public static List<int> removal = new List<int>();
        public static List<int> removalshop = new List<int>();

        public static Timer digtimer = new Timer(digtimer_tick, null, 0, 20);
        public static Timer shoptimer = new Timer(shoptimer_tick, null, 0, 100);
        public static Timer multipliertimer = new Timer(multipliertimer_tick, null, 0, 1000);
        public static Timer oreownertimer = new Timer(oreowner_tick, null, 0, 1000);
        public static Timer poisontimer = new Timer(poisontimer_tick, null, 0, 5000);
        public static Timer autosavetimer = new Timer(autosave_tick, null, 0, (60000 * 5));

        public static int oreMultiplier = 1;
        public static int oreMultiTime = 0;

        public static int[] blocksGenerated = new int[3]; //[0] is generated since last collaspe, and [1] is since bot was turned on.

        public static int[] genStats = new int[19];

        public static List<string> whitelist = new List<string>();

        public static Random RNG = new Random();
        #endregion

        static void Main(string[] args) //Start here, I guess
        {
            Console.Title = "Digbot";
            Console.WriteLine(DateTime.Now.ToString() + " [INFO] Initalizing...");

            blocksGenerated[2] = 50000;

            #region addBrickData
            oreDef.Add(new oredata { brickid = 34, name = "grass", maxHP = 1, tier = 1, oreid = -1 });
            oreDef.Add(new oredata { brickid = 35, name = "grass", maxHP = 1, tier = 1, oreid = -1 });
            oreDef.Add(new oredata { brickid = 36, name = "grass", maxHP = 1, tier = 1, oreid = -1 });

            oreDef.Add(new oredata { brickid = 16, name = "dirt", maxHP = 5, tier = 1, oreid = -1 });
            oreDef.Add(new oredata { brickid = 20, name = "densedirt", maxHP = 25, tier = 5, oreid = -1 });
            oreDef.Add(new oredata { brickid = 1022, name = "rock", maxHP = 125, tier = 14, oreid = -1 });
            oreDef.Add(new oredata { brickid = 18, name = "understone", maxHP = 250, tier = 25, oreid = -1 });
            oreDef.Add(new oredata { brickid = 1023, name = "bluedepths", maxHP = 360, tier = 35, oreid = -1 });
            oreDef.Add(new oredata { brickid = 17, name = "core", maxHP = 490, tier = 42, oreid = -1 });
            oreDef.Add(new oredata { brickid = 19, name = "deepcore", maxHP = 960, tier = 47, oreid = -1 });
            oreDef.Add(new oredata { brickid = 1090, name = "wowzers!", maxHP = 9001, tier = 50, oreid = -1, radpoion = 137 });

            oreDef.Add(new oredata { brickid = 30, name = "copper", maxHP = 30, tier = 1, oreid = 0, sellprice = 110 });
            oreDef.Add(new oredata { brickid = 1029, name = "iron", maxHP = 90, tier = 2, oreid = 1, sellprice = 300 });
            oreDef.Add(new oredata { brickid = 29, name = "silver", maxHP = 270, tier = 8, oreid = 2, sellprice = 740 });
            oreDef.Add(new oredata { brickid = 31, name = "gold", maxHP = 540, tier = 16, oreid = 3, sellprice = 1400 });
            oreDef.Add(new oredata { brickid = 87, name = "platinum", maxHP = 1080, tier = 25, oreid = 4, sellprice = 2100 });
            oreDef.Add(new oredata { brickid = 1019, name = "bluesteel", maxHP = 1750, tier = 35, oreid = 5, sellprice = 4000 });

            oreDef.Add(new oredata { brickid = 53, name = "amethyst", maxHP = 80, tier = 3, oreid = 6, sellprice = 500 });
            oreDef.Add(new oredata { brickid = 57, name = "topaz", maxHP = 400, tier = 10, oreid = 7, sellprice = 870 });
            oreDef.Add(new oredata { brickid = 54, name = "sapphire", maxHP = 800, tier = 15, oreid = 8, sellprice = 1370 });
            oreDef.Add(new oredata { brickid = 56, name = "emerald", maxHP = 1200, tier = 20, oreid = 9, sellprice = 2000 });
            oreDef.Add(new oredata { brickid = 51, name = "ruby", maxHP = 1400, tier = 25, oreid = 17, sellprice = 2550 });
            oreDef.Add(new oredata { brickid = 55, name = "diamond", maxHP = 1600, tier = 30, oreid = 10, sellprice = 3100 });

            oreDef.Add(new oredata { brickid = 181, name = "hardrock", maxHP = 363, tier = 11, oreid = 11, sellprice = 750 });
            oreDef.Add(new oredata { brickid = 1033, name = "coal", maxHP = 33, tier = 1, oreid = 12, sellprice = 150 });
            oreDef.Add(new oredata { brickid = 1024, name = "gunpowder", maxHP = 231, tier = 7, oreid = 13, sellprice = 300 });
            oreDef.Add(new oredata { brickid = 1070, name = "uranium", maxHP = 759, tier = 14, oreid = 14, sellprice = 1750, radpoion = 2 });
            oreDef.Add(new oredata { brickid = 1034, name = "lava", maxHP = 66, tier = 1, oreid = 15, sellprice = 220 });
            oreDef.Add(new oredata { brickid = 139, name = "sulfur", maxHP = 137, tier = 5, oreid = 16, sellprice = 200 });

            oreDef.Add(new oredata { brickid = 71, name = "frenzy", maxHP = 10000, tier = 1, oreid = -1 });

            oreDef.Add(new oredata { brickid = 163, name = "barrel", maxHP = 80, tier = 1, oreid = -1 });
            oreDef.Add(new oredata { brickid = 94, name = "chest", maxHP = 200, tier = 1, oreid = -1 });
            oreDef.Add(new oredata { brickid = 82, name = "present", maxHP = 360, tier = 1, oreid = -1 });

            oreDef.Add(new oredata { brickid = -1, name = "NONE", maxHP = 0, tier = 0, oreid = -1 });
            #endregion

            #region addItemData
            itemDef.Add(new itemdata { itemtype = 0, itemid = 0, name = "copperingot", orever = "copper", sellprice = 500 }); //Crafting items
            itemDef.Add(new itemdata { itemtype = 0, itemid = 1, name = "ironingot", orever = "iron", sellprice = 1550 });
            itemDef.Add(new itemdata { itemtype = 0, itemid = 2, name = "silveringot", orever = "silver", sellprice = 2900 });
            itemDef.Add(new itemdata { itemtype = 0, itemid = 3, name = "goldingot", orever = "gold", sellprice = 4850 });
            itemDef.Add(new itemdata { itemtype = 0, itemid = 4, name = "platinumingot", orever = "platinum", sellprice = 6800 });
            itemDef.Add(new itemdata { itemtype = 0, itemid = 5, name = "bluesteelingot", orever = "bluesteel", sellprice = 12950 });

            itemDef.Add(new itemdata { itemtype = 1, name = "copperpickaxe", sellprice = 2000, usesleft = 500, damagemod = 1, oremod = 0, supermine = false }); //Ore pickaxes
            itemDef.Add(new itemdata { itemtype = 1, name = "ironpickaxe", sellprice = 6220, usesleft = 1000, damagemod = 5, oremod = 0, supermine = false });
            itemDef.Add(new itemdata { itemtype = 1, name = "silverpickaxe", sellprice = 11600, usesleft = 2000, damagemod = 10, oremod = 0, supermine = false });
            itemDef.Add(new itemdata { itemtype = 1, name = "goldpickaxe", sellprice = 19400, usesleft = 4000, damagemod = 15, oremod = 0, supermine = false });
            itemDef.Add(new itemdata { itemtype = 1, name = "platinumdrill", sellprice = 32450, usesleft = 8000, damagemod = 20, oremod = 0, supermine = true });
            itemDef.Add(new itemdata { itemtype = 1, name = "bluesteeldrill", sellprice = 66550, usesleft = 16000, damagemod = 25, oremod = 0, supermine = true });

            itemDef.Add(new itemdata { itemtype = 1, name = "amethystgemaxe", sellprice = 2000, usesleft = 200, damagemod = 2, oremod = 1, supermine = false }); //Gem pickaxes
            itemDef.Add(new itemdata { itemtype = 1, name = "topazgemaxe", sellprice = 4350, usesleft = 250, damagemod = 4, oremod = 2, supermine = false });
            itemDef.Add(new itemdata { itemtype = 1, name = "sapphiregemaxe", sellprice = 6850, usesleft = 300, damagemod = 8, oremod = 3, supermine = false });
            itemDef.Add(new itemdata { itemtype = 1, name = "emeraldgemaxe", sellprice = 10000, usesleft = 350, damagemod = 10, oremod = 4, supermine = false });
            itemDef.Add(new itemdata { itemtype = 1, name = "diamondgemaxe", sellprice = 13750, usesleft = 400, damagemod = 12, oremod = 5, supermine = true });

            itemDef.Add(new itemdata { itemtype = 2, name = "oregrower", sellprice = 1500, usesleft = 1 }); //Consumables
            itemDef.Add(new itemdata { itemtype = 2, name = "superoregrower", sellprice = 5000, usesleft = 2 });
            itemDef.Add(new itemdata { itemtype = 2, name = "pickfixkit", sellprice = 1000, usesleft = 1 });
            itemDef.Add(new itemdata { itemtype = 2, name = "superpickfixkit", sellprice = 5500, usesleft = 2 });
            #endregion

            #region addRecipeData
            itemDef.FirstOrDefault(o => o.name == "copperingot").smeltRecipe = new int[2, 2]{
                {12, 1},
	            {0, 3},
            };
            itemDef.FirstOrDefault(o => o.name == "ironingot").smeltRecipe = new int[2, 2]{
                {12, 2},
	            {1, 3},
            };
            itemDef.FirstOrDefault(o => o.name == "silveringot").smeltRecipe = new int[2, 2]{
                {12, 4},
	            {2, 3},
            };
            itemDef.FirstOrDefault(o => o.name == "goldingot").smeltRecipe = new int[2, 2]{
                {12, 7},
	            {3, 3},
            };
            itemDef.FirstOrDefault(o => o.name == "platinumingot").smeltRecipe = new int[2, 2]{
                {14, 1},
	            {4, 3},
            };
            itemDef.FirstOrDefault(o => o.name == "bluesteelingot").smeltRecipe = new int[2, 2]{
                {14, 5},
	            {5, 3},
            };
            #endregion

            #region addWhiteList
            whitelist.Add("fastmapler");
            #endregion

            try
            {
                string WldInput = "";
                string emailInput = "";
                string passInput = "hunter2";
                client = PlayerIO.QuickConnect.SimpleConnect("everybody-edits-su9rn58o40itdbnw69plyw", emailInput, passInput, null);
                try
                {
                    conn = client.Multiplayer.JoinRoom(WldInput, null);
                }
                catch
                {
                    string serverVersion = (WldInput.StartsWith("BW") ? "Beta" : "Everybodyedits") + client.BigDB.Load("config", "config")["version"];
                    conn = client.Multiplayer.CreateJoinRoom(WldInput, serverVersion, true, null, null);
                }
                conn.Send("init");
                conn.OnMessage += OnMessage;
                isConnected = true;
            }
            catch (Exception err)
            {
                Console.WriteLine(DateTime.Now.ToString() + " [FATAL] Bot connection failed! Error:\n" + err);
                System.Threading.Thread.Sleep(1000000);
            }
            Console.WriteLine(DateTime.Now.ToString() + " [INFO] Connected.");
            while (true)
            {
                string input = Console.ReadLine();

                if (input.StartsWith("!savepub "))
                {
                    try
                    {
                        string[] output = input.Split(' ');
                        var item = userstats.FirstOrDefault(o => o.name == output[1]);
                        string userFileName = item.name + ".txt";
                        string fullPath = @"C:\Users\Fastmapler\Desktop\eebotdata\savedata\" + userFileName;
                        string[] lines = File.ReadAllLines(fullPath).Concat(new string[99]).ToArray();
                        //List<string> lines = File.ReadAllLines(fullPath).ToList();
                        int digStartIndex = Array.FindIndex(lines, row => row.Contains("START_DIGBOT"));
                        int generalStartIndex = Array.FindIndex(lines, row => row.Contains("START_GENERAL"));
                        lines[digStartIndex + 1] = item.picklvl.ToString();
                        lines[digStartIndex + 2] = item.picklife.ToString();
                        lines[digStartIndex + 3] = item.gold.ToString();
                        lines[digStartIndex + 4] = item.dirt.ToString();
                        for (int i = 0; i < item.oreInvent.Length; i++)
                            lines[digStartIndex + i + 5] = item.oreInvent[i].ToString();
                        for (int i = 0; i < item.seenOre.Length; i++)
                            lines[digStartIndex + i + +item.seenOre.Length + 5] = item.seenOre[i].ToString();
                        lines[digStartIndex + item.seenOre.Length + 5] = item.radlvl.ToString();
                        lines[digStartIndex + item.seenOre.Length + 6] = item.radlife.ToString();
                        lines[digStartIndex + item.seenOre.Length + 7] = item.mission.ToString();
                        //lines[digStartIndex + item.oreInvent.Length + 5] = "START_DIGBOT_ITEMS";
                        lines = lines.Where(x => !string.IsNullOrEmpty(x)).ToArray();
                        File.WriteAllLines(fullPath, EMPTY_STR_LIST);
                        File.WriteAllLines(fullPath, lines);
                        Console.WriteLine("Data has been forced saved.");
                        conn.Send("say", "/pm " + item.name + " [DigBot] Your data has been successfully saved!");
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine("Failed to force save user! Error:" + e);
                    }
                }
                if (input.StartsWith("!save "))
                {
                    try
                    {
                        string[] output = input.Split(' ');
                        var item = userstats.FirstOrDefault(o => o.name == output[1]);
                        string userFileName = item.name + ".txt";
                        string fullPath = @"C:\Users\Fastmapler\Desktop\eebotdata\savedata\" + userFileName;
                        string[] lines = File.ReadAllLines(fullPath).Concat(new string[99]).ToArray();
                        //List<string> lines = File.ReadAllLines(fullPath).ToList();
                        int digStartIndex = Array.FindIndex(lines, row => row.Contains("START_DIGBOT"));
                        int generalStartIndex = Array.FindIndex(lines, row => row.Contains("START_GENERAL"));
                        lines[digStartIndex + 1] = item.picklvl.ToString();
                        lines[digStartIndex + 2] = item.picklife.ToString();
                        lines[digStartIndex + 3] = item.gold.ToString();
                        lines[digStartIndex + 4] = item.dirt.ToString();
                        for (int i = 0; i < item.oreInvent.Length; i++)
                            lines[digStartIndex + i + 5] = item.oreInvent[i].ToString();
                        for (int i = 0; i < item.seenOre.Length; i++)
                            lines[digStartIndex + i + +item.seenOre.Length + 5] = item.seenOre[i].ToString();
                        lines[digStartIndex + item.seenOre.Length + 5] = item.radlvl.ToString();
                        lines[digStartIndex + item.seenOre.Length + 6] = item.radlife.ToString();
                        lines[digStartIndex + item.seenOre.Length + 7] = item.mission.ToString();
                        //lines[digStartIndex + item.oreInvent.Length + 5] = "START_DIGBOT_ITEMS";
                        lines = lines.Where(x => !string.IsNullOrEmpty(x)).ToArray();
                        File.WriteAllLines(fullPath, EMPTY_STR_LIST);
                        File.WriteAllLines(fullPath, lines);
                        Console.WriteLine("Data has been forced saved.");
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine("Failed to force save user! Error:" + e);
                    }
                }
                if (input.Equals("!saveallpub"))
                {
                    try
                    {
                        foreach (var item in userstats)
                        {
                            string userFileName = item.name + ".txt";
                            string fullPath = @"C:\Users\Fastmapler\Desktop\eebotdata\savedata\" + userFileName;
                            string[] lines = File.ReadAllLines(fullPath).Concat(new string[99]).ToArray();
                            //List<string> lines = File.ReadAllLines(fullPath).ToList();
                            int digStartIndex = Array.FindIndex(lines, row => row.Contains("START_DIGBOT"));
                            int generalStartIndex = Array.FindIndex(lines, row => row.Contains("START_GENERAL"));
                            lines[digStartIndex + 1] = item.picklvl.ToString();
                            lines[digStartIndex + 2] = item.picklife.ToString();
                            lines[digStartIndex + 3] = item.gold.ToString();
                            lines[digStartIndex + 4] = item.dirt.ToString();
                            for (int i = 0; i < item.oreInvent.Length; i++)
                                lines[digStartIndex + i + 5] = item.oreInvent[i].ToString();
                            for (int i = 0; i < item.seenOre.Length; i++)
                                lines[digStartIndex + i + +item.seenOre.Length + 5] = item.seenOre[i].ToString();
                            lines[digStartIndex + item.seenOre.Length + 5] = item.radlvl.ToString();
                            lines[digStartIndex + item.seenOre.Length + 6] = item.radlife.ToString();
                            lines[digStartIndex + item.seenOre.Length + 7] = item.mission.ToString();
                            //lines[digStartIndex + item.oreInvent.Length + 5] = "START_DIGBOT_ITEMS";
                            lines = lines.Where(x => !string.IsNullOrEmpty(x)).ToArray();
                            File.WriteAllLines(fullPath, EMPTY_STR_LIST);
                            File.WriteAllLines(fullPath, lines);
                        }
                        Console.WriteLine("All data has been forced saved.");
                        conn.Send("say", "[DigBot] All data has been saved.");
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine("Failed to force save user! Error:" + e);
                    }
                }
                if (input.Equals("!saveall"))
                {
                    try
                    {
                        foreach (var item in userstats)
                        {
                            string userFileName = item.name + ".txt";
                            string fullPath = @"C:\Users\Fastmapler\Desktop\eebotdata\savedata\" + userFileName;
                            string[] lines = File.ReadAllLines(fullPath).Concat(new string[99]).ToArray();
                            //List<string> lines = File.ReadAllLines(fullPath).ToList();
                            int digStartIndex = Array.FindIndex(lines, row => row.Contains("START_DIGBOT"));
                            int generalStartIndex = Array.FindIndex(lines, row => row.Contains("START_GENERAL"));
                            lines[digStartIndex + 1] = item.picklvl.ToString();
                            lines[digStartIndex + 2] = item.picklife.ToString();
                            lines[digStartIndex + 3] = item.gold.ToString();
                            lines[digStartIndex + 4] = item.dirt.ToString();
                            for (int i = 0; i < item.oreInvent.Length; i++)
                                lines[digStartIndex + i + 5] = item.oreInvent[i].ToString();
                            for (int i = 0; i < item.seenOre.Length; i++)
                                lines[digStartIndex + i + +item.seenOre.Length + 5] = item.seenOre[i].ToString();
                            lines[digStartIndex + item.seenOre.Length + 5] = item.radlvl.ToString();
                            lines[digStartIndex + item.seenOre.Length + 6] = item.radlife.ToString();
                            lines[digStartIndex + item.seenOre.Length + 7] = item.mission.ToString();
                            //lines[digStartIndex + item.oreInvent.Length + 5] = "START_DIGBOT_ITEMS";
                            lines = lines.Where(x => !string.IsNullOrEmpty(x)).ToArray();
                            File.WriteAllLines(fullPath, EMPTY_STR_LIST);
                            File.WriteAllLines(fullPath, lines);
                        }
                        Console.WriteLine("All data has been forced saved.");
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine("Failed to force save user! Error:" + e);
                    }
                }
                if (input.Equals("!orecount"))
                    Console.WriteLine("Generated: " + blocksGenerated[0] + " Overall: " + blocksGenerated[1] + " Max: " + blocksGenerated[2]);

                if (input.Contains("!setoremax "))
                {
                    try
                    {
                        blocksGenerated[2] = Convert.ToInt32(input.Split(' ')[1]);
                        Console.WriteLine("Set max block count to: " + blocksGenerated[2] + ".");
                    }
                    catch { }
                }
            }
        }

        static void OnMessage(object sender, PlayerIOClient.Message m)
        {
            #region init
            if (m.Type == "init")
            {
                conn.Send("init2");
                Console.WriteLine("Loading roomData...");
                var chunks = InitParse.Parse(m);
                foreach (var chunk in chunks)
                    foreach (var pos in chunk.Locations)
                        roomData[chunk.Layer, pos.X, pos.Y] = chunk.Type;


                for (int j = 0; j < m.GetInteger(19); j++)
                {
                    for (int i = 0; i < m.GetInteger(18); i++)
                    {
                        for (int k = 0; k < oreDef.Count; k++)
                        {
                            if (oreDef[k].brickid == (int)roomData[0, i, j])
                            {
                                var ore = oreDef.FirstOrDefault(o => o.brickid == (int)roomData[0, i, j]);
                                blockHpData[i, j] = ore.maxHP;
                                break;
                            }
                        }
                    }
                    //Console.WriteLine((int)(j / (m.GetInteger(19) + 1.0f) * 100) + "%");
                }
                Console.WriteLine("Loaded roomData!");
                isConnected = true;

                /*for (int i = 0; i < 199; i++)
                    for (int j = 32; j < 66; j++)
                        if (roomData[1, i, j] == Convert.ToUInt32(531))
                        {
                            conn.Send("b",1,i,j,530);
                            System.Threading.Thread.Sleep(10);
                        }

                for (int c = 360; c < 398; c++)
                {
                    for (int d = 1; d < 199; d++)
                    {
                        conn.Send("b", 0, d, c, 44);
                        System.Threading.Thread.Sleep(10);
                    }
                    Console.WriteLine(c / 398.0);
                }*/
                /*for (int c = 71; c < 125; c++)
                {
                    for (int d = 1; d < 199; d++)
                    {
                        conn.Send("b",0,d,c,44);
                        System.Threading.Thread.Sleep(20);
                        conn.Send("b",1,d,c,0);
                        System.Threading.Thread.Sleep(20);
                    }
                }
                foreach (int i in genStats)
                    Console.WriteLine(i);*/
                /*for (int c = 125; c < 200; c++)
                {
                    for (int d = 1; d < 199; d++)
                    {
                        spawn_Ore(d, c, false);
                        System.Threading.Thread.Sleep(15);
                    }
                }
                for (int c = 200; c < 286; c++)
                {
                    for (int d = 1; d < 199; d++)
                    {
                        spawn_Ore(d, c, false);
                        System.Threading.Thread.Sleep(15);
                    }
                }
                for (int c = 286; c < 398; c++)
                {
                    for (int d = 1; d < 199; d++)
                    {
                        spawn_Ore(d, c, false);
                        System.Threading.Thread.Sleep(15);
                    }
                }*/
            }
            #endregion
            #region reset
            if (m.Type == "reset")
            {
                Console.WriteLine("Loading roomData...");
                var chunks = InitParse.Parse(m);
                foreach (var chunk in chunks)
                    foreach (var pos in chunk.Locations)
                        roomData[chunk.Layer, pos.X, pos.Y] = chunk.Type;
                Console.WriteLine("Loaded roomData!");
            }
            #endregion
            #region add
            if (m.Type == "add")
            {
                /*if (!whitelist.Contains(m.GetString(1)))
                    conn.Send("say", "/kick " + m.GetString(1) + " You are not on the whitelist.");
                else*/
                string userFileName = m.GetString(1) + ".txt";
                string fullPath = @"C:\Users\Fastmapler\Desktop\eebotdata\savedata\" + userFileName;
                if (File.Exists(fullPath))
                {
                    string[] lines = File.ReadAllLines(fullPath).Concat(new string[99]).ToArray();
                    int digStartIndex = Array.FindIndex(lines, row => row.Contains("START_DIGBOT"));
                    userstats.Add(new plyrstat
                    {
                        userid = m.GetInt(0),
                        name = m.GetString(1),
                        gold = Convert.ToInt32(lines[digStartIndex + 3]),
                        dirt = Convert.ToInt32(lines[digStartIndex + 4]),
                        picklvl = Convert.ToInt32(lines[digStartIndex + 1]),
                        picklife = Convert.ToInt32(lines[digStartIndex + 2]),
                        x = 5,
                        y = 5,
                        canupgradepick = false
                    });
                    var player = userstats.FirstOrDefault(x => x.name == m.GetString(1));
                    for (int i = 0; i < player.oreInvent.Length; i++)
                    {
                        try
                        {
                            if (String.IsNullOrEmpty(lines[digStartIndex + i + 5]))
                            {
                                player.oreInvent[i] = 0;
                            }
                            else
                            {
                                player.oreInvent[i] = Convert.ToInt32(lines[digStartIndex + i + 5]);
                            }
                        }
                        catch
                        {
                            player.oreInvent[i] = 0;
                        }

                    }
                    for (int i = 0; i < player.seenOre.Length; i++)
                    {
                        try
                        {
                            if (String.IsNullOrEmpty(lines[digStartIndex + i + player.seenOre.Length + 8]))
                                player.seenOre[i] = false;
                            else
                            {
                                //Console.WriteLine(lines[digStartIndex + i + player.seenOre.Length + 8]);
                                player.seenOre[i] = Convert.ToBoolean(lines[digStartIndex + i + player.seenOre.Length + 8]);
                            }
                        }
                        catch
                        {
                            player.seenOre[i] = false;
                        }
                    }
                    try
                    {
                        if (String.IsNullOrEmpty(lines[digStartIndex + player.seenOre.Length + player.oreInvent.Length + 9]))
                            player.radlvl = 1;
                        else
                            player.radlvl = Convert.ToInt32(lines[digStartIndex + player.seenOre.Length + player.oreInvent.Length + 9]);
                    }
                    catch
                    {
                        player.radlvl = 1;
                    }
                    try
                    {
                        if (String.IsNullOrEmpty(lines[digStartIndex + player.seenOre.Length + player.oreInvent.Length + 10]))
                            player.radlife = 0;
                        else
                            player.radlife = Convert.ToInt32(lines[digStartIndex + player.seenOre.Length + player.oreInvent.Length + 10]);
                    }
                    catch
                    {
                        player.radlife = 0;
                    }
                    try
                    {
                        if (String.IsNullOrEmpty(lines[digStartIndex + player.seenOre.Length + player.oreInvent.Length + 11]))
                            player.mission = -1;
                        else
                            player.radlife = Convert.ToInt32(lines[digStartIndex + player.seenOre.Length + player.oreInvent.Length + 11]);
                    }
                    catch
                    {
                        player.mission = -1;
                    }
                }
                else
                {
                    //File.Create(fullPath);
                    string[] blanksave = File.ReadAllLines(@"C:\Users\Fastmapler\Desktop\eebotdata\newsave.txt");
                    int generalStartIndex = Array.FindIndex(blanksave, row => row.Contains("START_GENERAL"));
                    blanksave[generalStartIndex + 1] = m.GetString(1);
                    //Console.WriteLine(File.Exists(fullPath)); //Returns true
                    File.AppendAllLines(fullPath, blanksave);
                    userstats.Add(new plyrstat { userid = m.GetInt(0), name = m.GetString(1), gold = 0, dirt = 0, picklvl = 1, picklife = 100, x = 5, y = 5, canupgradepick = false });
                }
                var item = userstats.FirstOrDefault(o => o.userid == m.GetInt(0));
                tutorialMessage(item.name, 100, false);
            }
            #endregion
            #region Left
            if (m.Type == "left")
            {
                userstats.Remove(userstats.FirstOrDefault(o => o.userid == m.GetInt(0)));
            }
            #endregion
            #region b
            if (m.Type == "b")
            {
                roomData[m.GetInteger(0), m.GetUInt(1), m.GetUInt(2)] = m.GetUInt(3);
                for (int k = 0; k < oreDef.Count; k++)
                {
                    if (oreDef[k].brickid == (int)roomData[0, m.GetUInt(1), m.GetUInt(2)])
                    {
                        var ore = oreDef.FirstOrDefault(o => o.brickid == (int)roomData[0, m.GetUInt(1), m.GetUInt(2)]);
                        blockHpData[(int)m.GetUInt(1), (int)m.GetUInt(2)] = ore.maxHP;
                    }
                }
                if ((int)m.GetUInt(3) == 416)
                {
                    System.Threading.Thread.Sleep(4000);
                    conn.Send("b", 0, m.GetUInt(1), m.GetUInt(2), 459);

                }
            }
            #endregion
            #region tele
            if (m.Type == "tele")
            {
                //Console.WriteLine(m.GetBoolean(0).ToString() + " " + m.GetBoolean(1).ToString());
                //Console.WriteLine("testing: " + m.GetInt(2) + "|" + m.GetDouble(3) + "|" + m.GetDouble(4) + "|" + m.GetInt(5));
                if (!m.GetBoolean(0) && !m.GetBoolean(1))
                {
                    var item = userstats.FirstOrDefault(o => o.userid == m.GetInt(2));
                    item.gold -= 200;
                    if (item.gold < 0)
                        item.gold = 0;
                    conn.Send("say", "/pm " + item.name + " [DigBot] You lost 200 gold from dying!");
                }

            }
            #endregion
            #region say
            if (m.Type == "say")
            {
                var item = userstats.FirstOrDefault(o => o.userid == m.GetInt(0));
                if (item != null)
                {
                    string username = item.name;
                    if (m.GetString(1) == "!help")
                    {
                        tutorialMessage(username, 100, false);
                    }
                    #region !inventory
                    else if (m.GetString(1) == "!inventory")
                    {
                        conn.Send("say", "/pm " + username + " [DigBot] Type !ore, !gems, or !special to view your inventory.");
                    }
                    else if (m.GetString(1) == "!gullible")
                    {
                        conn.Send("say", "/pm " + username + " [DigBot] Yea, it is a command. Suprise. Also, I won't give you any dirt.");
                    }
                    else if (m.GetString(1) == "!brickcount")
                    {
                        conn.Send("say", "/pm " + username + " [DigBot] " + blocksGenerated[0] + "/" + blocksGenerated[2] + " blocks generated.");
                    }
                    else if (m.GetString(1) == "!ores" || m.GetString(1) == "!ore")
                    {
                        string stringBuilding = " [DigBot] coal: {0}, copper: {1}";
                        stringBuilding += ", iron: {2}";
                        stringBuilding += ", silver: {3}";
                        stringBuilding += ", gold: {4}";
                        stringBuilding += ", platinum: {5}";
                        stringBuilding += ", bluesteel: {6}";

                        conn.Send("say", "/pm " + username + String.Format(stringBuilding, item.oreInvent[12], item.oreInvent[0], item.oreInvent[1], item.oreInvent[2], item.oreInvent[3], item.oreInvent[4], item.oreInvent[5]));
                    }
                    else if (m.GetString(1) == "!gems" || m.GetString(1) == "!gem")
                    {
                        string stringBuilding = " [DigBot] amethyst: {0}";
                        stringBuilding += ", topaz: {1}";
                        stringBuilding += ", sapphire: {2}";
                        stringBuilding += ", emerald: {3}";
                        stringBuilding += ", ruby: {4}";
                        stringBuilding += ", diamond: {5}";
                        conn.Send("say", "/pm " + username + String.Format(stringBuilding, item.oreInvent[6], item.oreInvent[7], item.oreInvent[8], item.oreInvent[9], item.oreInvent[17], item.oreInvent[10]));
                    }
                    else if (m.GetString(1) == "!specials" || m.GetString(1) == "!special")
                    {
                        string stringBuilding = " [DigBot] lava: {0}";
                        stringBuilding += ", sulfur: {1}";
                        stringBuilding += ", gunpowder: {2}";
                        stringBuilding += ", hardrock: {3}";
                        stringBuilding += ", uranium: {4}";

                        conn.Send("say", "/pm " + username + String.Format(stringBuilding, item.oreInvent[15], item.oreInvent[16], item.oreInvent[13], item.oreInvent[11], item.oreInvent[14]));
                    }
                    #endregion
                    #region !inspect
                    else if (m.GetString(1) == "!inspect" || m.GetString(1) == "!check")
                    {
                        for (int k = 0; k < oreDef.Count; k++)
                        {
                            if (oreDef[k].brickid == ((int)roomData[0, item.x, item.y - 1]))
                            {
                                oreup = oreDef.FirstOrDefault(o => o.brickid == (int)roomData[0, item.x, item.y - 1]);
                                break;
                            }
                            else
                            {
                                oreright = oreDef[26];
                            }
                        }
                        for (int k = 0; k < oreDef.Count; k++)
                        {
                            if (oreDef[k].brickid == ((int)roomData[0, item.x, item.y + 1]))
                            {
                                oredown = oreDef.FirstOrDefault(o => o.brickid == (int)roomData[0, item.x, item.y + 1]);
                                break;
                            }
                            else
                            {
                                oreright = oreDef[26];
                            }
                        }
                        for (int k = 0; k < oreDef.Count; k++)
                        {
                            if (oreDef[k].brickid == ((int)roomData[0, item.x - 1, item.y]))
                            {
                                oreleft = oreDef.FirstOrDefault(o => o.brickid == (int)roomData[0, item.x - 1, item.y]);
                                break;
                            }
                            else
                            {
                                oreright = oreDef[26];
                            }
                        }
                        for (int k = 0; k < oreDef.Count; k++)
                        {
                            if (oreDef[k].brickid == ((int)roomData[0, item.x + 1, item.y]))
                            {
                                oreright = oreDef.FirstOrDefault(o => o.brickid == (int)roomData[0, item.x + 1, item.y]);
                                break;
                            }
                            else
                            {
                                oreright = oreDef[26];
                            }
                        }
                        conn.Send("say", "/pm " + username + String.Format(" [DigBot] LEFT: {4} ({0} HP)| RIGHT: {5} ({1} HP)| UP: {6} ({2} HP)| DOWN: {7} ({3} HP)", (int)blockHpData[item.x - 1, item.y], (int)blockHpData[item.x + 1, item.y], (int)blockHpData[item.x, item.y - 1], (int)blockHpData[item.x, item.y + 1], oreleft.name, oreright.name, oreup.name, oredown.name));
                    }
                    #endregion
                    else if (m.GetString(1) == "!stats")
                    {
                        string pickhptitle = "NONE";
                        float temp = ((float)item.picklife / (90f + ((float)item.picklvl * 10f)));
                        if (temp >= .92)
                            pickhptitle = "Mint";
                        else if ((temp) < .92f && (temp) >= .60f)
                            pickhptitle = "Excellent";
                        else if ((temp) < .60f && (temp) >= .30f)
                            pickhptitle = "Good";
                        else if ((temp) < .30f && (temp) >= .10f)
                            pickhptitle = "Poor";
                        else if ((temp) < .10f && (temp) > 0f)
                            pickhptitle = "Scrap";
                        else if ((temp) <= 0f)
                            pickhptitle = "Toast";
                        conn.Send("say", String.Format("/pm " + username + " [DigBot] Gold: {0} | Dirt: {1} | PickLvl: {2} |  Pick HP: {3} | Poisoning: {4} | RadSuit Lvl: {5} | RadSuit HP: {6}", item.gold, item.dirt, item.picklvl, pickhptitle, item.radpoison, item.radlvl, item.radlife));
                    }
                    else if (m.GetString(1) == "!tutorial")
                    {
                        if (item.mission == 4)
                        {
                            item.mission = 5;
                        }
                        tutorialMessage(item.name, item.mission, true);
                    }
                    else if (m.GetString(1) == "!pickprice")
                    {
                        conn.Send("say", "/pm " + username + " [DigBot] Cost to upgrade: " + calculatePickUpPrice(item.picklvl) + " gold | Full repare cost: " + Math.Floor(.1f * (500f * item.picklvl * (Math.Pow(1.05, item.picklvl)))) + " gold");
                        item.canupgradepick = true;
                    }
                    else if (m.GetString(1) == "!picklife")
                    {
                        conn.Send("say", String.Format("/pm " + username + " [DigBot] Pick HP: {0}/{1}", item.picklife, ((50 + (item.picklvl * 10)))));
                    }
                    else if (m.GetString(1) == "!gold" || m.GetString(1) == "!money")
                    {
                        conn.Send("say", String.Format("/pm " + username + " [DigBot] Gold: {0}", item.gold));
                    }
                    else if (m.GetString(1) == "!sell")
                    {
                        conn.Send("say", "/pm " + username + " [DigBot] Visit the ore refinery to sell ores. Use: !sell <amount or 'all'> <ore name>");
                    }
                    else if (m.GetString(1) == "!buyore")
                    {
                        conn.Send("say", "/pm " + username + " [DigBot] Visit the ore refinery to sell ores. Use: !buyore <amount> <ore name>");
                    }
                    else if (m.GetString(1) == "!smelt")
                    {
                        conn.Send("say", "/pm " + username + " [DigBot] Visit the ore refinery to smelt ores. Use: !smelt <amount> <ore>");
                    }
                    else if (m.GetString(1) == "!sellitem")
                    {
                        conn.Send("say", "/pm " + username + " [DigBot] Usage: !sellitem <item>");
                    }
                    else if (m.GetString(1) == "!givemedirt")
                    {
                        conn.Send("say", "/pm " + username + " [DigBot] No.");
                    }
                    else if (m.GetString(1) == "!levelup")
                    {
                        conn.Send("say", "/pm " + username + " [DigBot] Go to the pickaxe shop to level up your pickaxe.");
                    }
                    else if (m.GetString(1) == "!goblin")
                    {
                        conn.Send("say", "/pm " + username + " [DigBot] Goblin: Hur hur, me shoppe es still en develeopment. Feal freh to bui sum RadSuits dough.");
                    }
                    else if (m.GetString(1) == "!radsuit")
                    {
                        conn.Send("say", "/pm " + username + " [DigBot] RadSuits prevents you from gaining radiaton poisioning and prevents lava blocks from droping lethal lava.");
                    }
                    else if (m.GetString(1) == "!radprice")
                    {
                        conn.Send("say", "/pm " + username + " [DigBot] Cost to upgrade: " + (item.radlvl * 1000) + ". Upgrading increases your max RadSuit capacity.");
                    }
                    else if (m.GetString(1).Contains("!orecount "))
                    {
                        try
                        {
                            string[] output = m.GetString(1).Split(' ');
                            string chooseore = output[1];
                            chooseore.ToLower();
                            var ore = oreDef.FirstOrDefault(o => o.name == chooseore);
                            item = userstats.FirstOrDefault(o => o.userid == m.GetInt(0));
                            conn.Send("say", "/pm " + username + " [Digbot] " + chooseore + " Count: " + item.oreInvent[ore.oreid]);
                        }
                        catch
                        {
                            conn.Send("say", "/pm " + username + " [DigBot] Usage: !orecount <ore>");
                        }
                    }
                    else if (m.GetString(1).Contains("!itemcount "))
                    {
                        try
                        {
                            string[] output = m.GetString(1).Split(' ');
                            string chooseitem = output[1];
                            chooseitem.ToLower();
                            var itemselect = oreDef.FirstOrDefault(o => o.name == chooseitem);
                            item = userstats.FirstOrDefault(o => o.userid == m.GetInt(0));
                            int counter = 0;
                            foreach (itemdata i in item.itemInvent)
                                if (i.name.Equals(chooseitem))
                                    counter++;
                            conn.Send("say", "/pm " + username + " [Digbot] " + itemselect + " Count: " + counter);
                        }
                        catch
                        {
                            conn.Send("say", "/pm " + username + " [DigBot] Usage: !itemcount <item>");
                        }
                    }
                    else if (m.GetString(1).Contains("!sell ") && !justshop.ContainsKey(m.GetInt(0)))
                    {
                        try
                        {
                            string[] output = m.GetString(1).Split(' ');
                            string chooseore = output[2];
                            chooseore.ToLower();
                            var ore = oreDef.FirstOrDefault(o => o.name == chooseore);
                            item = userstats.FirstOrDefault(o => o.userid == m.GetInt(0));
                            if (ore.oreid >= 0)
                            {
                                item.sellData[0] = ore.oreid;
                                if (output[1].Contains("all"))
                                    item.sellData[1] = item.oreInvent[ore.oreid];
                                else if (Convert.ToInt32(output[1]) >= 1)
                                    item.sellData[1] = Convert.ToInt32(output[1]);
                                conn.Send("say", "/pm " + username + " [Digbot] Now selling " + item.sellData[1] + "  " + chooseore + " at " + (ore.sellprice * Convert.ToInt32(item.sellData[1])) + " gold per sell.");
                                justshop.Add(m.GetInt(0), DateTime.Now);
                            }
                            else
                                conn.Send("say", "/pm " + username + " [Digbot] Dirt cannot be sold. Why would it be worth anything anyway?... !givemedirt");
                        }
                        catch
                        {
                            conn.Send("say", "/pm " + username + " [DigBot] Usage: !sell <amount or 'all'> <ore>");
                        }
                    }
                    else if (m.GetString(1).Contains("!sellitem ") && !justshop.ContainsKey(m.GetInt(0)))
                    {
                        try
                        {
                            string[] output = m.GetString(1).Split(' ');
                            string chooseore = output[2];
                            var itemsell = itemDef.FirstOrDefault(o => o.name == chooseore);
                            chooseore.ToLower();
                            item.gold += itemsell.sellprice;
                            item.itemInvent.Remove(itemsell);
                            conn.Send("say", "/pm " + username + " [DigBot] Sold a " + itemsell.name + " for " + itemsell.sellprice + " gold.");
                        }
                        catch
                        {
                            conn.Send("say", "/pm " + username + " [DigBot] Usage: !sellitem <item>");
                        }
                    }
                    /*else if (m.GetString(1).Contains("!buyore ") && !justshop.ContainsKey(m.GetInt(0)))
                    {
                        try
                        {
                            string[] output = m.GetString(1).Split(' ');
                            string chooseore = output[2];
                            int sellcount = Convert.ToInt32(output[1]);
                            chooseore.ToLower();
                            var ore = oreDef.FirstOrDefault(o => o.name == chooseore);
                            item = userstats.FirstOrDefault(o => o.userid == m.GetInt(0));
                            if (ore.tier <= item.picklvl)
                            {
                                item.buyData[0] = ore.oreid;
                                item.buyData[1] = sellcount;
                                conn.Send("say", "/pm " + username + " [Digbot] Now buying " + sellcount + "  " + chooseore + " at " + ((ore.sellprice * 3) * sellcount) + " gold per buy.");
                                justshop.Add(m.GetInt(0), DateTime.Now);
                            }
                            else if (ore.oreid <= -1)
                                conn.Send("say", "/pm " + username + " [Digbot] Dirt cannot be bought. Seriously, why would you want MORE dirt?! !givemedirt");
                            else
                                conn.Send("say", "/pm " + username + " [Digbot] You need a level " + ore.tier + " pickaxe to buy this!");
                        }
                        catch
                        {
                            conn.Send("say", "/pm " + username + " [DigBot] Usage: !buyore <amount> <ore>");
                        }
                    }*/
                    /*else if (m.GetString(1).Contains("!smelt ") && !justshop.ContainsKey(m.GetInt(0)))
                    {
                        try
                        {
                            string[] output = m.GetString(1).Split(' ');
                            string chooseore = output[2];
                            int smeltCount = Convert.ToInt32(output[1]);
                            chooseore.ToLower();
                            var ore = oreDef.FirstOrDefault(o => o.name == chooseore);
                            var ingot = itemDef.FirstOrDefault(o => o.orever == ore.name);
                            item = userstats.FirstOrDefault(o => o.userid == m.GetInt(0));
                            item.smeltData[0] = ingot.itemid;
                            item.smeltData[1] = smeltCount;
                            string fuelName = "coal";
                            if (ingot.smeltRecipe[0, 0] == 14)
                                fuelName = "uranium";
                            conn.Send("say", "/pm " + username + String.Format(" [Digbot] now smelting {0} {1} using {2} {3} and {4} {5}.", smeltCount, ingot.name, ingot.smeltRecipe[0, 1], fuelName, ingot.smeltRecipe[1, 1], ingot.orever));
                            justshop.Add(m.GetInt(0), DateTime.Now);
                        }
                        catch
                        {
                            conn.Send("say", "/pm " + username + " [DigBot] Usage: !smelt <amount> <ore>");
                        }
                    }*/
                }
            }

            #endregion
            #region m
            if (isConnected && m.Type == "m") //Our movement script. Contains (Almost) all of mining.
            {
                try
                {
                    int userid = m.GetInt(0);
                    int playerX = (int)(Math.Round(m.GetInt(1) / 16.0f));
                    int playerY = (int)(Math.Round(m.GetInt(2) / 16.0f));
                    int hor = m.GetInt(7);
                    int ver = m.GetInt(8);
                    var item = userstats.FirstOrDefault(o => o.userid == m.GetInt(0));
                    item.x = (int)m.GetInt(1) / 16;
                    item.y = (int)m.GetInt(2) / 16;
                    if (item != null && !justmine.ContainsKey(userid) && !justshop.ContainsKey(userid))
                    {
                        justmine.Add(userid, DateTime.Now);
                        if (!(hor != 0 && ver != 0))//We can use item.picklife since it appears afterwards.
                        {
                            #region Dig
                            if (item.picklife > 0)
                            {
                                for (int k = 0; k < oreDef.Count; k++)
                                {
                                    var ore = oreDef.FirstOrDefault(o => o.brickid == (int)roomData[0, playerX + hor, playerY + ver]);
                                    if (oreDef[k].brickid == ((int)roomData[0, playerX + hor, playerY + ver]))
                                    {
                                        var blockowner = oreownercheck.FirstOrDefault(o => o.position == calculatePosition(playerX + hor, playerY + ver));
                                        if (blockowner == null || blockowner.userid == userid || ore.brickid == 71)
                                        {
                                            if (ore.tier <= item.picklvl)
                                            {
                                                if (blockowner != null)
                                                {
                                                    oreownercheck.Remove(oreownercheck.FirstOrDefault(o => o.userid == userid));
                                                }
                                                oreownercheck.Add(new oreownerdata { position = calculatePosition(playerX + hor, playerY + ver), blockid = ore.brickid, userid = m.GetInt(0), time = DateTime.Now });
                                                blockHpData[playerX + hor, playerY + ver] -= (item.picklvl + item.damagemod);
                                                if (ore.radpoion > 0)
                                                    poisonPlayer(item.userid, ore.radpoion);

                                                if (blockHpData[playerX + hor, playerY + ver] < 1)
                                                {
                                                    switch (roomData[0, playerX + hor, playerY + ver])
                                                    {
                                                        #region Case
                                                        case (uint)16:
                                                        case (uint)18:
                                                        case (uint)20:
                                                        case (uint)1022:
                                                            {
                                                                item.dirt++;
                                                                if (item.mission == 1)
                                                                {
                                                                    item.mission = 2;
                                                                    tutorialMessage(item.name, item.mission, true);
                                                                }
                                                                break;
                                                            }
                                                        case (uint)30:
                                                            {
                                                                item.oreInvent[0] += oreMultiplier + item.oremod;
                                                                item.seenOre[0] = true;
                                                                if (item.mission == 3)
                                                                {
                                                                    item.mission = 4;
                                                                    tutorialMessage(item.name, item.mission, true);
                                                                }
                                                                break;
                                                            }
                                                        case (uint)1029:
                                                            {
                                                                item.oreInvent[1] += oreMultiplier + item.oremod;
                                                                item.seenOre[1] = true;
                                                                break;
                                                            }
                                                        case (uint)29:
                                                            {
                                                                item.oreInvent[2] += oreMultiplier + item.oremod;
                                                                item.seenOre[2] = true;
                                                                break;
                                                            }
                                                        case (uint)31:
                                                            {
                                                                item.oreInvent[3] += oreMultiplier + item.oremod;
                                                                item.seenOre[3] = true;
                                                                break;
                                                            }
                                                        case (uint)87:
                                                            {
                                                                item.oreInvent[4] += oreMultiplier + item.oremod;
                                                                item.seenOre[4] = true;
                                                                break;
                                                            }
                                                        case (uint)1019:
                                                            {
                                                                item.oreInvent[5] += oreMultiplier + item.oremod;
                                                                item.seenOre[5] = true;
                                                                break;
                                                            }
                                                        case (uint)53:
                                                            {
                                                                item.oreInvent[6] += oreMultiplier + item.oremod;
                                                                item.seenOre[6] = true;
                                                                break;
                                                            }
                                                        case (uint)57:
                                                            {
                                                                item.oreInvent[7] += oreMultiplier + item.oremod;
                                                                item.seenOre[7] = true;
                                                                break;
                                                            }
                                                        case (uint)54:
                                                            {
                                                                item.oreInvent[8] += oreMultiplier + item.oremod;
                                                                item.seenOre[8] = true;
                                                                break;
                                                            }
                                                        case (uint)56:
                                                            {
                                                                item.oreInvent[9] += oreMultiplier + item.oremod;
                                                                item.seenOre[9] = true;
                                                                break;
                                                            }
                                                        case (uint)55:
                                                            {
                                                                item.oreInvent[10] += oreMultiplier + item.oremod;
                                                                item.seenOre[10] = true;
                                                                break;
                                                            }
                                                        case (uint)181:
                                                            {
                                                                item.oreInvent[11] += oreMultiplier + item.oremod;
                                                                item.seenOre[11] = true;
                                                                break;
                                                            }
                                                        case (uint)1033:
                                                            {
                                                                item.oreInvent[12] += oreMultiplier + item.oremod;
                                                                item.seenOre[12] = true;
                                                                break;
                                                            }
                                                        case (uint)1024:
                                                            {
                                                                item.oreInvent[13] += oreMultiplier + item.oremod;
                                                                item.seenOre[13] = true;
                                                                break;
                                                            }
                                                        case (uint)1070:
                                                            {
                                                                if (item.radlife > 0)
                                                                {
                                                                    item.radlife -= 35; //LOL BRENDAN WAS HERE
                                                                    if (item.radlife < 1)
                                                                    {
                                                                        tutorialMessage(item.name, 102, true);
                                                                    }
                                                                }
                                                                item.oreInvent[14] += oreMultiplier + item.oremod;
                                                                item.seenOre[14] = true;
                                                                break;
                                                            }
                                                        case (uint)1034:
                                                            {
                                                                if (item.radlife > 0)
                                                                {
                                                                    item.radlife -= 25;
                                                                    if (item.radlife < 1)
                                                                    {
                                                                        tutorialMessage(item.name, 102, true);
                                                                    }
                                                                }
                                                                else
                                                                    conn.Send("b", 0, playerX + hor, playerY + ver, 416);
                                                                item.oreInvent[15] += oreMultiplier + item.oremod;
                                                                item.seenOre[15] = true;
                                                                break;
                                                            }
                                                        case (uint)139:
                                                            {
                                                                item.oreInvent[16] += oreMultiplier + item.oremod;
                                                                item.seenOre[16] = true;
                                                                break;
                                                            }
                                                        case (uint)51:
                                                            {
                                                                item.oreInvent[17] += oreMultiplier + item.oremod;
                                                                item.seenOre[17] = true;
                                                                break;
                                                            }
                                                        case (uint)163:
                                                            {
                                                                int temp = RNG.Next(1250, 1500);
                                                                temp = RoundUp(temp) * oreMultiplier;
                                                                conn.Send("say", String.Format("/pm {0} [Digbot] You broke a barrel and got {1} gold.", item.name, temp));
                                                                item.gold += temp;
                                                                break;
                                                            }
                                                        case (uint)94:
                                                            {
                                                                int temp = RNG.Next(1750, 2000);
                                                                temp = RoundUp(temp) * oreMultiplier;
                                                                conn.Send("say", String.Format("/pm {0} [Digbot] You broke a chest and got {1} gold!", item.name, temp));
                                                                item.gold += temp;
                                                                break;
                                                            }
                                                        case (uint)82:
                                                            {
                                                                if (RNG.Next(1, 4) == 1)
                                                                {
                                                                    int temp = RNG.Next(2400, 2650);
                                                                    temp = RoundUp(temp) * oreMultiplier;
                                                                    conn.Send("say", String.Format("/pm {0} [Digbot] Ech! The present had a poison trap, but also had {1} gold.", item.name, temp));
                                                                    if (item.radlife > 0)
                                                                    {
                                                                        item.radlife -= 30;
                                                                        if (item.radlife < 1)
                                                                        {
                                                                            tutorialMessage(item.name, 102, true);
                                                                        }
                                                                    }
                                                                    else
                                                                        poisonPlayer(item.userid, 50);
                                                                }
                                                                else
                                                                {
                                                                    int temp = RNG.Next(2250, 2500);
                                                                    temp = RoundUp(temp) * oreMultiplier;
                                                                    conn.Send("say", String.Format("/pm {0} [Digbot] You broke a present and got {1} gold!", item.name, temp));
                                                                }

                                                                break;
                                                            }
                                                        case (uint)71:
                                                            {
                                                                int multiplier = RNG.Next(2, 3);
                                                                int time = RNG.Next(5, 11);
                                                                conn.Send("say", String.Format("[Digbot] FRENZY BLOCK ACTIVATED. ORE x{0} FOR THE NEXT {1} MINUTES.", multiplier, time));
                                                                oreMultiplier = multiplier;
                                                                oreMultiTime = time * 60;
                                                                break;
                                                            }
                                                        #endregion
                                                    }
                                                    /*for (int i = 0; i < item.oreInvent.Length; i++)
                                                    {
                                                        Console.Write(item.oreInvent[i]);
                                                        Console.Write("|");
                                                    }
                                                    Console.WriteLine();*/
                                                    if (roomData[0, playerX + hor, playerY + ver] != 34 &&
                                                        roomData[0, playerX + hor, playerY + ver] != 35 &&
                                                        roomData[0, playerX + hor, playerY + ver] != 36)
                                                    {
                                                        spawn_Ore(playerX + 1, playerY + 1, false, item.userid);
                                                        spawn_Ore(playerX - 1, playerY + 1, false, item.userid);
                                                        spawn_Ore(playerX + 1, playerY - 1, false, item.userid);
                                                        spawn_Ore(playerX - 1, playerY - 1, false, item.userid);
                                                        spawn_Ore(playerX + (hor * 2), playerY + (ver * 2), false, item.userid);
                                                    }
                                                    else if ((int)roomData[0, playerX + hor, playerY + ver] != 1034 && (int)roomData[0, playerX + hor, playerY + ver] != 416)
                                                        conn.Send("b", 0, playerX + hor, playerY + ver, 459);
                                                    item.picklife--;
                                                    if (item.picklife < 1)
                                                    {
                                                        conn.Send("say", "/pm " + item.name + " [DigBot] Your pickaxe broke! Go to the wooden house to fix it.");
                                                    }
                                                    System.Threading.Thread.Sleep(10);
                                                    if (playerY + ver <= 175) conn.Send("b", 1, playerX + hor, playerY + ver, 507);
                                                    if (playerY + ver >= 176 && playerY + ver <= 250) conn.Send("b", 1, playerX + hor, playerY + ver, 511);
                                                    if (playerY + ver >= 251 && playerY + ver <= 325) conn.Send("b", 1, playerX + hor, playerY + ver, 646);
                                                    if (playerY + ver >= 326) conn.Send("b", 1, playerX + hor, playerY + ver, 509);
                                                    System.Threading.Thread.Sleep(10);
                                                    if ((int)roomData[0, playerX + hor, playerY + ver] != 1034 && (int)roomData[0, playerX + hor, playerY + ver] != 416)
                                                        conn.Send("b", 0, playerX + hor, playerY + ver, 459);
                                                }
                                                break;
                                            }
                                            else
                                            {
                                                conn.Send("say", "/pm " + item.name + " [Digbot] you need a level " + ore.tier + " pickaxe to break this!");
                                                justshop.Add(userid, DateTime.Now);
                                                break;
                                            }
                                        }
                                        else
                                        {
                                            var originalowner = userstats.FirstOrDefault(o => o.userid == blockowner.userid);
                                            conn.Send("say", "/pm " + item.name + " [Digbot] " + originalowner.name + " is currently mining this!");
                                            justshop.Add(userid, DateTime.Now);
                                        }
                                    }
                                }
                            }
                            #endregion
                            #region RepairPickaxe
                            if (roomData[0, playerX + hor, playerY + ver] == 128 && item.picklvl * 50 > item.picklife)
                            {
                                if (item != null && item.picklife < (int)((50 + (item.picklvl * 10)) * 0.5f))
                                {
                                    item.picklife = (int)((50 + (item.picklvl * 10)) * 0.5f);
                                    conn.Send("say", "/pm " + item.name + " [DigBot] You repared your pickaxe to half durability!");
                                }
                                else if (item != null && item.picklife >= (int)((50 + (item.picklvl * 10)) * 0.5f))
                                    conn.Send("say", "/pm " + item.name + " [DigBot] Your pickaxe is already above 50%.");
                            }
                            if (roomData[0, playerX + hor, playerY + ver] == 132)
                            {
                                int repairCost = Convert.ToInt32(Math.Floor(.1f * (500f * item.picklvl * (Math.Pow(1.032, item.picklvl)))));
                                if (item.gold >= repairCost)
                                {
                                    item.gold -= repairCost;
                                    conn.Send("say", "/pm " + item.name + " [DigBot] Pickaxe fully repared for " + repairCost + " gold. You now have " + item.gold + " gold.");
                                    item.picklife = (50 + (item.picklvl * 10));
                                }
                                else
                                    conn.Send("say", "/pm " + item.name + " [DigBot] You need " + repairCost + " gold to fully repare your pickaxe!");
                                justshop.Add(userid, DateTime.Now);
                            }
                            #endregion
                            #region UpgradePickaxe
                            if (roomData[0, playerX + hor, playerY + ver] == 129 && item != null)
                            {
                                if (item.canupgradepick)
                                {
                                    if (item.gold >= calculatePickUpPrice(item.picklvl))
                                    {
                                        item.gold -= calculatePickUpPrice(item.picklvl); //(RoundUp(Convert.ToInt32(Math.Floor(500f * item.picklvl * (Math.Pow(1.05, item.picklvl))))))
                                        item.picklvl++;
                                        item.canupgradepick = false;
                                        conn.Send("say", "/pm " + item.name + " [DigBot] You upgraded your pickaxe to level " + item.picklvl + "! You now have " + item.gold + " gold.");
                                    }
                                    else
                                    {
                                        conn.Send("say", "/pm " + item.name + " [DigBot] You do not have enough money! You need " + (calculatePickUpPrice(item.picklvl) - item.gold) + " more gold.");
                                    }
                                }
                                else
                                {
                                    conn.Send("say", "/pm " + item.name + " [DigBot] Check with !pickprice to see the upgrade cost first!");
                                }
                                justshop.Add(userid, DateTime.Now);
                            }
                            #endregion
                            #region GetRadSuit
                            if (roomData[0, playerX + hor, playerY + ver] == 133 && item != null && item.radlife != (item.radlvl * 100))
                            {
                                if (item.gold >= 500)
                                {
                                    item.gold -= 500;
                                    item.radlife = item.radlvl * 100;
                                    item.canupgraderadsuit = false;
                                    conn.Send("say", "/pm " + item.name + " [DigBot] You got a new RadSuit! Your RadSuit has a total of " + item.radlife + " hitpoints.");
                                }
                                else
                                {
                                    conn.Send("say", "/pm " + item.name + " [DigBot] You do not have enough money! You need " + (500 - item.gold) + " more gold.");
                                }
                                justshop.Add(userid, DateTime.Now);
                            }
                            #endregion
                            #region UpgradeRadSuit
                            if (roomData[0, playerX + hor, playerY + ver] == 131 && item != null)
                            {
                                if (item.canupgraderadsuit)
                                {
                                    if (item.gold >= item.radlvl * 1000)
                                    {
                                        item.gold -= item.radlvl * 1000;
                                        item.radlvl++;
                                        item.canupgraderadsuit = false;
                                        conn.Send("say", "/pm " + item.name + " [DigBot] You upgraded your RadSuit to level " + item.radlvl + "! You now have " + item.gold + " gold.");
                                    }
                                    else
                                    {
                                        conn.Send("say", "/pm " + item.name + " [DigBot] You do not have enough money! You need " + (item.radlvl * 1000 - item.gold) + " more gold.");
                                    }
                                }
                                else
                                {
                                    conn.Send("say", "/pm " + item.name + " [DigBot] Check with !radprice to see the upgrade cost first!");
                                }
                                justshop.Add(userid, DateTime.Now);
                            }
                            #endregion
                            #region SellOres
                            if (roomData[0, playerX + hor, playerY + ver] == 135)
                            {
                                if (item != null && item.sellData != null && item.sellData[0] >= -1 && item.oreInvent[item.sellData[0]] >= item.sellData[1])
                                {
                                    var ore = oreDef.FirstOrDefault(o => o.oreid == item.sellData[0]);
                                    item.gold += (ore.sellprice * item.sellData[1]);
                                    item.oreInvent[item.sellData[0]] -= item.sellData[1];
                                    conn.Send("say", "/pm " + item.name + String.Format(" [DigBot] You sold {0} {1} for a total of {2} gold! You have {3} gold.", item.sellData[1], ore.name, ore.sellprice * item.sellData[1], item.gold));
                                    if (item.mission == 5 && ore.brickid == 30)
                                    {
                                        new Thread(() =>
                                        {
                                            Thread.CurrentThread.IsBackground = true;
                                            item.mission = 6;
                                            item.gold += 550;
                                            System.Threading.Thread.Sleep(1000);
                                            conn.Send("say", "/pm " + item.name + " [DigBot] You have completed the shop tutorial.");
                                            System.Threading.Thread.Sleep(2000);
                                            conn.Send("say", "/pm " + item.name + " [DigBot] You have been given 550 gold as an award.");
                                        }).Start();
                                    }
                                }
                                else if (item.sellData == null)
                                    conn.Send("say", "/pm " + item.name + " [DigBot] You did not specify what you want to sell.");
                                else
                                    conn.Send("say", "/pm " + item.name + " [DigBot] You do not have enough ore to sell!");
                                justshop.Add(userid, DateTime.Now);
                            }
                            #endregion
                            #region buyOres
                            /*if (roomData[0, playerX + hor, playerY + ver] == 134 && item.buyData != null)
                            {
                                var ore = oreDef.FirstOrDefault(o => o.oreid == item.buyData[0]);
                                if (item != null && item.gold >= ((ore.sellprice * 3) * item.buyData[1]))
                                {
                                    item.gold -= ((ore.sellprice * 3) * item.buyData[1]);
                                    item.oreInvent[item.buyData[0]] += item.buyData[1];
                                    conn.Send("say", "/pm " + item.name + String.Format(" [DigBot] You bought {0} {1} for a total cost of {2} gold!", item.buyData[1], ore.name, (ore.sellprice * 3) * item.buyData[1]));
                                }
                                else
                                    conn.Send("say", "/pm " + item.name + " [DigBot] You do not have enough money!");
                                justshop.Add(userid, DateTime.Now);
                            }
                            else if (item.buyData == null)
                                conn.Send("say", "/pm " + item.name + " [DigBot] You did not specify what you want to buy!");*/
                            #endregion
                            #region smeltOres
                            /*if (roomData[0, playerX + hor, playerY + ver] == 130 && item.smeltData != null)
                            {
                                var ingot = itemDef.FirstOrDefault(o => o.itemid == item.smeltData[0]);
                                var ore = oreDef.FirstOrDefault(o => o.name == ingot.orever);

                                if (item != null && item.oreInvent[ingot.smeltRecipe[0, 0]] >= ingot.smeltRecipe[0, 1] && item.oreInvent[ingot.smeltRecipe[1, 0]] >= ingot.smeltRecipe[1, 1])
                                {
                                    for (int i = 0; i < item.smeltData[1]; i++)
                                        item.itemInvent.Add(ingot);
                                    item.oreInvent[ingot.smeltRecipe[0, 0]] -= ingot.smeltRecipe[0, 1];
                                    item.oreInvent[ingot.smeltRecipe[1, 0]] -= ingot.smeltRecipe[1, 1];
                                    conn.Send("say", "/pm " + item.name + String.Format(" [DigBot] You smelted {0} {1}!", item.smeltData[1], ingot.name));
                                }
                                else
                                    conn.Send("say", "/pm " + item.name + " [DigBot] You do not have enough materials!");
                                justshop.Add(userid, DateTime.Now);
                            }
                            else if (item.smeltData == null)
                                conn.Send("say", "/pm " + item.name + " [DigBot] You did not specify what you want to smelt!");*/
                            #endregion
                            #region SaveGame
                            if (roomData[0, playerX + hor, playerY + ver] == 74 && item != null)
                            {
                                //try
                                //{
                                string userFileName = item.name + ".txt";
                                string fullPath = @"C:\Users\Fastmapler\Desktop\eebotdata\savedata\" + userFileName;
                                string[] lines = File.ReadAllLines(fullPath).Concat(new string[99]).ToArray();
                                //List<string> lines = File.ReadAllLines(fullPath).ToList();
                                int digStartIndex = Array.FindIndex(lines, row => row.Contains("START_DIGBOT"));
                                int generalStartIndex = Array.FindIndex(lines, row => row.Contains("START_GENERAL"));
                                lines[digStartIndex + 1] = item.picklvl.ToString();
                                lines[digStartIndex + 2] = item.picklife.ToString();
                                lines[digStartIndex + 3] = item.gold.ToString();
                                lines[digStartIndex + 4] = item.dirt.ToString();
                                for (int i = 0; i < item.oreInvent.Length; i++)
                                    lines[digStartIndex + i + 5] = item.oreInvent[i].ToString();
                                for (int i = 0; i < item.seenOre.Length; i++)
                                    lines[digStartIndex + i + +item.seenOre.Length + 5] = item.seenOre[i].ToString();
                                lines[digStartIndex + item.seenOre.Length + 5] = item.radlvl.ToString();
                                lines[digStartIndex + item.seenOre.Length + 6] = item.radlife.ToString();
                                lines[digStartIndex + item.seenOre.Length + 7] = item.mission.ToString();
                                //lines[digStartIndex + item.oreInvent.Length + 5] = "START_DIGBOT_ITEMS";
                                lines = lines.Where(x => !string.IsNullOrEmpty(x)).ToArray();
                                File.WriteAllLines(fullPath, EMPTY_STR_LIST);
                                File.WriteAllLines(fullPath, lines);
                                conn.Send("say", "/pm " + item.name + " [DigBot] Your data has been successfully saved!");
                                justshop.Add(userid, DateTime.Now);
                                //}
                                //catch { }
                            }
                            #endregion
                        }
                        #region tutorialProgression
                        if (playerX >= 41 && playerX <= 158 && playerY > 60 && item.mission == 0)
                        {
                            item.mission = 1;
                            tutorialMessage(item.name, item.mission, true);
                        }
                        #endregion
                    }
                }
                catch (Exception e) { Console.WriteLine("Bug in 'm'! Error: " + e); }
            }
            #endregion
        }

        public static void spawn_Ore(int x, int y, bool e, int minerid)
        {
            //Console.WriteLine("spawn_Ore");
            var item = userstats.FirstOrDefault(o => o.userid == minerid);
            //Console.WriteLine(item);
            //Console.WriteLine(roomData[0, x, y] + "|" + x + "|" + y);
            if (roomData[0, x, y] == 44 && y >= 67 && y <= 398 && x >= 2 && x <= 198)
            {
                if (y <= 175)
                {
                    if (item.mission == 2)
                    {
                        conn.Send("b", 0, x, y, 30);
                        item.mission = 3;
                        tutorialMessage(item.name, item.mission, true);
                    }
                    else if (item.picklvl == 1)
                    {
                        int temp = RNG.Next(0, 13888);
                        if (temp < 111 + ((y * 2) - 71))
                            conn.Send("b", 0, x, y, 1033);
                        else if (temp < 1111 + ((y * 5) - 71))
                            conn.Send("b", 0, x, y, 30);
                        else if (e)
                        {
                            conn.Send("b", 0, x, y, 459);
                            System.Threading.Thread.Sleep(10);
                            conn.Send("b", 1, x, y, 507);
                        }
                        else
                        {
                            if (y >= 170 && RNG.Next(1, 176 - y) == 1)
                                conn.Send("b", 0, x, y, 20);
                            else
                                conn.Send("b", 0, x, y, 16);
                        }
                    }
                    else
                    {
                        int temp = RNG.Next(0, 13888);
                        if (temp == 1)
                            conn.Send("b", 0, x, y, 71);
                        else if (temp < 25 + (y - 71))
                            conn.Send("b", 0, x, y, 163);
                        else if (temp < 111 + ((y * 1.25) - 71))
                            conn.Send("b", 0, x, y, 53);
                        else if (temp < 333 + ((y * 1.5) - 71))
                            conn.Send("b", 0, x, y, 1029);
                        else if (temp < 667 + ((y * 1.75) - 71))
                            conn.Send("b", 0, x, y, 1033);
                        else if (temp < 1111 + ((y * 2.0) - 71))
                            conn.Send("b", 0, x, y, 30);
                        else if (e)
                        {
                            conn.Send("b", 0, x, y, 459);
                            System.Threading.Thread.Sleep(10);
                            conn.Send("b", 1, x, y, 507);
                        }
                        else
                        {
                            if (y >= 170 && RNG.Next(1, 176 - y) == 1)
                                conn.Send("b", 0, x, y, 20);
                            else
                                conn.Send("b", 0, x, y, 16);
                        }
                    }
                }
                else if (y >= 176 && y <= 250)
                {
                    int temp = RNG.Next(0, 10625);
                    if (temp == 1)
                        conn.Send("b", 0, x, y, 71);
                    else if (temp < 25 + (y - 176))
                        conn.Send("b", 0, x, y, 94);
                    else if (temp < 75 + (y - 176))
                        conn.Send("b", 0, x, y, 54);
                    else if (temp < 150 + (y - 176))
                        conn.Send("b", 0, x, y, 57);
                    else if (temp < 250 + (y - 176))
                        conn.Send("b", 0, x, y, 1024);
                    else if (temp < 375 + (y - 176))
                        conn.Send("b", 0, x, y, 29);
                    else if (temp < 525 + (y - 176))
                        conn.Send("b", 0, x, y, 181);
                    else if (temp < 675 + (y - 176))
                        conn.Send("b", 0, x, y, 1033);
                    else if (temp < 850 + (y - 176))
                        conn.Send("b", 0, x, y, 1029);
                    else if (e)
                    {
                        conn.Send("b", 0, x, y, 459);
                        System.Threading.Thread.Sleep(10);
                        conn.Send("b", 1, x, y, 511);
                    }
                    else
                    {
                        if (y >= 245 && RNG.Next(1, 251 - y) == 1)
                            conn.Send("b", 0, x, y, 1022);
                        else
                            conn.Send("b", 0, x, y, 20);
                    }
                }
                else if (y >= 251 && y <= 325)
                {
                    int temp = RNG.Next(0, 17500);
                    if (temp == 1)
                    {
                        conn.Send("b", 0, x, y, 71);
                    }
                    else if (temp < 10 + (y - 251))
                        conn.Send("b", 0, x, y, 82);
                    else if (temp < 25 + (y - 251))
                        conn.Send("b", 0, x, y, 94);
                    else if (temp < 50 + (y - 251))
                        conn.Send("b", 0, x, y, 87);
                    else if (temp < 100 + (y - 251))
                        conn.Send("b", 0, x, y, 56);
                    else if (temp < 175 + (y - 251))
                        conn.Send("b", 0, x, y, 54);
                    else if (temp < 275 + (y - 251))
                        conn.Send("b", 0, x, y, 1034);
                    else if (temp < 400 + (y - 251))
                        conn.Send("b", 0, x, y, 1070);
                    else if (temp < 550 + (y - 251))
                        conn.Send("b", 0, x, y, 31);
                    else if (temp < 725 + (y - 251))
                        conn.Send("b", 0, x, y, 1024);
                    else if (temp < 925 + (y - 251))
                        conn.Send("b", 0, x, y, 181);
                    else if (temp < 1150 + (y - 251))
                        conn.Send("b", 0, x, y, 1033);
                    else if (temp < 1400 + (y - 251))
                        conn.Send("b", 0, x, y, 29);
                    else if (e)
                    {
                        conn.Send("b", 0, x, y, 459);
                        System.Threading.Thread.Sleep(10);
                        conn.Send("b", 1, x, y, 646);
                    }
                    else
                    {
                        if (y >= 320 && RNG.Next(1, 326 - y) == 1)
                            conn.Send("b", 0, x, y, 18);
                        else
                            conn.Send("b", 0, x, y, 1022);
                    }
                }
                else if (y >= 326 && y <= 398)
                {
                    int temp = RNG.Next(0, 10625);
                    if (temp == 1)
                        conn.Send("b", 0, x, y, 71);
                    else if (temp < 25 + (y - 326))
                        conn.Send("b", 0, x, y, 82);
                    else if (temp < 75 + (y - 326))
                        conn.Send("b", 0, x, y, 1019);
                    else if (temp < 150 + (y - 326))
                        conn.Send("b", 0, x, y, 55);
                    else if (temp < 250 + (y - 326))
                        conn.Send("b", 0, x, y, 1070);
                    else if (temp < 375 + (y - 326))
                        conn.Send("b", 0, x, y, 1024);
                    else if (temp < 525 + (y - 326))
                        conn.Send("b", 0, x, y, 181);
                    else if (temp < 675 + (y - 326))
                        conn.Send("b", 0, x, y, 1033);
                    else if (temp < 850 + (y - 326))
                        conn.Send("b", 0, x, y, 87);
                    else if (e)
                    {
                        conn.Send("b", 0, x, y, 459);
                        System.Threading.Thread.Sleep(10);
                        conn.Send("b", 1, x, y, 509);
                    }
                    else
                        conn.Send("b", 0, x, y, 18);
                }
                else
                    conn.Send("b", 0, x, y, 12);
                blocksGenerated[0]++;
                blocksGenerated[1]++;

                if (blocksGenerated[0] == Convert.ToInt32(Math.Floor(blocksGenerated[2] * .5)))
                    conn.Send("say", "[DigBot] " + blocksGenerated[0] + "/" + blocksGenerated[2] + " blocks generated.");
                if (blocksGenerated[0] == Convert.ToInt32(Math.Floor(blocksGenerated[2] * .75)))
                    conn.Send("say", "[DigBot] " + blocksGenerated[0] + "/" + blocksGenerated[2] + " blocks generated.");
                if (blocksGenerated[0] == Convert.ToInt32(Math.Floor(blocksGenerated[2] * .9)))
                    conn.Send("say", "[DigBot] " + blocksGenerated[0] + "/" + blocksGenerated[2] + " blocks generated. Collaspe imminent.");
                if (blocksGenerated[0] >= blocksGenerated[2])
                    tutorialMessage(item.name, 101, true);
            }
        }

        static int calculatePosition(int x, int y)
        {
            return (x + ((y - 1) * 200));
        }
        static int calculatePickUpPrice(int lvl)
        {
            if (lvl <= 9)
                return RoundDown(Convert.ToInt32(Math.Ceiling(500f * lvl * (Math.Pow(1.031, lvl))) - 15));
            else
                return RoundDown(Convert.ToInt32(Math.Ceiling(500f * lvl * (Math.Pow(1.036, lvl))) - 15));
        }

        static void digtimer_tick(object obj)
        {
            removal.Clear();
            minecheck = justmine;
            justmine.Clear();
            /*foreach (KeyValuePair<int, DateTime> pair in minecheck)
            {
                string x = ((DateTime.Now - pair.Value).TotalSeconds).ToString();
                var item = userstats.FirstOrDefault(o => o.userid == pair.Key);
                if (Convert.ToDouble(x) > (0.1 - (item.picklvl * 0.01))) //Time is mesured in SECONDS
                    removal.Add(pair.Key);
            }
            foreach (int num in removal)
            {
                justmine.Remove(num);
            }*/
        }

        static void shoptimer_tick(object obj)
        {
            removalshop.Clear();
            shopcheck = justshop;
            foreach (KeyValuePair<int, DateTime> pair in shopcheck)
            {
                string x = ((DateTime.Now - pair.Value).TotalSeconds).ToString();
                var item = userstats.FirstOrDefault(o => o.userid == pair.Key);
                if (Convert.ToDouble(x) > 1.0f) //Time is mesured in SECONDS
                    removalshop.Add(pair.Key);
            }
            foreach (int num in removalshop)
            {
                justshop.Remove(num);
            }
        }

        static void tutorialMessage(string username, int messageId, bool ignoreSpam)
        {
            var item = userstats.FirstOrDefault(o => o.name == username);
            //Console.WriteLine(item.mission);
            if (!item.cannotusetutorial || ignoreSpam)
            {
                if (messageId == -1 || messageId == 0)
                {
                    new Thread(() =>
                    {
                        Thread.CurrentThread.IsBackground = true;
                        item.mission = 0;
                        item.cannotusetutorial = true;
                        System.Threading.Thread.Sleep(1000);
                        conn.Send("say", "/pm " + username + " [DigBot] You have started the tutorial.");
                        System.Threading.Thread.Sleep(2000);
                        conn.Send("say", "/pm " + username + " [DigBot] Move to the large field in the middle of the map.");
                        item.cannotusetutorial = false;
                    }).Start();
                    //System.Threading.Thread.Sleep(3500);

                }
                if (messageId == 1)
                {
                    new Thread(() =>
                    {
                        Thread.CurrentThread.IsBackground = true;
                        item.cannotusetutorial = true;
                        System.Threading.Thread.Sleep(1000);
                        conn.Send("say", "/pm " + username + " [DigBot] Start by mining the dirt.");
                        System.Threading.Thread.Sleep(2000);
                        conn.Send("say", "/pm " + username + " [DigBot] To mine, tap rapidly on a block using WASD or the arrow keys.");
                        item.cannotusetutorial = false;
                    }).Start();
                    //System.Threading.Thread.Sleep(5000);
                }
                if (messageId == 2)
                {
                    new Thread(() =>
                    {
                        Thread.CurrentThread.IsBackground = true;
                        item.cannotusetutorial = true;
                        System.Threading.Thread.Sleep(1000);
                        conn.Send("say", "/pm " + username + " [DigBot] You now know how to mine dirt.");
                        System.Threading.Thread.Sleep(1500);
                        conn.Send("say", "/pm " + username + " [DigBot] To continue, mine into an area that has not been mined.");
                        item.cannotusetutorial = false;
                    }).Start();

                }
                if (messageId == 3)
                {
                    new Thread(() =>
                    {

                        Thread.CurrentThread.IsBackground = true;
                        item.cannotusetutorial = true;
                        System.Threading.Thread.Sleep(1000);
                        conn.Send("say", "/pm " + username + " [DigBot] The orange ore you found is copper.");
                        System.Threading.Thread.Sleep(2500);
                        conn.Send("say", "/pm " + username + " [DigBot] Copper takes longer to mine than dirt.");
                        System.Threading.Thread.Sleep(2500);
                        conn.Send("say", "/pm " + username + " [DigBot] Mine the copper to finish the mining tutorial.");
                        item.cannotusetutorial = false;
                    }).Start();
                }
                if (messageId == 4 || messageId == 5)
                {
                    new Thread(() =>
                    {
                        Thread.CurrentThread.IsBackground = true;
                        item.cannotusetutorial = true;

                        System.Threading.Thread.Sleep(1000);
                        conn.Send("say", "/pm " + username + " [DigBot] You have finished the tutorial.");
                        System.Threading.Thread.Sleep(2333);
                        conn.Send("say", "/pm " + username + " [DigBot] Say !ore to see your ores.");
                        System.Threading.Thread.Sleep(5000);
                        conn.Send("say", "/pm " + username + " [DigBot] Say !stats to see your progress.");
                        item.cannotusetutorial = false;
                    }).Start();
                }
                if (messageId == 6)
                {
                    new Thread(() =>
                    {
                        Thread.CurrentThread.IsBackground = true;
                        item.cannotusetutorial = true;

                        System.Threading.Thread.Sleep(1000);
                        conn.Send("say", "/pm " + username + " [DigBot] This is the Ore Refinery.");
                        System.Threading.Thread.Sleep(2333);
                        conn.Send("say", "/pm " + username + " [DigBot] Tblala .");
                        item.cannotusetutorial = false;
                    }).Start();
                }
                if (messageId == 100)
                {
                    new Thread(() =>
                    {
                        Thread.CurrentThread.IsBackground = true;
                        item.cannotusetutorial = true;
                        System.Threading.Thread.Sleep(2000);
                        conn.Send("say", "/pm " + username + " [DigBot] Commands: !stats, !inspect (inspects blocks around you), !inventory, !brickcount, !tutorial");
                        System.Threading.Thread.Sleep(3000);
                        conn.Send("say", "/pm " + username + " [DigBot] Say !tutorial for a tutorial.");
                        item.cannotusetutorial = false;
                    }).Start();
                }
                if (messageId == 101)
                {
                    new Thread(() =>
                    {
                        Thread.CurrentThread.IsBackground = true;
                        System.Threading.Thread.Sleep(500);
                        conn.Send("say", "/pm " + username + " [DigBot] The underground will collaspe in one minute.");
                        System.Threading.Thread.Sleep(30000);
                        conn.Send("say", "/pm " + username + " [DigBot] The underground will collaspe in thirty seconds.");
                        System.Threading.Thread.Sleep(30000);
                        conn.Send("say", "/pm " + username + " [DigBot] The underground is collasping!");
                        System.Threading.Thread.Sleep(2000);
                        conn.Send("say", "/loadlevel");
                        blocksGenerated[0] = 0;
                    }).Start();
                }
                if (messageId == 102)
                {
                    new Thread(() =>
                    {
                        Thread.CurrentThread.IsBackground = true;
                        System.Threading.Thread.Sleep(250);
                        conn.Send("say", "/pm " + username + " [DigBot] Your RadSuit broke! Watch out when mining radioactive materials or lava.");
                    }).Start();
                }
            }
        }

        static void oreowner_tick(object obj)
        {
            try
            {
                List<int> removaloreowner = new List<int>();
                List<oreownerdata> orecheck = new List<oreownerdata>();
                removaloreowner.Clear();
                orecheck = oreownercheck;
                foreach (oreownerdata user in orecheck)
                {
                    string x = ((DateTime.Now - user.time).TotalSeconds).ToString();
                    if (Convert.ToDouble(x) > 5.0f) //Time is mesured in SECONDS
                        removaloreowner.Add(user.userid);
                }
                foreach (int num in removaloreowner)
                {
                    oreownercheck.Remove(oreownercheck.FirstOrDefault(o => o.userid == num));
                }
            }
            catch (Exception e) { Console.WriteLine("Error in 'oreowner_tick'! Error: " + e); }
        }

        static void poisontimer_tick(object obj)
        {
            try
            {
                for (int i = 0; i < userstats.Count(); i++)
                    if (userstats[i].radpoison > 0)
                        userstats[i].radpoison--;
            }
            catch (Exception e) { Console.WriteLine("Error in 'poisontimer_tick'! Error: " + e); }
        }

        static void autosave_tick(object obj)
        {
            try
            {
                foreach (plyrstat item in userstats)
                {
                    #region oldSave
                    /*string userFileName = item.name + ".txt";
                    string fullPath = @"C:\Users\Fastmapler\Desktop\eebotdata\savedata\" + userFileName;
                    string[] lines = File.ReadAllLines(fullPath);
                    int digStartIndex = Array.FindIndex(lines, row => row.Contains("START_DIGBOT"));
                    int generalStartIndex = Array.FindIndex(lines, row => row.Contains("START_GENERAL"));
                    lines[digStartIndex + 1] = item.picklvl.ToString();
                    lines[digStartIndex + 2] = item.picklife.ToString();
                    lines[digStartIndex + 3] = item.gold.ToString();
                    lines[digStartIndex + 4] = item.dirt.ToString();
                    for (int i = 0; i < item.oreInvent.Length; i++)
                        lines[digStartIndex + i + 5] = item.oreInvent[i].ToString();
                    //lines[digStartIndex + item.oreInvent.Length + 5] = "START_DIGBOT_ITEMS";
                    File.WriteAllLines(fullPath, EMPTY_STR_LIST);
                    File.WriteAllLines(fullPath, lines);*/
                    #endregion

                    string userFileName = item.name + ".txt";
                    string fullPath = @"C:\Users\Fastmapler\Desktop\eebotdata\savedata\" + userFileName;
                    string[] lines = File.ReadAllLines(fullPath).Concat(new string[99]).ToArray();
                    int digStartIndex = Array.FindIndex(lines, row => row.Contains("START_DIGBOT"));
                    int generalStartIndex = Array.FindIndex(lines, row => row.Contains("START_GENERAL"));
                    lines[digStartIndex + 1] = item.picklvl.ToString();
                    lines[digStartIndex + 2] = item.picklife.ToString();
                    lines[digStartIndex + 3] = item.gold.ToString();
                    lines[digStartIndex + 4] = item.dirt.ToString();
                    for (int i = 0; i < item.oreInvent.Length; i++)
                        lines[digStartIndex + i + 5] = item.oreInvent[i].ToString();
                    for (int i = 0; i < item.seenOre.Length; i++)
                        lines[digStartIndex + i + +item.seenOre.Length + 5] = item.seenOre[i].ToString();
                    lines[digStartIndex + item.seenOre.Length + 5] = item.radlvl.ToString();
                    lines[digStartIndex + item.seenOre.Length + 6] = item.radlife.ToString();
                    lines[digStartIndex + item.seenOre.Length + 7] = item.mission.ToString();
                    //lines[digStartIndex + item.oreInvent.Length + 5] = "START_DIGBOT_ITEMS";
                    lines = lines.Where(x => !string.IsNullOrEmpty(x)).ToArray();
                    File.WriteAllLines(fullPath, EMPTY_STR_LIST);
                    File.WriteAllLines(fullPath, lines);
                }
                conn.Send("say", "[DigBot] Player autosave successful.");
            }
            catch (Exception e)
            {
                Console.WriteLine("Error in 'autosave_tick'! Error: " + e);
                //conn.Send("say", "[DigBot] Player autosave failed!");
            }
        }

        static void multipliertimer_tick(object obj)
        {
            if (oreMultiTime > 0)
            {
                oreMultiTime--;
                if (oreMultiTime % 60 == 0 && oreMultiTime != 60)
                    conn.Send("say", String.Format("[Digbot] x{0} ore multiplier ends in {1} minutes.", oreMultiplier, oreMultiTime / 60));
                else if (oreMultiTime % 60 == 0 && oreMultiTime == 60)
                    conn.Send("say", String.Format("[Digbot] x{0} ore multiplier ends in 1 minute!", oreMultiplier));
                else if (oreMultiTime == 0)
                {
                    conn.Send("say", String.Format("[Digbot] x{0} ore multiplier has ended.", oreMultiplier));
                    oreMultiplier = 1;
                }
            }
        }

        static void poisonPlayer(int playerid, int poison)
        {
            var item = userstats.FirstOrDefault(o => o.userid == playerid);
            if (item.radlife < 1)
            {
                if (!item.posioningwarning)
                {
                    item.posioningwarning = true;
                    conn.Send("say", "/pm " + item.name + " [DigBot] Warning! You are mining a radioactive object. Dying from this will result in severe conequences!");
                }
                if (RNG.Next(0, 10000) <= item.radpoison && item.radpoison > 50)
                {
                    conn.Send("say", "/kill " + item.name);
                    System.Threading.Thread.Sleep(100);
                    conn.Send("say", "/pm " + item.name + " [DigBot] You died to radiation posioning and lost one pickaxe level...");
                    if (item.picklvl > 1)
                        item.picklvl--;
                    item.radpoison = 0;
                }
                item.radpoison += poison;
            }
        }

        static int RoundUp(int toRound)
        {
            return (10 - toRound % 10) + toRound;
        }

        static int RoundDown(int toRound)
        {
            return toRound - toRound % 10;
        }
    }

    public static class InitParse
    {
        public static DataChunk[] Parse(Message m)
        {
            if (m == null) throw new ArgumentNullException("m");
            if (m.Type != "init" && m.Type != "reset") throw new ArgumentException("Invalid message type.", "m");

            // Get world data
            var p = 0u;
            var data = new Stack<object>();
            while (m[p++] as string != "ws") { }
            while (m[p] as string != "we") { data.Push(m[p++]); }

            // Parse world data
            var chunks = new List<DataChunk>();
            while (data.Count > 0)
            {
                var args = new Stack<object>();
                while (!(data.Peek() is byte[]))
                    args.Push(data.Pop());

                var ys = (byte[])data.Pop();
                var xs = (byte[])data.Pop();
                var layer = (int)data.Pop();
                var type = (uint)data.Pop();

                chunks.Add(new DataChunk(layer, type, xs, ys, args.ToArray()));
            }

            return chunks.ToArray();
        }
    }

    public class DataChunk
    {
        public int Layer { get; set; }
        public uint Type { get; set; }
        public Point[] Locations { get; set; }
        public object[] Args { get; set; }

        public DataChunk(int layer, uint type, byte[] xs, byte[] ys, object[] args)
        {
            this.Layer = layer;
            this.Type = type;
            this.Args = args;
            this.Locations = GetLocations(xs, ys);
        }

        private static Point[] GetLocations(byte[] xs, byte[] ys)
        {
            var points = new List<Point>();
            for (var i = 0; i < xs.Length; i += 2)
                points.Add(new Point(
                    (xs[i] << 8) | xs[i + 1],
                    (ys[i] << 8) | ys[i + 1]));
            return points.ToArray();
        }
    }

    public struct Point
    {
        public int X { get; set; }
        public int Y { get; set; }

        public Point(int x, int y)
            : this()
        {
            this.X = x;
            this.Y = y;
        }
    }
}