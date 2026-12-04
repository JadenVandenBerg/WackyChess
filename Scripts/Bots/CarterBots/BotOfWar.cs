using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using static BotHelperFunctions;
using static UndoMoveBotHelperFunctions;
using System;
using static HelperFunctions;
using Unity.VisualScripting;

public class BotOfWar : BotTemplate
{
	public BotOfWar(int botColor)
	{
		color = botColor;
		pieces = new List<Piece>();
		name = "Bot of War";
		choosePieces();
	}

	private bool isGuarded(BotTemplate bot, BoardState bs, int color, coords coords)
	{
		bool isGuarded = false;
		var attacks = getAllPossibleBotMoves(bot, bs, color);

		string coordsStr = "";
		coordsStr += (coords.x).ToString();
		coordsStr += (coords.y).ToString();

		foreach (var piece in attacks.pieceMoveList)
		{
			foreach (var attack in piece.moves)
			{
				string attackStr = "";
				attackStr += (attack.x).ToString();
				attackStr += (attack.y).ToString();
				if (attackStr == coordsStr)
				{
					isGuarded = true;
				}
			}
		}
		return isGuarded;
	}

	Dictionary<string, coords> oppPiecePositions = new Dictionary<string, coords>();

	override

	public NextMove nextMove()
	{ 

		List<coords> hiddenSquares = new List<coords>();
        List<Piece> piecesOnBoard_ = getPiecesOnBoardState(this.currentBoardState, this.color);
        List<Piece> piecesOnBoardOpp_ = getPiecesOnBoardState(this.currentBoardState, this.color * -1);

        /* create list of unseen squares */
        for (int x = 1; x < 9; x++)
		{
			for (int y = 1; y < 9; y++)
			{
				coords cords = new coords(x, y);
				hiddenSquares.Add(cords);
				bool colorOnSquare = false;
				foreach (Piece piece in piecesOnBoard_)
				{
					if (piece.position.x == cords.x && piece.position.y == cords.y)
					{
						colorOnSquare = true;
					}
				}

				if (colorOnSquare == true || isGuarded(this, this.currentBoardState, this.color, cords))
				{
					hiddenSquares.Remove(cords);
				}
			}
		}

		/* highlight and remove opp pieces from unseen squares */
		foreach (coords square in hiddenSquares)
		{

			int x = square.x;
			int y = square.y;

			highlightSquare(findSquare(x, y), Color.gray);

			this.currentBoardState.boardGrid[x - 1, y - 1].Clear();

		}

        foreach (Piece piece1_ in piecesOnBoardOpp_)
		{
			/* add opp pieces back to the boardgrid in positions they were last seen */
			if (hiddenSquares.Contains(piece1_.position))
			{
				if (oppPiecePositions.ContainsKey(piece1_.name))
				{
					if (hiddenSquares.Contains(oppPiecePositions[piece1_.name]) == false)
					{
						oppPiecePositions.Remove(piece1_.name);
					}
					else
					{
                        this.currentBoardState.boardGrid[oppPiecePositions[piece1_.name].x - 1, oppPiecePositions[piece1_.name].y - 1].Add(piece1_);
                    }
				}
			}

			/* update positions for pieces you can see */
			else
			{
				oppPiecePositions[piece1_.name] = piece1_.position;
			}
		}

		List<string> deadPieces = new List<string>();
		foreach (string name in oppPiecePositions.Keys)
		{
			bool dead = true;
			foreach (Piece piece in piecesOnBoardOpp_)
			{
				if (piece.name == name)
				{
					dead = false;
				}
			}

            if (dead)
            {
                deadPieces.Add(name);
            }
        }

        foreach (string deadPiece in deadPieces)
        {
            oppPiecePositions.Remove(deadPiece);
        }

        List<coords> oppPosList2 = oppPiecePositions.Values.ToList();

        foreach (coords pos in oppPosList2)
		{

			int x = pos.x;
			int y = pos.y;

			highlightSquare(findSquare(x, y), Color.brown);

		}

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

			UndoMove undo;

			if (moveType == "move")
			{
				undo = undo_simulatePieceMove(this.currentBoardState, piece, new coords(coords.x, coords.y));
			}
			else
			{
				undo = undo_simulatePieceAbility(this.currentBoardState, nextMove.ability);
			}

			coords kingPos = new coords(-1, -1);
			List<Piece> piecesOnBoard1 = getPiecesOnBoardState(this.currentBoardState, this.color);
			foreach (Piece item in piecesOnBoard1)
			{
				if (item.baseType == "King")
				{
					kingPos = item.position;
				}
			}

			bool inCheck = isGuarded(this, this.currentBoardState, this.color * -1, kingPos);

			List<NextMove> allMovesOpp = getAllPossibleBotMovesAndAbilities(this, this.currentBoardState, this.color * -1);

			float bestOppMoveDiff = +1000;

			foreach (NextMove nextMoveOpp in allMovesOpp)
			{
				Piece pieceOpp;
				coords coordsOpp;

				string moveTypeOpp = nextMoveOpp.moveType;

				if (moveTypeOpp == "move")
				{
					Move mv = nextMoveOpp.move;

					pieceOpp = mv.p;
					coordsOpp = mv.coords;
				}
				else
				{
					PieceAbility pa = nextMoveOpp.ability;

					pieceOpp = pa.piece;
					coordsOpp = pa.coords;
				}

				UndoMove undo_ = null;

				if (moveTypeOpp == "move")
				{
					undo_ = undo_simulatePieceMove(this.currentBoardState, pieceOpp, new coords(coordsOpp.x, coordsOpp.y));
				}
				else
				{
					undo_ = undo_simulatePieceAbility(this.currentBoardState, nextMoveOpp.ability);
				}

				List<NextMove> allMoves2 = getAllPossibleBotMovesAndAbilities(this, this.currentBoardState, this.color);

				float bestMoveDiff2 = -1000;

				foreach (NextMove nextMove2 in allMoves2)
				{
					Piece piece2;
					coords coords2;
					string moveType2 = nextMove2.moveType;

					if (moveType2 == "move")
					{
						Move mv2 = nextMove2.move;

						piece2 = mv2.p;
						coords2 = mv2.coords;
					}
					else
					{
						PieceAbility pa2 = nextMove2.ability;

						piece2 = pa2.piece;
						coords2 = pa2.coords;
					}

					UndoMove undo2 = null;

					if (moveType2 == "move")
					{
						undo2 = undo_simulatePieceMove(this.currentBoardState, piece2, new coords(coords2.x, coords2.y));
					}
					else
					{
						undo2 = undo_simulatePieceAbility(this.currentBoardState, nextMove2.ability);
					}

					List<float> pointsOnBoard = getPointsOnBoardState(this.currentBoardState, true);
					float botPoints = this.color == 1 ? pointsOnBoard[0] : pointsOnBoard[1];
					float oppPoints = this.color == -1 ? pointsOnBoard[0] : pointsOnBoard[1];

					if (inCheck == true)
					{
						botPoints -= 100;
					}

					float diff = botPoints - oppPoints;
					if (diff > bestMoveDiff2)
					{
						bestMoveDiff2 = diff;
					}

					undoMove(undo2, this.currentBoardState);

				}

				if (bestOppMoveDiff > bestMoveDiff2)
				{
					bestOppMoveDiff = bestMoveDiff2;
				}

				undoMove(undo_, this.currentBoardState);
			}

			if (bestOppMoveDiff >= bestMoveDiff)
			{
				if (bestOppMoveDiff > bestMoveDiff)
				{
					validMoves.Clear();
				}

				bestMoveDiff = bestOppMoveDiff;
				validMoves.Add(nextMove);
			}

			undoMove(undo, this.currentBoardState);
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