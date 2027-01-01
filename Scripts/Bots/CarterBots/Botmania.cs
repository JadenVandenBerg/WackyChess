using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;
using static BotHelperFunctions;
using static UndoMoveBotHelperFunctions;
using static HelperFunctions;


public class Botmania : BotTemplate
{
	public Botmania(int botColor)
	{
		color = botColor;
		pieces = new List<Piece>();
		name = "Botmania";
		choosePieces();
	}

    public static List<List<coords>> officialTrackW = new List<List<coords>>
	{
		new List<coords> { new coords(4, 4), new coords(5, 4), new coords(4, 5), new coords(5, 5)},
		new List<coords> { new coords(2, 4), new coords(5, 3), new coords(2, 6)},
		new List<coords> { new coords(1, 8), new coords(8, 8)},
		new List<coords> { new coords(6, 3), new coords(5, 4), new coords(4, 5)},
		new List<coords> { new coords(8, 5), new coords(6, 3), new coords(7, 4)},
		new List<coords> { new coords(5, 8)},
		new List<coords> { new coords(3, 3), new coords(5, 3), new coords(7, 3)},
		new List<coords> { new coords(7, 5), new coords(5, 6), new coords(3, 4)},
		new List<coords> { new coords(1, 4), new coords(8, 4), new coords(4, 5)},
		new List<coords> { new coords(5, 3), new coords(5, 4), new coords(5, 5), new coords(5, 6)},
    };

    public static List<List<coords>> officialTrackB = new List<List<coords>>
    {
        new List<coords> { new coords(4, 5), new coords(5, 5), new coords(4, 4), new coords(5, 4)},
        new List<coords> { new coords(2, 5), new coords(5, 6), new coords(2, 3)},
        new List<coords> { new coords(1, 1), new coords(8, 1)},
        new List<coords> { new coords(6, 6), new coords(5, 5), new coords(4, 4)},
        new List<coords> { new coords(8, 4), new coords(6, 6), new coords(7, 5)},
        new List<coords> { new coords(5, 1)},
        new List<coords> { new coords(3, 6), new coords(5, 6), new coords(7, 6)},
        new List<coords> { new coords(7, 4), new coords(5, 3), new coords(3, 5)},
        new List<coords> { new coords(1, 5), new coords(8, 5), new coords(4, 4)},
        new List<coords> { new coords(5, 6), new coords(5, 5), new coords(5, 4), new coords(5, 3)},
    };

    public static List<List<coords>> testTrackW = new List<List<coords>>
	{
        new List<coords> { new coords(3, 3), new coords(5, 3), new coords(4, 3)},
        new List<coords> { new coords(4, 3), new coords(5, 5), new coords(6, 4)},
        new List<coords> { new coords(6, 3), new coords(3, 8), new coords(5, 7)},
        new List<coords> { new coords(3, 3), new coords(4, 4), new coords(5, 5)},
        new List<coords> { new coords(4, 7), new coords(3, 5), new coords(7, 4)},
    };

    public static List<List<coords>> testTrackB = new List<List<coords>>
    {
        new List<coords> { new coords(3, 6), new coords(5, 6), new coords(4, 6)},
        new List<coords> { new coords(4, 6), new coords(5, 4), new coords(6, 5)},
        new List<coords> { new coords(6, 6), new coords(3, 1), new coords(5, 2)},
        new List<coords> { new coords(3, 6), new coords(4, 5), new coords(5, 4)},
        new List<coords> { new coords(4, 2), new coords(3, 4), new coords(7, 5)},
    };

    public static List<coords> testTrack1 = new List<coords> { new coords(3, 3), new coords(5, 3), new coords(4,3)};
    public static List<coords> testTrack1b = new List<coords> { new coords(3, 6), new coords(5, 6), new coords(4, 6) };

    override

	public NextMove nextMove()
	{
		float bestMoveDiff = -1000;
		List<NextMove> validMoves = new List<NextMove>();
		List<NextMove> allMoves = getAllPossibleBotMovesAndAbilities(this, this.currentBoardState, this.color);

		foreach (NextMove nextMove in allMoves)
		{
			Piece piece;
			coords coords;
			string moveType = nextMove.moveType;

			if (moveType == "move")
			{
				Move mv = nextMove.move;

				piece = mv.p;
				coords = mv.coords;
			}
			else
			{
				PieceAbility pa = nextMove.ability;

				piece = pa.piece;
				coords = pa.coords;
			}

			BoardState originalBoardState = this.currentBoardState;

			BoardState cloneState;
			if (moveType == "move")
			{
				cloneState = simulatePieceMove(this, this.currentBoardState, piece, coords);
			}
			else
			{
				cloneState = simulatePieceAbility(this, this.currentBoardState, nextMove.ability);
			}
			this.currentBoardState = cloneState;

			List<float> pointsOnBoard = getPointsOnBoardState(cloneState, true);
			float botPoints = this.color == 1 ? pointsOnBoard[0] : pointsOnBoard[1];
			float oppPoints = this.color == -1 ? pointsOnBoard[0] : pointsOnBoard[1];


			float diff = botPoints - oppPoints;
			if (diff >= bestMoveDiff)
			{
				if (diff > bestMoveDiff)
				{
					validMoves.Clear();
				}

				bestMoveDiff = diff;
				validMoves.Add(nextMove);
			}

			this.currentBoardState = originalBoardState;
		}

		System.Random rand = new System.Random();
		int rndIdx = rand.Next(validMoves.Count);

		NextMove move = validMoves[rndIdx];

		if (move.moveType == "move")
		{
			move.move.p = getOriginalPieceFromClone(move.move.p);
		}
		else
		{
			move.ability.piece = getOriginalPieceFromClone(move.ability.piece);
		}
        return move;
	}
}

