using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using static BotHelperFunctions;
using static UndoMoveBotHelperFunctions;
using System;
using System.Reflection;


public class BotsUniversal : BotTemplate
{
    List<BotTemplate> instances = new List<BotTemplate>();
    List<Type> types = new List<Type>();
    public BotsUniversal(int botColor)
    {
        color = botColor;
        pieces = new List<Piece>();
        name = "Bots Universal";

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

        try
        {
            gameData.helper.addBotMessage(" " + bot.name + " is making a move");
            botMaster.resetBotPieces(bot);
            bot.currentBoardState.refresh(convertBoardGrid(gameData.boardGrid));
            return bot.nextMove();
        }
        catch (Exception e)
        {
            return getRandomBotMove(this);
        }
    }
}