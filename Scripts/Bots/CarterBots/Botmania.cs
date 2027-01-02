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

    public static List<coords> testTrack1 = new List<coords> { new coords(3, 3), new coords(5, 3), new coords(4, 3)};
    public static List<coords> testTrack1b = new List<coords> { new coords(3, 6), new coords(5, 6), new coords(4, 6)};

    /*List<coords> oppCps;
    bool firstTurn = true;*/

    List<coords> targetCoordsList = new List<coords> { new coords(1, 1), new coords(1, 8), new coords(8, 8), new coords(8, 1)};
    coords targetCoords = new coords(1, 1);
    int targetIndex = 1;

    override

	public NextMove nextMove()
	{
        /*if (firstTurn)
        {
            foreach (coords checkpoint_ in this.checkpoints)
            {
                coords oppCp = checkpoint_;
                oppCp.y = oppCp.y * -1 + 9;
            }
        }*/

        if (!this.finished)
        {
            foreach (coords checkpoint_ in this.checkpoints)
            {
                highlightSquare(findSquare(checkpoint_.x, checkpoint_.y), Color.blue);
            }

            float bestMoveDiff = -1000;
            List<NextMove> validMoves = new List<NextMove>();
            List<NextMove> allMoves = getAllPossibleBotMovesAndAbilities(this, this.currentBoardState, this.color);

            foreach (NextMove nextMove in allMoves)
            {
                float diff = 0;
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

                List<Piece> piecesOnBoard = getPiecesOnBoardState(cloneState, this.color);

                foreach (Piece piece1 in piecesOnBoard)
                {
                    if (this.checkpoints.Contains(piece1.position))
                    {
                        diff += 1000000;
                    }
                }

                if (diff == 0)
                {
                    foreach (coords checkpoint in this.checkpoints)
                    {
                        foreach (Piece piece1 in piecesOnBoard)
                        {
                            float distance;
                            float distanceX = Math.Abs(piece1.position.x - checkpoint.x);
                            float distanceY = Math.Abs(piece1.position.y - checkpoint.y);
                            distance = (float)Math.Sqrt(distanceX * distanceX + distanceY * distanceY);
                            diff += 11.32f - distance;
                        }
                    }
                }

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

        else
        {
            if (targetCoords.x != 0 && targetCoords.y != 0)
            {
                highlightSquare(findSquare(targetCoords.x, targetCoords.y), Color.cyan);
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

                List<NextMove> allMovesOpp = getAllPossibleBotMovesAndAbilities(this, cloneState, this.color * -1);

                NextMove bestOppNextMove;
                float bestOppMoveDiff = +1000;

                List<Piece> piecesOnBoard = getPiecesOnBoardState(cloneState, this.color);
                List<Piece> piecesOnBoardOpp = getPiecesOnBoardState(cloneState, this.color * -1);

                float botPointsT = 0;

                foreach (Piece item in piecesOnBoard)
                {
                    float distance = -14;
                    if (targetCoords.x == -1)
                    {
                        distance += 0;
                    }
                    else
                    {
                        distance += Math.Abs(item.position.x - targetCoords.x) + Math.Abs(item.position.y - targetCoords.y);
                    }
                    botPointsT += (distance * -1) / 2;
                }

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

                    BoardState originalBoardState_ = this.currentBoardState;
                    BoardState cloneState_;
                    if (moveTypeOpp == "move")
                    {
                        cloneState_ = simulatePieceMove(this, this.currentBoardState, pieceOpp, coordsOpp);
                    }
                    else
                    {
                        cloneState_ = simulatePieceAbility(this, this.currentBoardState, nextMoveOpp.ability);
                    }
                    this.currentBoardState = originalBoardState_;

                    List<float> pointsOnBoard = getPointsOnBoardState(cloneState_, true);
                    float botPoints = this.color == 1 ? pointsOnBoard[0] : pointsOnBoard[1];
                    float oppPoints = this.color == -1 ? pointsOnBoard[0] : pointsOnBoard[1];

                    botPoints += botPointsT;

                    float diff = botPoints - oppPoints;
                    if (diff < bestOppMoveDiff)
                    {
                        bestOppMoveDiff = diff;
                        bestOppNextMove = nextMoveOpp;
                    }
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

                this.currentBoardState = originalBoardState;
            }

            System.Random rand = new System.Random();
            int rndIdx = rand.Next(validMoves.Count);

            NextMove move = validMoves[rndIdx];

            bool reachedTarget = false;

            List<Piece> pieces = getPiecesOnBoardState(this.currentBoardState, this.color);

            foreach (Piece piece in pieces)
            {
                if (piece.position.x == targetCoords.x && piece.position.y == targetCoords.y)
                {
                    reachedTarget = true;
                }
            }

            if (move.moveType == "move")
            {
                move.move.p = getOriginalPieceFromClone(move.move.p);
                if (move.move.p.position.x == targetCoords.x && move.move.p.position.y == targetCoords.y)
                {
                    reachedTarget = true;
                }
            }
            else
            {
                move.ability.piece = getOriginalPieceFromClone(move.ability.piece);
            }

            if (reachedTarget)
            {
                targetCoords = targetCoordsList[targetIndex];

                if (targetIndex >= 3)
                {
                    targetIndex = 0;
                }
                else
                {
                    targetIndex += 1;
                }
            }

            return move;
        }
	}
}

