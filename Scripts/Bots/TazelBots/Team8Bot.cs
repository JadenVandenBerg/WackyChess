using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using static BotHelperFunctions;
using System.Dynamic;
using static UndoMoveBotHelperFunctions;
using System;
using System.Reflection;

public class Team8Bot : BotTemplate
{
    int turn = 0;
    //The constructor, this function gets called when a new OneMoveBot is initialized
    //Ie. BotTemplate botWhite = new OneMoveBot(1);
    //1 is white, -1 is black
    List<BotTemplate> instances = new List<BotTemplate>();
    List<Type> types = new List<Type>();
    BotTemplate botOne = null;
    BotTemplate botTwo = null;
    public Team8Bot(int botColor)
    {

        //Initialize variables, do not change anything here but name
        color = botColor;
        pieces = new List<Piece>();
        name = "Team8Bot";

        //This function populates the pieces variable
        choosePieces();
    }

    public static List<Type> getBotClasses()
    {
        return Assembly.GetAssembly(typeof(BotTemplate)).GetTypes().Where(t => t.IsClass && !t.IsAbstract && t.IsSubclassOf(typeof(BotTemplate)) && botExists(t.Name)).ToList();
    }

    public static bool botExists(string botName)
    {
        return typeof(Bots).GetFields(BindingFlags.Public | BindingFlags.Static).Any(field => field.IsLiteral && field.FieldType == typeof(string) && (string)field.GetRawConstantValue() == botName);
    }

    override
    public NextMove nextMove()
    {
        //I fell like reaching straight into botmaster is not a good idea.
        //if (!botMaster.nonResettables.isDuos) //This is also wrong
        //{
        turn++;

        if (turn == 1)
        {
            for (int k = 0; k < 2; k++)
            {
                List<Type> allTypes = getBotClasses();

                Type botType = allTypes[globalDefs.globalRand.Next(allTypes.Count)];

                BotTemplate bot = null;

                for (int i = 0; i < types.Count; i++)
                {
                    Type t = types[i];
                    if (botType == t)
                    {
                        bot = instances[i];
                    }
                }

                if (bot == null)
                {
                    bot = (BotTemplate)Activator.CreateInstance(botType, this.color);

                    types.Add(botType);
                    instances.Add(bot);
                }

                if (k == 0)
                {
                    botOne = bot;
                    gameData.helper.addBotMessage(" Bot one is: " + bot.name + "!");

                }
                else
                {
                    botTwo = bot;
                    gameData.helper.addBotMessage(" Bot two is: " + bot.name + "!");
                }
            }
        }

        if (turn % 2 == 0)
        {
            gameData.helper.addBotMessage(" Bot Two: " + botTwo.name + " is making a move");
            botMaster.resetBotPieces(botTwo);
            botTwo.currentBoardState.refresh(convertBoardGrid(gameData.boardGrid));
            return botTwo.nextMove();
        }
        else
        {
            gameData.helper.addBotMessage(" Bot One: " + botOne.name + " is making a move");
            botMaster.resetBotPieces(botOne);
            botOne.currentBoardState.refresh(convertBoardGrid(gameData.boardGrid));
            return botOne.nextMove();
        }
        //The teams have a higher "protection level", this doesn't work
        /*}
        else
        {
            BotTemplate team8 = null;
            if (this.color == 1)
            {
                if (botMaster.teamWhite.botAInstance.Name != "Team8Bot")
                {
                    team8 = botMaster.teamWhite.botAInstance;
                }
                else
                {
                    team8 = botMaster.teamWhite.botBInstance;
                }
            }
            else
            {
                if (botMaster.teamBlack.botAInstance.Name != "Team8Bot")
                {
                    team8 = botMaster.teamBlack.botAInstance;
                }
                else
                {
                    team8 = botMaster.teamBlack.botBInstance;
                }
            }

            botMaster.resetBotPieces(team8);
            team8.currentBoardState.refresh(convertBoardGrid(gameData.boardGrid));
            return team8.nextMove();
        }*/
    }
}