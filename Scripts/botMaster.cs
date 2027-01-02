using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Threading;
using Unity.VisualScripting;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Xml.Linq;
using System.Net.NetworkInformation;
using Photon.Pun;
using System.Linq;
using System.IO;
using System.Text;
using static BotHelperFunctions;
using UnityEngine.SceneManagement;
using Newtonsoft.Json;

public class botMaster : MonoBehaviour
{
    public GameObject board2;
    public GameObject boardWrapper;
    public GameObject checkmateUI;
    public HelperFunctions helper;
    public AudioSource thinkingBotII;
    public AudioSource[] bothovenAudio;
    public AudioSource trackFinish;
    public AudioSource worldRecord;
    public int timeForPenalty;
    public bool botmaniaActive = false;
    private string botmaniaPath = Application.dataPath + "/Resources/CarterBots/botmaniaLBOfficial.json";
    //private string botmaniaPath = @"C:/Users/fuzzy/Wacky Chess/Assets/Resources/botmaniaLB.json";
    //public string botmaniaPath = @"C:/Users/Jay/Wacky Chess/Assets/Resources/CarterBots/botmaniaLBOfficial.json";
    public int trackIndex;
    GameLogger logger = new GameLogger();

    BotTemplate botWhite;
    BotTemplate botBlack;

    BotTeam teamWhite;
    BotTeam teamBlack;
    bool started = false;

    static string SEASON_NAME;

    BotGameStatus bgs = new BotGameStatus();

    IEnumerator Start()
    {
        // Tournament
        //Change this to true to run a tournament with random bots
        //This will only work for my bots, if you want to change that you can comment out
        //List<string> randomBots = nonResettables.get8RandomBots();
        //and replace it with
        //List<string> randomBots = new List<string>{"fsaf", "asd", "asdad", "asdasd", "asdad", "asda", "asdad", "ads"};

        nonResettables.isBotTournament = false;
        nonResettables.isDuos = false;
        SEASON_NAME = "SEASON10";
        nonResettables.playAudio = true;
        nonResettables.logMatch = false;
        botmaniaActive = false;
        nonResettables.ruleset = "Wacky";
        nonResettables.postElo = false;
        timeForPenalty = 5000; //This is in milliseconds.
        nonResettables.checkmateWaitTime = 5f;

        if (nonResettables.isBotTournament && !nonResettables.isDuos && !SEASON_NAME.Contains("Marathon"))
        {
            if (nonResettables.botTournament == null)
            {
                List<string> forceNames = new List<string>
                {
                    "BotsUniversal",
                    "Balbotro"
                };

                List<string> randomBots = nonResettables.getXRandomBots(forceNames, "Jaden", 8);

                List<string> div1 = new List<string>
                {
                    Bots.BotniaAndHerzebotvina,
                    Bots.BotThatDoesStuff,
                    Bots.ThinkingBot,
                    Bots.OnePointFiveMoveBot,
                    Bots.Botkrieg,
                    Bots.Egbot,
                    Bots.KamikazeBot,
                    Bots.ThinkingBotII,
                };

                List<string> div2 = new List<string>
                {
                    Bots.TwoMoveBot,
                    Bots.BotWithAClock,
                    Bots.LaserBot,
                    Bots.BotByTheBook,
                    Bots.NearsightedBot,
                    Bots.ColinMcBot,
                    Bots.WeightingBot,
                    Bots.ChatterBot,
                };

                List<string> div3 = new List<string>
                {
                    Bots.G2EBot,
                    Bots.BotsAndLadders,
                    Bots.MercenaryBot,
                    Bots.EqualityBot,
                    Bots.MigratingBot,
                    Bots.BottusMaximus,
                    Bots.SelfAbsorbedBot,
                    Bots.BotWithAPlot,
                };

                List<string> div4 = new List<string>
                {
                    Bots.OneMoveBot,
                    Bots.Abilibot,
                    Bots.Bot618,
                    Bots.LazyBot,
                    Bots.BotsLimited,
                    Bots.ChristopherColumbot,
                    Bots.SavageBeastBot,
                    Bots.Bloodbot,
                };
                /*
                List<string> div5 = new List<string>
                {
                    Bots.ShieldBot,
                    Bots.GamblingBot,
                    Bots.MarchingBot,
                    Bots.AssassinBot,
                    Bots.RandomBot,
                    Bots.FiveXRandomBot,
                    Bots.BOTential,
                    Bots.NegativeOneMoveBot,
                };

                List<string> div6 = new List<string>
                {
                    Bots.LazyBot,
                    Bots.RandomBot,
                    Bots.Lobotomy,
                    Bots.BotRoss,
                    Bots.ShieldBot,
                    Bots.Bothoven,
                    Bots.AdventurousKingBot,
                    Bots.IdiotBot,
                };
                */
                List<string> div7 = new List<string>
                {
                    Bots.BotDefender,
                    Bots.RestrictorBot,
                    Bots.HitmanBot,
                    Bots.BalanceBot,
                    Bots.VirusBot,
                    Bots.BattleBot,
                    Bots.OnePieceRandomBot,
                    Bots.SpeedrunnerBot,
                };

                List<string> div8 = new List<string>
                {
                    Bots.BottusMinimus,
                    Bots.FarsightedBot,
                    Bots.Both,
                    Bots.Coinbot,
                    Bots.BlindAsABot,
                    Bots.BotsUnited,
                    Bots.AbsobotZero,
                    Bots.FiveXRandomBot,
                };


                List<string> div9 = new List<string>
                {
                    Bots.Botgrabber,
                    Bots.CountingBot,
                    Bots.Botfish,
                    Bots.InequalityBot,
                    Bots.IdiotBot,
                    Bots.BOTential,
                    Bots.BerserkerBot,
                    Bots.RandomBot,
                };
                
                List<string> div10 = new List<string>
                {
                    Bots.NegativeOneMoveBot,
                    Bots.AmazeingBot,
                    Bots.Bottom,
                    Bots.AdventurousKingBot,
                    Bots.SicklyBotChild,
                    Bots.BotRoss,
                    Bots.Bothoven,
                    Bots.Lobotomy,
                };


                StringBuilder sb = new StringBuilder();
                foreach (string bot in randomBots)
                {
                    sb.Append(bot + " ");
                }
                Debug.Log("Starting Tournament With: " + sb);
                gameOver = false;

                //nonResettables.botTournament = new BotTournament(randomBots[0], randomBots[1], randomBots[2], randomBots[3], randomBots[4], randomBots[5], randomBots[6], randomBots[7], true);

                //Div 1, 5-6
                //nonResettables.botTournament = new BotTournament(div1[0], div1[1], div1[2], div1[3], div1[4], div1[5], div1[6], div1[7], false);
                //nonResettables.botTournament = new BotTournament(div5[0], div5[1], div5[2], div5[3], div5[4], div5[5], div5[6], div5[7], false);
                //nonResettables.botTournament = new BotTournament(div6[0], div6[1], div6[2], div6[3], div6[4], div6[5], div6[6], div6[7], false);

                //Div 2-4, 7-10
                //nonResettables.botTournament = new BotTournament(div2[0], div2[1], div2[2], div2[3], div2[4], div2[5], div2[6], div2[7], false);
                nonResettables.botTournament = new BotTournament(div3[0], div3[1], div3[2], div3[3], div3[4], div3[5], div3[6], div3[7], false);
                //nonResettables.botTournament = new BotTournament(div4[0], div4[1], div4[2], div4[3], div4[4], div4[5], div4[6], div4[7], false);
                //nonResettables.botTournament = new BotTournament(div7[0], div7[1], div7[2], div7[3], div7[4], div7[5], div7[6], div7[7], false);
                //nonResettables.botTournament = new BotTournament(div8[0], div8[1], div8[2], div8[3], div8[4], div8[5], div8[6], div8[7], false);
                //nonResettables.botTournament = new BotTournament(div9[0], div9[1], div9[2], div9[3], div9[4], div9[5], div9[6], div9[7], false);
                //nonResettables.botTournament = new BotTournament(div10[0], div10[1], div10[2], div10[3], div10[4], div10[5], div10[6], div10[7], false);
            }

            var bots = nonResettables.botTournament.nextGame();

            if (bots.botWhite == "")
            {
                gameOver = true;
                yield break;
            }

            Type botWhiteType = Type.GetType(bots.botWhite + ", Assembly-CSharp");
            Type botBlackType = Type.GetType(bots.botBlack + ", Assembly-CSharp");

            if (botWhiteType == null || botBlackType == null)
            {
                gameOver = true;
                yield break;
            }

            if (!gameOver)
            {
                botWhite = (BotTemplate)Activator.CreateInstance(botWhiteType, 1);

                botBlack = (BotTemplate)Activator.CreateInstance(botBlackType, -1);
            }
        }
        else if (nonResettables.isBotTournament && nonResettables.isDuos)
        {
            if (nonResettables.botTournamentDuos == null)
            {
                List<BotTeam> teams = new List<BotTeam> {
                    new BotTeam(Bots.BotDefender, Bots.FiveXRandomBot)
                    , new BotTeam(Bots.OnePointFiveMoveBot, Bots.BOTential)
                    , new BotTeam(Bots.AmazeingBot, Bots.VirusBot)
                    , new BotTeam(Bots.BotWithAPlot, Bots. MigratingBot)
                    , new BotTeam(Bots.BottusMaximus, Bots. SicklyBotChild)
                    , new BotTeam(Bots.NegativeOneMoveBot, Bots.RandomBot)
                    , new BotTeam(Bots.CountingBot, Bots.BalanceBot)
                    , new BotTeam(Bots.MarchingBot, Bots.GamblingBot)
                    , new BotTeam(Bots.ThinkingBotII, Bots.NearsightedBot)
                    , new BotTeam(Bots.TwoMoveBot, Bots.BotniaAndHerzebotvina)
                    , new BotTeam(Bots.ThinkingBot, Bots.YOLOBot)
                    , new BotTeam(Bots.BerserkerBot, Bots.Abilibot)
                    , new BotTeam(Bots.Lobotomy, Bots.EqualityBot)
                    , new BotTeam(Bots.MercenaryBot, Bots.BotByTheBook)
                    , new BotTeam(Bots.Bloodbot, Bots.Egbot)
                    , new BotTeam(Bots.LazyBot, Bots.IdiotBot)
                    , new BotTeam(Bots.BotsUnited, Bots.OnePieceRandomBot)
                    , new BotTeam(Bots.AssassinBot, Bots.AggroBot)
                    , new BotTeam(Bots.SavageBeastBot, Bots.Bottom)
                    , new BotTeam(Bots.HitmanBot, Bots.BotRoss)
                    , new BotTeam(Bots.Botfish, Bots.Coinbot)
                    , new BotTeam(Bots.Botgrabber, Bots.AdventurousKingBot)
                    , new BotTeam(Bots.InequalityBot, Bots.SelfAbsorbedBot)
                    , new BotTeam(Bots.OneMoveBot, Bots.BotThatDoesStuff)
                    , new BotTeam(Bots.BlindAsABot, Bots.LaserBot)
                    , new BotTeam(Bots.WeightingBot, Bots.Botkrieg)
                    , new BotTeam(Bots.ChristopherColumbot, Bots.SpeedrunnerBot)
                    , new BotTeam(Bots.BotWithAClock, Bots.ColinMcBot)
                    , new BotTeam(Bots.G2EBot, Bots.PawnBot)
                    , new BotTeam(Bots.ShieldBot, Bots.Bothoven)
                    , new BotTeam(Bots.RestrictorBot, Bots.Both)
                    , new BotTeam(Bots.Bot618, Bots.KamikazeBot)
                };
                nonResettables.botTournamentDuos = new BotTournamentDuos(teams);
            }

            var bots = nonResettables.botTournamentDuos.nextGame();

            if (bots.teamWhite == null)
            {
                gameOver = true;
                yield break;
            }

            Type botWhiteTypeA = Type.GetType(bots.teamWhite.botA + ", Assembly-CSharp");
            Type botWhiteTypeB = Type.GetType(bots.teamWhite.botB + ", Assembly-CSharp");
            Type botBlackTypeA = Type.GetType(bots.teamBlack.botA + ", Assembly-CSharp");
            Type botBlackTypeB = Type.GetType(bots.teamBlack.botB + ", Assembly-CSharp");

            if (botWhiteTypeA == null || botBlackTypeA == null || botWhiteTypeB == null || botBlackTypeB == null)
            {
                gameOver = true;
                yield break;
            }

            if (!gameOver)
            {
                bots.teamWhite.botAInstance = (BotTemplate)Activator.CreateInstance(botWhiteTypeA, 1);
                bots.teamWhite.botBInstance = (BotTemplate)Activator.CreateInstance(botWhiteTypeB, 1);

                bots.teamBlack.botAInstance = (BotTemplate)Activator.CreateInstance(botBlackTypeA, -1);
                bots.teamBlack.botBInstance = (BotTemplate)Activator.CreateInstance(botBlackTypeB, -1);
            }

            teamWhite = bots.teamWhite;
            teamBlack = bots.teamBlack;

            botWhite = bots.teamWhite.botAInstance;
            botBlack = bots.teamBlack.botAInstance;
        }
        else if (nonResettables.isBotTournament && SEASON_NAME.Contains("Marathon"))
        {
            string[] match = HelperFunctions.getRandomMarathonMatch("S1");

            if (match != null)
            {
                string botOne = match[0];
                string botTwo = match[1];
                string ruleset = match[2];

                nonResettables.ruleset = ruleset;

                int rand = globalDefs.globalRand.Next(1, 3);

                Type botOneType = Type.GetType(botOne + ", Assembly-CSharp");
                Type botTwoType = Type.GetType(botTwo + ", Assembly-CSharp");

                if (botOneType == null || botTwoType == null)
                {
                    gameOver = true;
                    yield break;
                }

                if (!gameOver)
                {
                    botWhite = (BotTemplate)Activator.CreateInstance(botOneType, 1);

                    botBlack = (BotTemplate)Activator.CreateInstance(botTwoType, -1);
                }

                if (rand == 1)
                {
                    botWhite = (BotTemplate)Activator.CreateInstance(botOneType, 1);
                    botBlack = (BotTemplate)Activator.CreateInstance(botTwoType, -1);
                }
                else
                {
                    botWhite = (BotTemplate)Activator.CreateInstance(botTwoType, 1);
                    botBlack = (BotTemplate)Activator.CreateInstance(botOneType, -1);
                }
            }
        }

        if (!gameOver)
        {
            gameData.playMode = "BotvBot";
            gameData.turn = 1;
            gameData.board = board2;

            if (!nonResettables.isBotTournament)
            {
                //Replace these with your bots if it is a tournament
                botWhite = new Nothoven(1);
                botBlack = new Bothoven(-1);

                // For WCSingle
                /*int rand = globalDefs.globalRand.Next(1, 3);
                if (rand == 1)
                {
                    botWhite = new BotsUniversal(1);
                    botBlack = new BotsLimited(-1);
                }
                else
                {
                    botWhite = new BotsLimited(1); 
                    botBlack = new BotsUniversal(-1);
                }*/
                
            }

            if ((nonResettables.isBotTournament && !nonResettables.isDuos) || !nonResettables.isBotTournament)
            {
                gameData.botWhite = botWhite;
                gameData.botBlack = botBlack;
            }
            else if (nonResettables.isBotTournament && nonResettables.isDuos)
            {
                gameData.botWhite = teamWhite.botAInstance;
                gameData.botBlack = teamBlack.botAInstance;
            }

            gameData.teamBlack = teamBlack;
            gameData.teamWhite = teamWhite;

            helper.panel.Initialize();

            gameData.helper = helper;

            if ((nonResettables.isBotTournament && !nonResettables.isDuos) || !nonResettables.isBotTournament)
            {
                bgs.white = botWhite.name;
                bgs.black = botBlack.name;
            }
            else if (nonResettables.isBotTournament && nonResettables.isDuos)
            {
                bgs.white = teamWhite.botAInstance + " & " + teamWhite.botBInstance;
                bgs.black = teamBlack.botAInstance + " & " + teamBlack.botBInstance;
            }

            //Botmania
            if (botmaniaActive)
            {
                System.Random rnd_ = new System.Random();
                trackIndex = rnd_.Next(1, 11);

                List<coords> track = Botmania.officialTrackW[trackIndex - 1];
                List<coords> trackB = Botmania.officialTrackB[trackIndex - 1];

                botWhite.checkpoints.AddRange(track);
                botBlack.checkpoints.AddRange(trackB);
            }

            gameData.boardGrid = HelperFunctions.initBoardGrid();

            botWhite.choosePieces_();
            botBlack.choosePieces_();

            List<Piece> botWhitePawns;
            List<Piece> botWhiteRooks;
            List<Piece> botWhiteBishops;
            List<Piece> botWhiteKnights;
            List<Piece> botWhiteKing;
            List<Piece> botWhiteQueen;

            List<Piece> botBlackPawns;
            List<Piece> botBlackRooks;
            List<Piece> botBlackBishops;
            List<Piece> botBlackKnights;
            List<Piece> botBlackKing;
            List<Piece> botBlackQueen;

            if (nonResettables.ruleset == "Wacky")
            {
                botWhitePawns = filterPieces("Pawn", botWhite.pieces);
                botWhiteRooks = filterPieces("Rook", botWhite.pieces);
                botWhiteBishops = filterPieces("Bishop", botWhite.pieces);
                botWhiteKnights = filterPieces("Knight", botWhite.pieces);
                botWhiteKing = filterPieces("King", botWhite.pieces);
                botWhiteQueen = filterPieces("Queen", botWhite.pieces);

                botBlackPawns = filterPieces("Pawn", botBlack.pieces);
                botBlackRooks = filterPieces("Rook", botBlack.pieces);
                botBlackBishops = filterPieces("Bishop", botBlack.pieces);
                botBlackKnights = filterPieces("Knight", botBlack.pieces);
                botBlackKing = filterPieces("King", botBlack.pieces);
                botBlackQueen = filterPieces("Queen", botBlack.pieces);
            }
            else if (nonResettables.ruleset == "Fusion")
            {
                botWhitePawns = new List<Piece>
                {
                    getPieceTypeInstance("FusionPawn", 1),
                    getPieceTypeInstance("FusionPawn", 1),
                    getPieceTypeInstance("FusionPawn", 1),
                    getPieceTypeInstance("FusionPawn", 1),
                    getPieceTypeInstance("FusionPawn", 1),
                    getPieceTypeInstance("FusionPawn", 1),
                    getPieceTypeInstance("FusionPawn", 1),
                    getPieceTypeInstance("FusionPawn", 1),
                };

                botWhiteRooks = new List<Piece>
                {
                    getPieceTypeInstance("FusionRook", 1),
                    getPieceTypeInstance("FusionRook", 1),
                };

                botWhiteBishops = new List<Piece>
                {
                    getPieceTypeInstance("FusionBishop", 1),
                    getPieceTypeInstance("FusionBishop", 1),
                };
                botWhiteKnights = new List<Piece>
                {
                    getPieceTypeInstance("FusionKnight", 1),
                    getPieceTypeInstance("FusionKnight", 1),
                };
                botWhiteKing = new List<Piece>
                {
                    getPieceTypeInstance("FusionKing", 1)
                };

                botWhiteQueen = new List<Piece>
                {
                    getPieceTypeInstance("FusionQueen", 1)
                };


                botBlackPawns = new List<Piece>
                {
                    getPieceTypeInstance("FusionPawn", -1),
                    getPieceTypeInstance("FusionPawn", -1),
                    getPieceTypeInstance("FusionPawn", -1),
                    getPieceTypeInstance("FusionPawn", -1),
                    getPieceTypeInstance("FusionPawn", -1),
                    getPieceTypeInstance("FusionPawn", -1),
                    getPieceTypeInstance("FusionPawn", -1),
                    getPieceTypeInstance("FusionPawn", -1),
                };

                botBlackRooks = new List<Piece>
                {
                    getPieceTypeInstance("FusionRook", -1),
                    getPieceTypeInstance("FusionRook", -1),
                };

                botBlackBishops = new List<Piece>
                {
                    getPieceTypeInstance("FusionBishop", -1),
                    getPieceTypeInstance("FusionBishop", -1),
                };
                botBlackKnights = new List<Piece>
                {
                    getPieceTypeInstance("FusionKnight", -1),
                    getPieceTypeInstance("FusionKnight", -1),
                };
                botBlackKing = new List<Piece>
                {
                    getPieceTypeInstance("FusionKing", -1),
                };

                botBlackQueen = new List<Piece>
                {
                    getPieceTypeInstance("FusionQueen", -1),
                };
            }
            else if (nonResettables.ruleset == "Landmine")
            {
                botWhitePawns = new List<Piece>
                {
                    getPieceTypeInstance("LandminePawn", 1),
                    getPieceTypeInstance("LandminePawn", 1),
                    getPieceTypeInstance("LandminePawn", 1),
                    getPieceTypeInstance("LandminePawn", 1),
                    getPieceTypeInstance("LandminePawn", 1),
                    getPieceTypeInstance("LandminePawn", 1),
                    getPieceTypeInstance("LandminePawn", 1),
                    getPieceTypeInstance("LandminePawn", 1),
                };

                botWhiteRooks = new List<Piece>
                {
                    getPieceTypeInstance("LandmineRook", 1),
                    getPieceTypeInstance("LandmineRook", 1),
                };

                botWhiteBishops = new List<Piece>
                {
                    getPieceTypeInstance("LandmineBishop", 1),
                    getPieceTypeInstance("LandmineBishop", 1),
                };
                botWhiteKnights = new List<Piece>
                {
                    getPieceTypeInstance("LandmineKnight", 1),
                    getPieceTypeInstance("LandmineKnight", 1),
                };
                botWhiteKing = new List<Piece>
                {
                    getPieceTypeInstance("LandmineKing", 1)
                };

                botWhiteQueen = new List<Piece>
                {
                    getPieceTypeInstance("LandmineQueen", 1)
                };


                botBlackPawns = new List<Piece>
                {
                    getPieceTypeInstance("LandminePawn", -1),
                    getPieceTypeInstance("LandminePawn", -1),
                    getPieceTypeInstance("LandminePawn", -1),
                    getPieceTypeInstance("LandminePawn", -1),
                    getPieceTypeInstance("LandminePawn", -1),
                    getPieceTypeInstance("LandminePawn", -1),
                    getPieceTypeInstance("LandminePawn", -1),
                    getPieceTypeInstance("LandminePawn", -1),
                };

                botBlackRooks = new List<Piece>
                {
                    getPieceTypeInstance("LandmineRook", -1),
                    getPieceTypeInstance("LandmineRook", -1),
                };

                botBlackBishops = new List<Piece>
                {
                    getPieceTypeInstance("LandmineBishop", -1),
                    getPieceTypeInstance("LandmineBishop", -1),
                };
                botBlackKnights = new List<Piece>
                {
                    getPieceTypeInstance("LandmineKnight", -1),
                    getPieceTypeInstance("LandmineKnight", -1),
                };
                botBlackKing = new List<Piece>
                {
                    getPieceTypeInstance("LandmineKing", -1),
                };

                botBlackQueen = new List<Piece>
                {
                    getPieceTypeInstance("LandmineQueen", -1),
                };
            }
            else if (nonResettables.ruleset == "Atomic")
            {
                botWhitePawns = new List<Piece>
                {
                    getPieceTypeInstance("AtomicPawn", 1),
                    getPieceTypeInstance("AtomicPawn", 1),
                    getPieceTypeInstance("AtomicPawn", 1),
                    getPieceTypeInstance("AtomicPawn", 1),
                    getPieceTypeInstance("AtomicPawn", 1),
                    getPieceTypeInstance("AtomicPawn", 1),
                    getPieceTypeInstance("AtomicPawn", 1),
                    getPieceTypeInstance("AtomicPawn", 1),
                };

                botWhiteRooks = new List<Piece>
                {
                    getPieceTypeInstance("AtomicRook", 1),
                    getPieceTypeInstance("AtomicRook", 1),
                };

                botWhiteBishops = new List<Piece>
                {
                    getPieceTypeInstance("AtomicBishop", 1),
                    getPieceTypeInstance("AtomicBishop", 1),
                };
                botWhiteKnights = new List<Piece>
                {
                    getPieceTypeInstance("AtomicKnight", 1),
                    getPieceTypeInstance("AtomicKnight", 1),
                };
                botWhiteKing = new List<Piece>
                {
                    getPieceTypeInstance("AtomicKing", 1)
                };

                botWhiteQueen = new List<Piece>
                {
                    getPieceTypeInstance("AtomicQueen", 1)
                };


                botBlackPawns = new List<Piece>
                {
                    getPieceTypeInstance("AtomicPawn", -1),
                    getPieceTypeInstance("AtomicPawn", -1),
                    getPieceTypeInstance("AtomicPawn", -1),
                    getPieceTypeInstance("AtomicPawn", -1),
                    getPieceTypeInstance("AtomicPawn", -1),
                    getPieceTypeInstance("AtomicPawn", -1),
                    getPieceTypeInstance("AtomicPawn", -1),
                    getPieceTypeInstance("AtomicPawn", -1),
                };

                botBlackRooks = new List<Piece>
                {
                    getPieceTypeInstance("AtomicRook", -1),
                    getPieceTypeInstance("AtomicRook", -1),
                };

                botBlackBishops = new List<Piece>
                {
                    getPieceTypeInstance("AtomicBishop", -1),
                    getPieceTypeInstance("AtomicBishop", -1),
                };
                botBlackKnights = new List<Piece>
                {
                    getPieceTypeInstance("AtomicKnight", -1),
                    getPieceTypeInstance("AtomicKnight", -1),
                };
                botBlackKing = new List<Piece>
                {
                    getPieceTypeInstance("AtomicKing", -1),
                };

                botBlackQueen = new List<Piece>
                {
                    getPieceTypeInstance("AtomicQueen", -1),
                };
            }
            else if (nonResettables.ruleset == "Reincarnating")
            {

                botWhitePawns = new List<Piece>
                {
                    getPieceTypeInstance("ReincarnatingPawn", 1),
                    getPieceTypeInstance("ReincarnatingPawn", 1),
                    getPieceTypeInstance("ReincarnatingPawn", 1),
                    getPieceTypeInstance("ReincarnatingPawn", 1),
                    getPieceTypeInstance("ReincarnatingPawn", 1),
                    getPieceTypeInstance("ReincarnatingPawn", 1),
                    getPieceTypeInstance("ReincarnatingPawn", 1),
                    getPieceTypeInstance("ReincarnatingPawn", 1),
                };

                botWhiteRooks = new List<Piece>
                {
                    getPieceTypeInstance("ReincarnatingRook", 1),
                    getPieceTypeInstance("ReincarnatingRook", 1),
                };

                botWhiteBishops = new List<Piece>
                {
                    getPieceTypeInstance("ReincarnatingBishop", 1),
                    getPieceTypeInstance("ReincarnatingBishop", 1),
                };
                botWhiteKnights = new List<Piece>
                {
                    getPieceTypeInstance("ReincarnatingKnight", 1),
                    getPieceTypeInstance("ReincarnatingKnight", 1),
                };
                botWhiteKing = new List<Piece>
                {
                    getPieceTypeInstance("King", 1)
                };

                botWhiteQueen = new List<Piece>
                {
                    getPieceTypeInstance("ReincarnatingQueen", 1)
                };


                botBlackPawns = new List<Piece>
                {
                    getPieceTypeInstance("ReincarnatingPawn", -1),
                    getPieceTypeInstance("ReincarnatingPawn", -1),
                    getPieceTypeInstance("ReincarnatingPawn", -1),
                    getPieceTypeInstance("ReincarnatingPawn", -1),
                    getPieceTypeInstance("ReincarnatingPawn", -1),
                    getPieceTypeInstance("ReincarnatingPawn", -1),
                    getPieceTypeInstance("ReincarnatingPawn", -1),
                    getPieceTypeInstance("ReincarnatingPawn", -1),
                };

                botBlackRooks = new List<Piece>
                {
                    getPieceTypeInstance("ReincarnatingRook", -1),
                    getPieceTypeInstance("ReincarnatingRook", -1),
                };

                botBlackBishops = new List<Piece>
                {
                    getPieceTypeInstance("ReincarnatingBishop", -1),
                    getPieceTypeInstance("ReincarnatingBishop", -1),
                };
                botBlackKnights = new List<Piece>
                {
                    getPieceTypeInstance("ReincarnatingKnight", -1),
                    getPieceTypeInstance("ReincarnatingKnight", -1),
                };
                botBlackKing = new List<Piece>
                {
                    getPieceTypeInstance("King", -1),
                };

                botBlackQueen = new List<Piece>
                {
                    getPieceTypeInstance("ReincarnatingQueen", -1),
                };
            }
            else if (nonResettables.ruleset == "Fragile")
            {

                botWhitePawns = new List<Piece>
                {
                    getPieceTypeInstance("FragilePawn", 1),
                    getPieceTypeInstance("FragilePawn", 1),
                    getPieceTypeInstance("FragilePawn", 1),
                    getPieceTypeInstance("FragilePawn", 1),
                    getPieceTypeInstance("FragilePawn", 1),
                    getPieceTypeInstance("FragilePawn", 1),
                    getPieceTypeInstance("FragilePawn", 1),
                    getPieceTypeInstance("FragilePawn", 1),
                };

                botWhiteRooks = new List<Piece>
                {
                    getPieceTypeInstance("FragileRook", 1),
                    getPieceTypeInstance("FragileRook", 1),
                };

                botWhiteBishops = new List<Piece>
                {
                    getPieceTypeInstance("FragileBishop", 1),
                    getPieceTypeInstance("FragileBishop", 1),
                };
                botWhiteKnights = new List<Piece>
                {
                    getPieceTypeInstance("FragileKnight", 1),
                    getPieceTypeInstance("FragileKnight", 1),
                };
                botWhiteKing = new List<Piece>
                {
                    getPieceTypeInstance("FragileKing", 1)
                };

                botWhiteQueen = new List<Piece>
                {
                    getPieceTypeInstance("FragileQueen", 1)
                };


                botBlackPawns = new List<Piece>
                {
                    getPieceTypeInstance("FragilePawn", -1),
                    getPieceTypeInstance("FragilePawn", -1),
                    getPieceTypeInstance("FragilePawn", -1),
                    getPieceTypeInstance("FragilePawn", -1),
                    getPieceTypeInstance("FragilePawn", -1),
                    getPieceTypeInstance("FragilePawn", -1),
                    getPieceTypeInstance("FragilePawn", -1),
                    getPieceTypeInstance("FragilePawn", -1),
                };

                botBlackRooks = new List<Piece>
                {
                    getPieceTypeInstance("FragileRook", -1),
                    getPieceTypeInstance("FragileRook", -1),
                };

                botBlackBishops = new List<Piece>
                {
                    getPieceTypeInstance("FragileBishop", -1),
                    getPieceTypeInstance("FragileBishop", -1),
                };
                botBlackKnights = new List<Piece>
                {
                    getPieceTypeInstance("FragileKnight", -1),
                    getPieceTypeInstance("FragileKnight", -1),
                };
                botBlackKing = new List<Piece>
                {
                    getPieceTypeInstance("FragileKing", -1),
                };

                botBlackQueen = new List<Piece>
                {
                    getPieceTypeInstance("FragileQueen", -1),
                };
            }
            else if (nonResettables.ruleset == "Normal" || true)
            {

                botWhitePawns = new List<Piece>
                {
                    getPieceTypeInstance("Pawn", 1),
                    getPieceTypeInstance("Pawn", 1),
                    getPieceTypeInstance("Pawn", 1),
                    getPieceTypeInstance("Pawn", 1),
                    getPieceTypeInstance("Pawn", 1),
                    getPieceTypeInstance("Pawn", 1),
                    getPieceTypeInstance("Pawn", 1),
                    getPieceTypeInstance("Pawn", 1),
                };

                botWhiteRooks = new List<Piece>
                {
                    getPieceTypeInstance("Rook", 1),
                    getPieceTypeInstance("Rook", 1),
                };

                botWhiteBishops = new List<Piece>
                {
                    getPieceTypeInstance("Bishop", 1),
                    getPieceTypeInstance("Bishop", 1),
                };
                botWhiteKnights = new List<Piece>
                {
                    getPieceTypeInstance("Knight", 1),
                    getPieceTypeInstance("Knight", 1),
                };
                botWhiteKing = new List<Piece>
                {
                    getPieceTypeInstance("King", 1)
                };

                botWhiteQueen = new List<Piece>
                {
                    getPieceTypeInstance("Queen", 1)
                };


                botBlackPawns = new List<Piece>
                {
                    getPieceTypeInstance("Pawn", -1),
                    getPieceTypeInstance("Pawn", -1),
                    getPieceTypeInstance("Pawn", -1),
                    getPieceTypeInstance("Pawn", -1),
                    getPieceTypeInstance("Pawn", -1),
                    getPieceTypeInstance("Pawn", -1),
                    getPieceTypeInstance("Pawn", -1),
                    getPieceTypeInstance("Pawn", -1),
                };

                botBlackRooks = new List<Piece>
                {
                    getPieceTypeInstance("Rook", -1),
                    getPieceTypeInstance("Rook", -1),
                };

                botBlackBishops = new List<Piece>
                {
                    getPieceTypeInstance("Bishop", -1),
                    getPieceTypeInstance("Bishop", -1),
                };
                botBlackKnights = new List<Piece>
                {
                    getPieceTypeInstance("Knight", -1),
                    getPieceTypeInstance("Knight", -1),
                };
                botBlackKing = new List<Piece>
                {
                    getPieceTypeInstance("King", -1),
                };

                botBlackQueen = new List<Piece>
                {
                    getPieceTypeInstance("Queen", -1),
                };
            }

            foreach (Piece wp in botWhite.pieces)
            {
                bgs.whitePieces.Add(wp.name.Replace(" ", string.Empty) + " (" + wp.points + ")");
            }

            HelperFunctions.initPiece(botWhitePawns[0], new coords(1, 2));
            HelperFunctions.initPiece(botWhitePawns[1], new coords(2, 2));
            HelperFunctions.initPiece(botWhitePawns[2], new coords(3, 2));
            HelperFunctions.initPiece(botWhitePawns[3], new coords(4, 2));
            HelperFunctions.initPiece(botWhitePawns[4], new coords(5, 2));
            HelperFunctions.initPiece(botWhitePawns[5], new coords(6, 2));
            HelperFunctions.initPiece(botWhitePawns[6], new coords(7, 2));
            HelperFunctions.initPiece(botWhitePawns[7], new coords(8, 2));
            HelperFunctions.initPiece(botWhiteRooks[0], new coords(1, 1));
            HelperFunctions.initPiece(botWhiteRooks[1], new coords(8, 1));
            HelperFunctions.initPiece(botWhiteBishops[0], new coords(3, 1));
            HelperFunctions.initPiece(botWhiteBishops[1], new coords(6, 1));
            HelperFunctions.initPiece(botWhiteKnights[0], new coords(2, 1));
            HelperFunctions.initPiece(botWhiteKnights[1], new coords(7, 1));
            HelperFunctions.initPiece(botWhiteQueen[0], new coords(4, 1));
            HelperFunctions.initPiece(botWhiteKing[0], new coords(5, 1));

            foreach (Piece wp in botBlack.pieces)
            {
                bgs.blackPieces.Add(wp.name.Replace(" ", string.Empty) + " (" + wp.points + ")");
            }

            HelperFunctions.initPiece(botBlackPawns[0], new coords(1, 7));
            HelperFunctions.initPiece(botBlackPawns[1], new coords(2, 7));
            HelperFunctions.initPiece(botBlackPawns[2], new coords(3, 7));
            HelperFunctions.initPiece(botBlackPawns[3], new coords(4, 7));
            HelperFunctions.initPiece(botBlackPawns[4], new coords(5, 7));
            HelperFunctions.initPiece(botBlackPawns[5], new coords(6, 7));
            HelperFunctions.initPiece(botBlackPawns[6], new coords(7, 7));
            HelperFunctions.initPiece(botBlackPawns[7], new coords(8, 7));
            HelperFunctions.initPiece(botBlackRooks[0], new coords(1, 8));
            HelperFunctions.initPiece(botBlackRooks[1], new coords(8, 8));
            HelperFunctions.initPiece(botBlackBishops[0], new coords(3, 8));
            HelperFunctions.initPiece(botBlackBishops[1], new coords(6, 8));
            HelperFunctions.initPiece(botBlackKnights[0], new coords(2, 8));
            HelperFunctions.initPiece(botBlackKnights[1], new coords(7, 8));
            HelperFunctions.initPiece(botBlackQueen[0], new coords(4, 8));
            HelperFunctions.initPiece(botBlackKing[0], new coords(5, 8));

            gameData.whiteRooks.Add(botWhiteRooks[0]);
            gameData.whiteRooks.Add(botWhiteRooks[1]);

            gameData.blackRooks.Add(botBlackRooks[0]);
            gameData.blackRooks.Add(botBlackRooks[1]);

            gameData.whiteKing = botWhiteKing[0];
            gameData.blackKing = botBlackKing[0];

            botWhite.king = gameData.whiteKing;
            botBlack.king = gameData.blackKing;

            if (!nonResettables.isDuos)
            {
                botWhite.currentBoardState.refresh(convertBoardGrid(gameData.boardGrid));
            }
            else
            {
                teamWhite.botAInstance.currentBoardState.refresh(convertBoardGrid(gameData.boardGrid));
            }

            gameData.startingBoardState = copyBoardState(botWhite.currentBoardState);

            List<float> points = getPointsOnBoardState(botWhite.currentBoardState, false);
            bgs.whitePoints = points[0];
            bgs.blackPoints = points[1];

            if (nonResettables.logMatch)
            {
                logger.logGameStart(bgs);

                BoardState board = new BoardState();
                board.refresh(convertBoardGrid(gameData.boardGrid));
                logger.logBoardState(turn, "Initial Board", board);
            }

            helper.updatePointsOnBoard();

            yield return null;

            started = true;

            movesWithoutCapture = 0;
            subsequentChecks = 0;
            turn = 1;
            gameOver = false;
            kingDead = false;
            gameData.lastBotMove = null;
        }
    }

    int turn = 1;
    bool isTurn = true;
    int movesWithoutCapture = 0;
    float subsequentChecks = 0;

    bool gameOver = false;
    bool kingDead = false;

    bool checkLastTurn = false;

    RepetitionTracker repetitionTracker = new RepetitionTracker();


    void Update()
    {
        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            Debug.LogWarning("Increasing Movement Speed");
            increaseMoveSpeed();
        }

        if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            Debug.LogWarning("Decreasing Movement Speed");
            decreaseMoveSpeed();
        }

        if (!isTurn || !started || gameOver) return;

        isTurn = false;

        StartCoroutine(BotTurn());
    }

    public static void resetBoardStates(BotTemplate botWhite, BotTemplate botBlack)
    {
        botWhite.currentBoardState.refresh(convertBoardGrid(gameData.boardGrid));
        botBlack.currentBoardState.refresh(convertBoardGrid(gameData.boardGrid));

        botWhite.currentBoardState = copyBoardState(botWhite.currentBoardState);
        botBlack.currentBoardState = copyBoardState(botBlack.currentBoardState);
    }

    public static void resetDuosBoardStates(BotTeam botTeamWhite, BotTeam botTeamBlack)
    {
        botTeamWhite.botAInstance.currentBoardState.refresh(convertBoardGrid(gameData.boardGrid));
        botTeamBlack.botAInstance.currentBoardState.refresh(convertBoardGrid(gameData.boardGrid));

        botTeamWhite.botAInstance.currentBoardState = copyBoardState(botTeamWhite.botAInstance.currentBoardState);
        botTeamBlack.botAInstance.currentBoardState = copyBoardState(botTeamBlack.botAInstance.currentBoardState);

        botTeamWhite.botBInstance.currentBoardState.refresh(convertBoardGrid(gameData.boardGrid));
        botTeamBlack.botBInstance.currentBoardState.refresh(convertBoardGrid(gameData.boardGrid));

        botTeamWhite.botBInstance.currentBoardState = copyBoardState(botTeamWhite.botBInstance.currentBoardState);
        botTeamBlack.botBInstance.currentBoardState = copyBoardState(botTeamBlack.botBInstance.currentBoardState);
    }

    IEnumerator BotTurn()
    {
        yield return null;

        if (!nonResettables.isDuos)
        {
            resetBotPieces(botWhite);
            resetBotPieces(botBlack);

            resetBoardStates(botWhite, botBlack);
        }
        else
        {

            resetBotPieces(teamWhite.botAInstance);
            resetBotPieces(teamWhite.botBInstance);
            resetBotPieces(teamBlack.botAInstance);
            resetBotPieces(teamBlack.botBInstance);
            resetDuosBoardStates(teamWhite, teamBlack);

            gameData.teamBlack = teamBlack;
            gameData.teamWhite = teamWhite;
        }

        BotTemplate currentBot;
        bool valid;

        Piece movePieceObj = null;
        coords moveCoords = new coords(-1, -1);
        long watchMS = 0;

        yield return null;

        if (!nonResettables.isDuos)
        {
            if (turn == 1)
            {
                bgs.numTurns++;
                currentBot = botWhite;
            }
            else
            {
                currentBot = botBlack;
            }
        }
        else
        {
            if (turn == 1)
            {
                bgs.numTurns++;
                if (teamWhite.turn == 1)
                {
                    currentBot = teamWhite.botAInstance;
                    helper.panel.UpdateBotImages(teamWhite.botAInstance.name, teamBlack.botAInstance.name);
                }
                else
                {
                    currentBot = teamWhite.botBInstance;
                    helper.panel.UpdateBotImages(teamWhite.botBInstance.name, teamBlack.botBInstance.name);
                }

                teamWhite.turn *= -1;
            }
            else
            {
                if (teamWhite.turn == 1)
                {
                    currentBot = teamBlack.botAInstance;
                }
                else
                {
                    currentBot = teamBlack.botBInstance;
                }

                teamBlack.turn *= -1;
            }
        }

        yield return null;

        NextMove selectedMove = null;

        if (!currentBot.penalty && nonResettables.playAudio)
        {
            if (currentBot.name == "Thinking Bot II")
            {
                FadeAudio(thinkingBotII, true);
                yield return new WaitForSeconds(0.5f);
            }
        }

        List<coords> allMoves = HelperFunctions.addToCurrentMoveableCoordsTotal(currentBot.color, true, false, null, true, true);
        Debug.LogWarning("AllMoves: " + allMoves.Count);
        debug_printBoardGrid(gameData.boardGrid, true, false);

        currentBot.raceTime += 1;

        if (currentBot.penalty)
        {
            Debug.Log("Bot " + currentBot.name + " has a penalty. Executing random move");
            helper.addBotMessage(" " + currentBot.name + " has a penalty. Executing random move");
            valid = false;
            currentBot.penalty = false;
        }
        else
        {
            NextMove nextMove;
            var watch = System.Diagnostics.Stopwatch.StartNew();
            try
            {
                nextMove = currentBot.nextMove();
            }
            catch (Exception e)
            {
                nextMove = getRandomBotMove(currentBot);
                Debug.LogError(e);
            }
            watch.Stop();
            watchMS = watch.ElapsedMilliseconds;

            currentBot.raceTime += (watchMS * 0.001f);

            if (currentBot.name == "Thinking Bot II" && nonResettables.playAudio)
            {
                FadeAudio(thinkingBotII, false);
                yield return new WaitForSeconds(0.5f);
            }

            Move mv = null;
            PieceAbility pa = null;
            if (nextMove.moveType == "move")
            {
                mv = nextMove.move;

                movePieceObj = mv.p;
                moveCoords = mv.coords;
            }
            else if (nextMove.moveType == "ability")
            {
                pa = nextMove.ability;

                movePieceObj = pa.piece;
                moveCoords = pa.coords;
            }

            movePieceObj = getOriginalPieceFromClone(movePieceObj);

            if (movePieceObj == null)
            {

                helper.addBotMessage(" " + currentBot.name + " has recieved a penalty. Bot sent invalid move.");
                if (!nonResettables.isDuos)
                {
                    resetBoardStates(botWhite, botBlack);
                }
                else
                {
                    resetDuosBoardStates(teamWhite, teamBlack);
                }
                nextMove = getRandomBotMove(currentBot);

                if (currentBot.color == 1)
                {
                    bgs.whitePenalties++;
                }
                else
                {
                    bgs.blackPenalties++;
                }

                if (nextMove.moveType == "move")
                {
                    mv = nextMove.move;

                    movePieceObj = mv.p;
                    moveCoords = mv.coords;
                }
                else if (nextMove.moveType == "ability")
                {
                    pa = nextMove.ability;

                    movePieceObj = pa.piece;
                    moveCoords = pa.coords;
                }
            }

            if (currentBot.name == "Bothoven" && nonResettables.playAudio)
            {
                foreach (AudioSource audio in bothovenAudio)
                {
                    audio.Stop();
                }
                foreach (int note in Bothoven.bhNotesToPlay)
                {
                    bothovenAudio[note].Play();
                }
            }

            if (currentBot.name == "Nothoven" && nonResettables.playAudio)
            {
                foreach (AudioSource audio in bothovenAudio)
                {
                    audio.Stop();
                }
                foreach (int note in Nothoven.nhNotesToPlay)
                {
                    bothovenAudio[note].Play();
                }
            }

            if (currentBot.name == "Bots Limited" && nonResettables.playAudio)
            {
                foreach (int note in BotsLimited.bhNotesToPlay)
                {
                    bothovenAudio[note].Play();
                }
            }

            movePieceObj = getOriginalPieceFromClone(movePieceObj);

            if (moveCoords.x != -1 && movePieceObj != null)
            {
                HelperFunctions.highlightSquare(HelperFunctions.findSquare(movePieceObj.position.x, movePieceObj.position.y), Color.green);
                HelperFunctions.highlightSquare(HelperFunctions.findSquare(moveCoords.x, moveCoords.y), Color.red);
            }
            yield return new WaitForSeconds(nonResettables.waitTime);

            selectedMove = nextMove;

            if (watchMS > timeForPenalty)
            {
                currentBot.penalty = true;

                Debug.Log("BOT HAS RECIEVED A PENALTY. MOVE TOOK " + watchMS + "ms.");
                helper.addBotMessage(" " + currentBot.name + " has recieved a penalty. Move took " + watchMS + "ms.");

                if (currentBot.color == 1)
                {
                    bgs.whitePenalties++;
                }
                else
                {
                    bgs.blackPenalties++;
                }
            }

            Debug.Log("RECIEVED MOVE: " + movePieceObj.name + " to " + moveCoords.x + "," + moveCoords.y);

            if (nextMove.moveType == "move")
            {
                valid = botValidateMove(movePieceObj, moveCoords);
            }
            else
            {
                valid = botValidateAbility(pa, currentBot);
            }
            gameData.lastBotMove = nextMove;

            movePieceObj = getOriginalPieceFromClone(movePieceObj);

            if (movePieceObj.go == null)
            {
                GameObject newGO = new GameObject();
                RectTransform rect = newGO.AddComponent<RectTransform>();
                Image s = newGO.AddComponent<Image>();
                string imgPath = movePieceObj.color == 1 ? movePieceObj.wImage : movePieceObj.bImage;
                Sprite sp = Resources.Load<Sprite>(imgPath);
                s.sprite = sp;
                s.preserveAspect = true;
                newGO.name = movePieceObj.name;
                movePieceObj.go = newGO;
                GameObject square = HelperFunctions.findSquare(movePieceObj.position.x, movePieceObj.position.y);
                HelperFunctions.movePiece(movePieceObj, square);

                Debug.Log("Reassembling Broken GO");

                gameData.allPiecesDict.Add(movePieceObj.go, movePieceObj);
                //Debug.Break();
            }
        }

        // Safe
        gameData.selectedToMovePiece = movePieceObj;

        bool death = false;
        bool countDeath = false;
        int check = 0;
        if (valid)
        {
            gameData.selected = HelperFunctions.findSquare(moveCoords.x, moveCoords.y);
            gameData.selectedToMove = HelperFunctions.findSquare(movePieceObj.position.x, movePieceObj.position.y);
            gameData.selectedPiece = HelperFunctions.getPieceOnSquare(gameData.selected);
            gameData.selectedToMovePiece = movePieceObj;

            Debug.Log("Bot " + currentBot.name + " moved " + movePieceObj.name + " to " + HelperFunctions.findSquare(moveCoords.x, moveCoords.y).name + " in " + watchMS + "ms.");
            helper.addBotMessage(" " + currentBot.name + " moved " + movePieceObj.name + " to " + HelperFunctions.findSquare(moveCoords.x, moveCoords.y).name + " in " + watchMS + "ms.");

            repetitionTracker.addMove(selectedMove);

            if (selectedMove.moveType == "move")
            {
                if (HelperFunctions.checkState(movePieceObj, PieceState.Delayed))
                {
                    death = false;
                    countDeath = false;
                }
                else
                {
                    var premoveVars = helper.performPreMove();
                    death = premoveVars.death;
                    countDeath = premoveVars.countDeath;
                }

                check = helper.movePiece_(movePieceObj, moveCoords);
            }
            else
            {
                if (nonResettables.playAudio) helper.moveSound.Play();
                var deathVars = helper.executeAbility(selectedMove.ability);
                death = deathVars.death;
                check = deathVars.check;
            }
        }
        else
        {
            if (!currentBot.penalty)
            {
                Debug.Log("MOVE BY " + currentBot.color + " IS INVALID - PERFORMING RANDOM MOVE");
                helper.addBotMessage(" Move by " + currentBot.name + " is invalid. Performing Random Move");
            }

            if (movePieceObj != null)
            {
                Debug.Log("Attempted Move: " + movePieceObj.name + " to " + moveCoords.x + "," + moveCoords.y);
                //helper.addBotMessage(" Attempted Move: " + movePieceObj.name + " to " + moveCoords.x + "," + moveCoords.y);
            }
            else
            {
                Debug.Log("No Move Provided or Penalty");
                //helper.addBotMessage(" No Move Provided or Penalty");
            }

            NextMove randomMove = performRandomBotMove_(currentBot);

            if (randomMove == null)
            {
                Debug.Log("Game Over - Stalemate (Condition 1)");
                bgs.result = "Draw by Stalemate";
                //Debug.Break();
            }
            else
            {
                repetitionTracker.addMove(randomMove);

                if (randomMove.moveType == "move")
                {
                    movePieceObj = randomMove.move.p;
                    moveCoords = randomMove.move.coords;
                }
                else if (randomMove.moveType == "ability")
                {
                    movePieceObj = randomMove.ability.piece;
                    moveCoords = randomMove.ability.coords;
                }

                movePieceObj = getOriginalPieceFromClone(movePieceObj);
                gameData.lastBotMove = randomMove;

                gameData.selected = HelperFunctions.findSquare(moveCoords.x, moveCoords.y);
                gameData.selectedToMove = HelperFunctions.findSquare(movePieceObj.position.x, movePieceObj.position.y);
                gameData.selectedPiece = HelperFunctions.getPieceOnSquare(gameData.selected);
                gameData.selectedToMovePiece = movePieceObj;

                if (randomMove.moveType == "move")
                {
                    if (HelperFunctions.checkState(movePieceObj, PieceState.Delayed))
                    {
                        death = false;
                        countDeath = false;
                    }
                    else
                    {
                        var premoveVars = helper.performPreMove();
                        death = premoveVars.death;
                        countDeath = premoveVars.countDeath;
                    }

                    check = helper.movePiece_(movePieceObj, moveCoords);
                }
                else
                {
                    if (nonResettables.playAudio) helper.moveSound.Play();
                    var deathVars = helper.executeAbility(randomMove.ability);
                    death = deathVars.death;
                    check = deathVars.check;
                }
            }
        }

        //Botmania
        if (botmaniaActive)
        {
            if (!currentBot.finished)
            {
                List<coords> bmsquares = new List<coords>();
                List<Piece> piecesOnBoard = HelperFunctions.getPiecesOnBoard();
                foreach (Piece p in piecesOnBoard)
                {
                    if (p.color == turn && !bmsquares.Contains(p.position))
                    {
                        bmsquares.Add(p.position);
                    }
                }

                if (currentBot.checkpoints.Count > 0)
                {
                    foreach (coords square in bmsquares)
                    {
                        if (currentBot.checkpoints.Contains(square))
                        {
                            currentBot.checkpoints.Remove(square);
                        }
                    }
                }

                if (currentBot.checkpoints.Count == 0)
                {
                    currentBot.finished = true;
                     
                    List<OrderedDictionary> lbs = JsonConvert.DeserializeObject<List<OrderedDictionary>>(File.ReadAllText(botmaniaPath));

                    OrderedDictionary lb = lbs[trackIndex - 1];

                    bool botHasFasterTime = false;

                    if (lb.Contains(currentBot.name))
                    {
                        if (currentBot.raceTime < Convert.ToSingle(lb[currentBot.name]))
                        {
                            lb.Remove(currentBot.name);
                        }

                        else
                        {
                            float diff = currentBot.raceTime - Convert.ToSingle(lb[currentBot.name]);
                            botHasFasterTime = true;
                            helper.addBotMessage(currentBot.name + " finished Track " + trackIndex + " with a time of " + currentBot.raceTime + ". (+" + diff + " PB.)");
                        }
                    }

                    if (!botHasFasterTime)
                    {
                        bool isBotLast = true;
                        int pos = 0;
                        foreach (DictionaryEntry bot in lb)
                        {
                            if (currentBot.raceTime < Convert.ToSingle(lb[bot.Key]))
                            {
                                lb.Insert(pos, currentBot.name, currentBot.raceTime);
                                isBotLast = false;
                                break;
                            }

                            else
                            {
                                pos++;
                            }
                        }

                        if (isBotLast)
                        {
                            lb.Insert(pos, currentBot.name, currentBot.raceTime);
                        }

                        int realPos = pos + 1;
                        helper.addBotMessage(currentBot.name + " ranked #" + realPos + " on Test Track " + trackIndex + " with a time of " + currentBot.raceTime + ".");

                        if (pos == 0)
                        {
                            worldRecord.Play();
                        }
                        else
                        {
                            trackFinish.Play();
                        }
                    }

                    lbs[trackIndex - 1] = lb;

                    File.WriteAllText(botmaniaPath, JsonConvert.SerializeObject(lbs, Formatting.Indented));
                }
            }
        }

        if (nonResettables.logMatch)
        {
            BoardState board = new BoardState();
            board.refresh(convertBoardGrid(gameData.boardGrid));
            logger.logBoardState(turn, currentBot.name, board);
        }

        turn *= -1;
        //currentBot.currentBoardState.refresh(gameData.boardGrid);

        if (!HelperFunctions.isPieceBaseTypeOnBoard("King", 1))
        {
            if (HelperFunctions.isPieceBaseTypeOnBoard("King", -1))
            {
                Debug.Log("Game Over - King Death");
                bgs.result = "Won by Opposing King Death";
                bgs.winner = "Black";

                if (!nonResettables.isDuos)
                {
                    bgs.winnerName = botBlack.name;
                }
                else
                {
                    bgs.winnerName = teamBlack.botAInstance.name + " & " + teamBlack.botBInstance.name;
                }
            }
            else
            {
                Debug.Log("Game Over - Tie");
                bgs.result = "Draw by Both Kings Death";
            }

            kingDead = true;
            gameOver = true;
        }

        if (!HelperFunctions.isPieceBaseTypeOnBoard("King", -1))
        {
            if (HelperFunctions.isPieceBaseTypeOnBoard("King", 1))
            {
                Debug.Log("Game Over - King Death");
                bgs.result = "Won by Opposing King Death";
                bgs.winner = "White";

                if (!nonResettables.isDuos)
                {
                    bgs.winnerName = botWhite.name;
                }
                else
                {
                    bgs.winnerName = teamWhite.botAInstance.name + " & " + teamWhite.botBInstance.name;
                }
            }
            else
            {
                Debug.Log("Game Over - Tie");
                bgs.result = "Draw by Both Kings Death";
            }

            kingDead = true;
            gameOver = true;
        }

        if (check == 1 || checkLastTurn == true)
        {
            subsequentChecks += 0.5f;
        }

        if (!countDeath && check == 0)
        {
            movesWithoutCapture++;
            subsequentChecks = 0;
        }
        else if (countDeath)
        {
            movesWithoutCapture = 0;
            subsequentChecks = 0;
        }
        else if (check == 1)
        {
            checkLastTurn = true;
        }

        if (check == 0)
        {
            checkLastTurn = false;
        }

        if (check == 2 && !gameOver)
        {
            if (!gameData.staleMate)
            {
                Debug.Log("Game Over - Checkmate");
                bgs.result = "Won by Checkmate";
                if (turn == -1)
                {
                    bgs.winner = "White";
                    if (!nonResettables.isDuos)
                    {
                        bgs.winnerName = botWhite.name;
                    }
                    else
                    {
                        bgs.winnerName = teamWhite.botAInstance.name + " & " + teamWhite.botBInstance.name;
                    }
                }
                else
                {
                    bgs.winner = "Black";
                    if (!nonResettables.isDuos)
                    {
                        bgs.winnerName = botBlack.name;
                    }
                    else
                    {
                        bgs.winnerName = teamBlack.botAInstance.name + " & " + teamBlack.botBInstance.name;
                    }
                }
            }
            else
            {
                //Double check if its really stalemate
                Piece king = null;
                List<Piece> pieces = HelperFunctions.getPiecesOnBoard();
                foreach (Piece p in pieces)
                {
                    if (p.color == turn && p.baseType == "King")
                    {
                        king = p;
                    }
                }

                if (king != null)
                {
                    bool check_ = HelperFunctions.isCheck(king);

                    if (check_)
                    {
                        Debug.Log("Game Over - Checkmate. Originally marked as Stalemate");
                        bgs.result = "Won by Checkmate";
                        if (turn == -1)
                        {
                            bgs.winner = "White";
                            if (!nonResettables.isDuos)
                            {
                                bgs.winnerName = botWhite.name;
                            }
                            else
                            {
                                bgs.winnerName = teamWhite.botAInstance.name + " & " + teamWhite.botBInstance.name;
                            }
                        }
                        else
                        {
                            bgs.winner = "Black";
                            if (!nonResettables.isDuos)
                            {
                                bgs.winnerName = botBlack.name;
                            }
                            else
                            {
                                bgs.winnerName = teamBlack.botAInstance.name + " & " + teamBlack.botBInstance.name;
                            }
                        }
                    }
                    else
                    {
                        Debug.Log("Game Over - Stalemate (Condition 2)");
                        bgs.result = "Draw by Stalemate";
                        //Debug.Break();
                    }
                }

                else if (!kingDead)
                {
                    //Debug.Break();
                    Debug.Log("Game Over - Stalemate (Condition 2.1)");
                    bgs.result = "Draw by Stalemate";
                }
            }

            gameOver = true;
        }

        if (subsequentChecks > 8 || movesWithoutCapture > 45)
        {
            //GAME OVER, go to next match
            Debug.Log("Game Over - Tie");
            gameOver = true;

            if (subsequentChecks > 8)
            {
                bgs.result = "Draw by Subsequent Checks";
            }
            else
            {
                bgs.result = "Draw by Moves Without Capture";
            }
        }

        if (repetitionTracker.isRepetition())
        {
            Debug.Log("Game Over - Tie");
            gameOver = true;

            bgs.result = "Draw by Repetition";
        }

        //BotHelperFunctions.debug_printBoardGrid(gameData.boardGrid);
        //HelperFunctions.resetBoardColours();
        isTurn = true;

        if (gameOver)
        {
            printBGS(bgs);

            if (nonResettables.logMatch)
            {
                if (!nonResettables.isDuos)
                {
                    logger.publishLog(SEASON_NAME + "_" + botWhite.name + " vs " + botBlack.name + ".txt");
                }
                else
                {
                    logger.publishLog(SEASON_NAME + "_" + teamWhite.botAInstance.name + "&" + teamWhite.botBInstance.name + " vs " + teamBlack.botAInstance.name + "&" + teamBlack.botBInstance.name + ".txt");
                }
            }

            if (nonResettables.postElo)
            {
                if (nonResettables.isBotTournament && !nonResettables.isDuos) nonResettables.postBotMatch(bgs.white, bgs.black, bgs.winnerName);
                if (nonResettables.isBotTournament && nonResettables.isDuos) nonResettables.postBotMatchDuos(teamWhite, teamBlack, bgs.winnerName);
            }

            if (bgs.winnerName == "Thinking Bot II" && nonResettables.playAudio)
            {
                FadeAudio(thinkingBotII, true);
                yield return new WaitForSeconds(0.25f);
            }

            yield return new WaitForSeconds(nonResettables.checkmateWaitTime);

            if (bgs.winnerName == "Thinking Bot II" && nonResettables.playAudio)
            {
                FadeAudio(thinkingBotII, false);
                yield return new WaitForSeconds(0.25f);
            }

            gameOver = false;
            HelperFunctions.resetGameVars();
            SceneManager.LoadScene(7);
        }

        //Check if check/update bot boardstate
        Debug.LogWarning("Moves Without Capture: " + movesWithoutCapture);
        HelperFunctions.resetBoardColours();
    }

    public bool botValidateMove(Piece piece, coords coords)
    {
        if (piece == null || coords.x == -1)
        {
            return false;
        }

        List<coords> moves = HelperFunctions.addMovesToCurrentMoveableCoords(piece);

        if (HelperFunctions.isInList(moves, coords, false))
        {
            return true;
        }

        return false;
    }

    public static (Piece piece, coords coords) performRandomBotMove(BotTemplate bot)
    {
        var botMoves = getAllPossibleMovesPenalty(bot, bot.color);

        List<Dictionary<Piece, List<coords>>> allMoves = botMoves.pieceMoveList;

        if (allMoves.Count == 0)
        {
            return (null, new coords(-1, -1));
        }

        System.Random rand = new System.Random();

        int dictIndex = rand.Next(allMoves.Count);

        Dictionary<Piece, List<coords>> pieceMovesDict = allMoves[dictIndex];
        //fix for checkamte
        KeyValuePair<Piece, List<coords>> pieceMovesKeyVal = pieceMovesDict.First();

        Piece randMovePiece = pieceMovesKeyVal.Key;
        List<coords> randMoveCoordsList = pieceMovesKeyVal.Value;

        int coordIndex = rand.Next(randMoveCoordsList.Count);
        coords randMoveCoords = randMoveCoordsList[coordIndex];

        return (randMovePiece, randMoveCoords);
    }

    public static NextMove performRandomBotMove_(BotTemplate bot)
    {
        var botMoves = getAllPossibleMovesPenalty(bot, bot.color);

        List<Dictionary<Piece, List<coords>>> allMoves = botMoves.pieceMoveList;
        List<PieceAbility> allAbilities = botMoves.pieceAbilities;

        int totalCount = allMoves.Count + allAbilities.Count;

        System.Random rand = new System.Random();
        int dictIndex = rand.Next(totalCount);

        NextMove next;

        if (totalCount == 0)
        {
            return null;
        }

        if (dictIndex >= allMoves.Count)
        {
            dictIndex -= allMoves.Count;

            PieceAbility ability = allAbilities[dictIndex];
            next = new NextMove(ability);
        }
        else
        {
            Dictionary<Piece, List<coords>> pieceMovesDict = allMoves[dictIndex];
            KeyValuePair<Piece, List<coords>> pieceMovesKeyVal = pieceMovesDict.First();

            Piece randMovePiece = pieceMovesKeyVal.Key;
            List<coords> randMoveCoordsList = pieceMovesKeyVal.Value;

            int coordIndex = rand.Next(randMoveCoordsList.Count);
            coords randMoveCoords = randMoveCoordsList[coordIndex];

            Move move_ = new Move(randMovePiece, randMoveCoords);
            next = new NextMove(move_);
        }

        return next;
    }

    public bool botValidateAbility(PieceAbility pa, BotTemplate bot)
    {
        BoardState bs = new BoardState();
        bs.refresh(convertBoardGrid(gameData.boardGrid));

        List<PieceAbility> pieceAbilities = HelperFunctions.isCheckPieceAbilities(bs, bot, bot.color);

        foreach (PieceAbility pa_ in pieceAbilities)
        {
            if (pa_.ability != pa.ability)
            {
                continue;
            }

            if (pa_.piece.name != pa.piece.name)
            {
                continue;
            }

            if (pa_.coords.x != -1 && pa.coords.x != -1)
            {
                if (pa_.coords.x != pa.coords.x)
                {
                    continue;
                }

                if (pa_.coords.y != pa.coords.y)
                {
                    continue;
                }
            }

            if (pa_.secondPiece != null && pa.piece != null)
            {
                if (pa_.secondPiece.name != pa.secondPiece.name)
                {
                    continue;
                }
            }

            bool breaked = false;

            if (pa_.placePieces != null && pa.placePieces != null)
            {
                foreach (Piece p_ in pa_.placePieces)
                {

                    bool matched = false;

                    foreach (Piece p in pa.placePieces)
                    {
                        if (p_.name == p.name)
                        {
                            matched = true;
                        }
                    }

                    if (!matched)
                    {
                        breaked = true;
                        break;
                    }
                }
            }

            if (breaked == true)
            {
                continue;
            }

            bool breakedCoords = false;

            if (pa_.placeCoords != null && pa.placeCoords != null)
            {
                foreach (coords c_ in pa_.placeCoords)
                {

                    bool matchedCoords = false;

                    foreach (coords c in pa.placeCoords)
                    {
                        if (c.x == c_.x && c.y == c_.y)
                        {
                            matchedCoords = true;
                        }
                    }

                    if (!matchedCoords)
                    {
                        breakedCoords = true;
                        break;
                    }
                }
            }

            if (breakedCoords == true)
            {
                continue;
            }

            return true;
        }

        return false;
    }

    public static (List<Dictionary<Piece, List<coords>>> pieceMoveList, List<PieceAbility> pieceAbilities) getAllPossibleMovesPenalty(BotTemplate bot, int color)
    {
        List<Dictionary<Piece, List<coords>>> totalMoves = new List<Dictionary<Piece, List<coords>>>();

        foreach (Piece piece in bot.pieces)
        {
            List<coords> moves = HelperFunctions.addMovesToCurrentMoveableCoords(piece);

            if (moves.Count > 0)
            {
                Dictionary<Piece, List<coords>> pMoveDict = new Dictionary<Piece, List<coords>>();

                pMoveDict.Add(piece, moves);

                totalMoves.Add(pMoveDict);
            }
        }

        BoardState bs = new BoardState();
        bs.refresh(convertBoardGrid(gameData.boardGrid));

        List<PieceAbility> pieceAbilityCheck = HelperFunctions.isCheckPieceAbilities(bs, bot, color);
        return (totalMoves, pieceAbilityCheck);

    }

    public void printBGS(BotGameStatus bgs)
    {
        StringBuilder sb = new StringBuilder();

        sb.AppendLine("Game Ended");
        sb.AppendLine(bgs.white + " (White) vs (Black) " + bgs.black);
        sb.AppendLine(bgs.winner + " " + bgs.result);
        sb.AppendLine("The match took " + bgs.numTurns + " turns");

        sb.AppendLine("Penalties: " + bgs.white + ": " + bgs.whitePenalties + ", " + bgs.black + ": " + bgs.blackPenalties);

        sb.AppendLine(bgs.white + " started with " + bgs.whitePoints + "pts");
        sb.AppendLine(bgs.black + " started with " + bgs.blackPoints + "pts");

        sb.AppendLine(bgs.white + " pieces:");
        foreach (string p in bgs.whitePieces)
            sb.Append(p + " ");
        sb.AppendLine();

        sb.AppendLine(bgs.black + " pieces:");
        foreach (string p in bgs.blackPieces)
            sb.Append(p + " ");
        sb.AppendLine();

        string logText = sb.ToString();

        Debug.LogWarning(logText);
        string filePath = Path.Combine(Application.persistentDataPath, SEASON_NAME + "MatchHistory.txt");
        File.AppendAllText(filePath, logText + "\n------------------------\n");

        Debug.Log("Saved match log to: " + filePath);

        if (nonResettables.logMatch)
        {
            logger.logGameEnd(bgs);
        }

        helper.addBotMessage(" " + bgs.white + " (White) vs (Black) " + bgs.black);
        helper.addBotMessage(" This match took " + bgs.numTurns + " turns. " + bgs.winner + " " + bgs.result);
    }

    public static void resetBotPieces(BotTemplate bot)
    {
        bot.pieces.Clear();
        bot.opponentPieces.Clear();
        for (int x = 0; x < 8; x++)
        {
            for (int y = 0; y < 8; y++)
            {
                foreach (Piece p in gameData.boardGrid[x][y])
                {
                    if (p.color == bot.color)
                    {
                        bot.pieces.Add(p);

                        if (p.baseType == "King")
                        {
                            bot.king = p;
                        }
                    }
                    else
                    {
                        bot.opponentPieces.Add(p);
                    }
                }
            }
        }
    }

    public static bool areMovesEqual(NextMove a, NextMove b)
    {
        if (a.moveType != b.moveType)
            return false;

        if (a.moveType == "move")
        {
            return a.move.p.name == b.move.p.name &&
                   a.move.coords.x == b.move.coords.x &&
                   a.move.coords.y == b.move.coords.y;
        }
        else
        {
            return a.ability.piece.name == b.ability.piece.name;
        }
    }

    public class RepetitionTracker
    {
        private Queue<NextMove> moveQueue = new Queue<NextMove>();
        private const int MAX_MOVES = 12;

        public void addMove(NextMove move)
        {
            moveQueue.Enqueue(move);

            if (moveQueue.Count > MAX_MOVES)
                moveQueue.Dequeue();
        }

        public bool isRepetition()
        {
            if (moveQueue.Count < MAX_MOVES)
            {
                return false;
            }

            NextMove[] moves = moveQueue.ToArray();

            for (int i = 0; i < 8; i++)
            {
                if (!areMovesEqual(moves[i], moves[i + 4]))
                {
                    return false;
                }
            }

            return true;
        }
    }

    public class GameLogger
    {
        private StringBuilder sb = new StringBuilder();

        public void logGameStart(BotGameStatus bgs)
        {
            sb.AppendLine("Game Start");
            sb.AppendLine(bgs.white + " (White) vs (Black) " + bgs.black);

            sb.AppendLine(bgs.white + " started with " + bgs.whitePoints + "pts");
            sb.AppendLine(bgs.black + " started with " + bgs.blackPoints + "pts");

            sb.AppendLine(bgs.white + " pieces:");
            foreach (string p in bgs.whitePieces)
                sb.Append(p + " ");
            sb.AppendLine();

            sb.AppendLine(bgs.black + " pieces:");
            foreach (string p in bgs.blackPieces)
                sb.Append(p + " ");
            sb.AppendLine();

            sb.AppendLine("---- Moves ----");
        }

        public void logBoardState(int turn, string bot, BoardState bs)
        {
            sb.AppendLine("Turn " + turn + " - " + bot);
            sb.AppendLine(debug_printBoardGrid(revertBoardGrid(bs.boardGrid), true, true).ToString());
        }

        public void logGameEnd(BotGameStatus bgs)
        {
            sb.AppendLine("---- Game End ----");
            sb.AppendLine(bgs.white + " (White) vs (Black) " + bgs.black);
            sb.AppendLine(bgs.winner + " " + bgs.result);
            sb.AppendLine("The match took " + bgs.numTurns + " turns");

            sb.AppendLine("Penalties: " + bgs.white + ": " + bgs.whitePenalties + ", " + bgs.black + ": " + bgs.blackPenalties);
        }

        public string getLog()
        {
            return sb.ToString();
        }

        public void publishLog(string fileName = null)
        {
            string documentsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

            string folderPath = Path.Combine(documentsPath, "WC_Tournaments/" + SEASON_NAME);

            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            if (string.IsNullOrEmpty(fileName))
            {
                string timestamp = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");
                fileName = "match_" + timestamp + ".txt";
            }

            string fullPath = Path.Combine(folderPath, fileName);

            File.WriteAllText(fullPath, sb.ToString());
            //System.Diagnostics.Process.Start(fullPath);
        }
    }

    private Coroutine fadeCoroutine;

    private void FadeAudio(AudioSource audioSource, bool fadeIn, float duration = 0.25f)
    {
        if (fadeCoroutine != null)
        {
            StopCoroutine(fadeCoroutine);
        }

        fadeCoroutine = StartCoroutine(FadeAudioCoroutine(audioSource, fadeIn, duration));
    }

    private IEnumerator FadeAudioCoroutine(AudioSource audioSource, bool fadeIn, float duration)
    {
        if (fadeIn)
        {
            audioSource.volume = 0f;

            if (!audioSource.isPlaying)
            {
                audioSource.Play();
            }
        }

        float startVolume = audioSource.volume;
        float targetVolume = fadeIn ? 1f : 0f;

        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            audioSource.volume = Mathf.Lerp(
                startVolume,
                targetVolume,
                elapsed / duration
            );

            yield return null;
        }

        audioSource.volume = targetVolume;

        if (!fadeIn)
        {
            audioSource.Pause();
        }
    }

    public void increaseMoveSpeed()
    {
        nonResettables.waitTime -= 0.25f;

        if (nonResettables.waitTime < 0)
        {
            nonResettables.waitTime = 0f;
        }
    }

    public void decreaseMoveSpeed()
    {
        nonResettables.waitTime += 0.25f;
    }
}
