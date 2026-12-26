using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using static BotHelperFunctions;
using System;

public class SpeedrunnerBot2 : BotTemplate
{
    int turn = 0;
    List<BattleSquare> battleSquares = new List<BattleSquare>();
    coords theBattleSquare = new coords(0, 0);

    //The constructor, this function gets called when a new OneMoveBot is initialized
    //Ie. BotTemplate botWhite = new OneMoveBot(1);
    //1 is white, -1 is black
    public SpeedrunnerBot2(int botColor)
    {
        //Initialize variables, do not change anything here but name
        color = botColor;
        pieces = new List<Piece>();
        name = "Speedrunner Bot 2";

        //This function populates the pieces variable
        choosePieces();
    }

    public BoardState simulateMove(BoardState bs, NextMove nextMove)
    {
        BoardState cloneState;
        if (nextMove.moveType == "move")
        {
            cloneState = simulatePieceMove(this, bs, nextMove.move.p, nextMove.move.coords);
        }
        else
        {
            cloneState = simulatePieceAbility(this, bs, nextMove.ability);
        }
        return cloneState;
    }

    public BattleSquare getBattleSquare(coords theBattleSquare)
    {
        foreach (BattleSquare battleSquare in battleSquares)
        {
            if (battleSquare.square.x == theBattleSquare.x && battleSquare.square.y == theBattleSquare.y)
            {
                return battleSquare;
            }
        }
        return null;
    }

    //Must be used in a for loop
    public BoardState modifyBoardState(BoardState bs, int color, int i)
    {
        List<Piece> allPieces = BotHelperFunctions.getPiecesOnBoardState(bs, color);
        BoardState modifiedBoardState = bs;
        foreach (Piece piece in allPieces)
        {
            if (piece.position.x == battleSquares[i].square.x && piece.position.y == battleSquares[i].square.y)
            {
                if (this.color == 1)
                {
                    for (int j = 0; j < modifiedBoardState.whitePieces.Count; j++)
                    {
                        if (modifiedBoardState.whitePieces[j].name == piece.name && modifiedBoardState.whitePieces[j].position.x == piece.position.x && modifiedBoardState.whitePieces[j].position.y == piece.position.y)
                        {
                            for (int k = 0; k < battleSquares.Count; k++)
                            {
                                if (battleSquares[k].square.x == piece.position.x && battleSquares[k].square.y == piece.position.y)
                                {
                                    if (this.color == 1) //White
                                    {
                                        battleSquares[k].points -= piece.points;
                                    }
                                    else
                                    {
                                        battleSquares[k].points += piece.points;
                                    }
                                    break;
                                }
                            }
                            modifiedBoardState.whitePieces.Remove(modifiedBoardState.whitePieces[j]);
                            break;
                        }
                    }
                }
                else
                {
                    for (int j = 0; j < modifiedBoardState.blackPieces.Count; j++)
                    {
                        if (modifiedBoardState.blackPieces[j].name == piece.name && modifiedBoardState.blackPieces[j].position.x == piece.position.x && modifiedBoardState.blackPieces[j].position.y == piece.position.y)
                        {
                            for (int k = 0; k < battleSquares.Count; k++)
                            {
                                if (battleSquares[k].square.x == piece.position.x && battleSquares[k].square.y == piece.position.y)
                                {
                                    if (this.color == -1) //Black
                                    {
                                        battleSquares[k].points -= piece.points;
                                    }
                                    else
                                    {
                                        battleSquares[k].points += piece.points;
                                    }
                                    break;
                                }
                            }
                            modifiedBoardState.blackPieces.Remove(modifiedBoardState.blackPieces[j]);
                            break;
                        }
                    }
                }
            }
        }

        return modifiedBoardState;
    }
    public int populateBattleSquares(BoardState bs)
    {
        battleSquares.Clear();
        for (int i = 0; i < 9; i++)
        {
            for (int j = 0; j < 9; j++)
            {
                BattleSquare newBattleSquare = new BattleSquare();
                newBattleSquare.square = new coords(i, j);
                battleSquares.Add(newBattleSquare);
            }
        }

        for (int i = 0; i < battleSquares.Count; i++)
        {
            BoardState modifiedBoardState = modifyBoardState(bs, this.color, i);

            List<NextMove> allMoves = getAllPossibleBotMovesAndAbilities(this, modifiedBoardState, this.color);
            foreach (NextMove move in allMoves)
            {
                Piece piece0;
                coords coords0;
                string moveType0 = move.moveType;
                if (moveType0 == "move")
                {
                    Move mv = move.move;

                    piece0 = mv.p;
                    coords0 = mv.coords;
                }
                else
                {
                    PieceAbility pa = move.ability;

                    piece0 = pa.piece;
                    coords0 = pa.coords;
                }

                if (piece0.baseType != "Pawn")
                {
                    if (coords0.x == battleSquares[i].square.x && coords0.y == battleSquares[i].square.y)
                    {
                        battleSquares[i].points -= piece0.points;
                        battleSquares[i].numPieces += 1;
                        if (battleSquares[i].leastPoints > piece0.points && piece0.baseType != "King")
                        {
                            battleSquares[i].leastPoints = piece0.points;
                            battleSquares[i].move = move;
                        }
                    }
                }
            }

            List<Piece> allMyPieces = BotHelperFunctions.getPiecesOnBoardState(bs, this.color);

            foreach (Piece myPiece in allMyPieces)
            {
                if (myPiece.baseType == "Pawn") //This also needs a rework to account for all attacks that are not moves.?
                {
                    coords[] attacks = myPiece.attacks;
                    foreach (coords attack in attacks)
                    {
                        if (attack.x == battleSquares[i].square.x && attack.y == battleSquares[i].square.y)
                        {
                            battleSquares[i].points -= myPiece.points; //Consider reworking this.
                            battleSquares[i].numPieces += 1;
                            if (battleSquares[i].leastPoints > myPiece.points)
                            {
                                battleSquares[i].leastPoints = myPiece.points;
                            }
                        }
                    }
                }
            }

            BoardState modifiedBoardStateOpp = modifyBoardState(bs, this.color * -1, i);
            List<NextMove> allMovesOpp = getAllPossibleBotMovesAndAbilities(this, modifiedBoardStateOpp, this.color * -1);
            foreach (NextMove move in allMovesOpp)
            {
                Piece piece0;
                coords coords0;
                string moveType0 = move.moveType;
                if (moveType0 == "move")
                {
                    Move mv = move.move;

                    piece0 = mv.p;
                    coords0 = mv.coords;
                }
                else
                {
                    PieceAbility pa = move.ability;

                    piece0 = pa.piece;
                    coords0 = pa.coords;
                }
                if (coords0.x == battleSquares[i].square.x && coords0.y == battleSquares[i].square.y)
                {
                    battleSquares[i].points += piece0.points;
                    battleSquares[i].numPieces -= 1;
                }
            }

            List<Piece> allOppPieces = BotHelperFunctions.getPiecesOnBoardState(bs, this.color * -1);

            foreach (Piece oppPiece in allOppPieces)
            {
                if (oppPiece.baseType == "Pawn")
                {
                    coords[] attacks = oppPiece.attacks;
                    foreach (coords attack in attacks)
                    {
                        if (attack.x == battleSquares[i].square.x && attack.y == battleSquares[i].square.y)
                        {
                            battleSquares[i].points += oppPiece.points;
                            battleSquares[i].numPieces -= 1;
                        }
                    }
                }
            }
        }

        int battleSquaresWon = 0;
        foreach (BattleSquare battleSquare in battleSquares)
        {
            if (battleSquare.numPieces > 1)
            {
                battleSquaresWon++;
            }
        }

        return battleSquaresWon;
    }

    override
    public NextMove nextMove()
    {
        turn += 1;
        List<NextMove> validMoves = new List<NextMove>();
        List<NextMove> allMoves = getAllPossibleBotMovesAndAbilities(this, this.currentBoardState, this.color);
        List<Piece> allPiecesOpp = BotHelperFunctions.getPiecesOnBoardState(this.currentBoardState, this.color * -1);

        double weakestPoints = 10000;
        double closestToKing = 100;
        Piece oppKingPre = filterPieces("King", this.opponentPieces)[0];
        coords oppKingPosPre = oppKingPre.position;
        foreach (BattleSquare battleSquare in battleSquares)
        {
            if (battleSquare.points <= weakestPoints)
            {
                foreach (Piece oppPiece in allPiecesOpp)
                {
                    if (oppPiece.position.x == battleSquare.square.x && oppPiece.position.y == battleSquare.square.y)
                    {
                        double distanceToKing = Math.Sqrt(Math.Pow(battleSquare.square.y - oppKingPosPre.y, 2) + Math.Pow(battleSquare.square.x - oppKingPosPre.x, 2));
                        if (battleSquare.points == weakestPoints)
                        {
                            if (distanceToKing <= closestToKing)
                            {
                                theBattleSquare = battleSquare.square;
                                closestToKing = distanceToKing;
                            }
                        }
                        else
                        {
                            weakestPoints = battleSquare.points;
                            theBattleSquare = battleSquare.square;
                            closestToKing = distanceToKing;
                        }
                        break;
                    }
                }
            }
        }

        BattleSquare theBattleSquareStats = getBattleSquare(theBattleSquare);

        if (theBattleSquareStats is not null && theBattleSquareStats.numPieces > 0)
        {
            double lowestPoints = 10000;
            foreach (NextMove nextMove in allMoves)
            {
                coords coords;
                Piece piece;

                if (nextMove.moveType == "move")
                {
                    piece = nextMove.move.p;
                    coords = nextMove.move.coords;
                }
                else
                {
                    piece = nextMove.ability.piece;
                    coords = nextMove.ability.coords;
                }

                if (coords.x == theBattleSquare.x && coords.y == theBattleSquare.y)
                {
                    if (piece.points < lowestPoints)
                    {
                        validMoves.Clear();
                        validMoves.Add(nextMove);
                        lowestPoints = piece.points;
                    }
                }
            }
        }
        else
        {
            List<Piece> Pieces2Skip = new List<Piece>();
            foreach (NextMove nextMove in allMoves)
            {
                coords coords;
                Piece piece;

                if (nextMove.moveType == "move")
                {
                    piece = nextMove.move.p;
                    coords = nextMove.move.coords;
                }
                else
                {
                    piece = nextMove.ability.piece;
                    coords = nextMove.ability.coords;
                }

                if (coords.x == theBattleSquare.x && coords.y == theBattleSquare.y)
                {
                    Pieces2Skip.Add(piece);
                }
            }

            foreach (NextMove nextMove in allMoves)
            {
                coords coords;
                Piece piece;

                if (nextMove.moveType == "move")
                {
                    piece = nextMove.move.p;
                    coords = nextMove.move.coords;
                }
                else
                {
                    piece = nextMove.ability.piece;
                    coords = nextMove.ability.coords;
                }

                bool skipSim = false;
                foreach (Piece badPiece in Pieces2Skip)
                {
                    //Are they the same?
                    if (piece.position.x == badPiece.position.x && piece.position.y == badPiece.position.y && piece.name == badPiece.name)
                    {
                        skipSim = true;
                        break;
                    }
                }

                if (skipSim == true) { continue; }

                BoardState clonestate = simulateMove(this.currentBoardState, nextMove);
                List<NextMove> allMovesSecond = getAllPossibleBotMovesAndAbilities(this, clonestate, this.color);

                foreach (NextMove nextMove2 in allMovesSecond)
                {
                    coords coords2;
                    Piece piece2;

                    if (nextMove2.moveType == "move")
                    {
                        piece2 = nextMove2.move.p;
                        coords2 = nextMove2.move.coords;
                    }
                    else
                    {
                        piece2 = nextMove2.ability.piece;
                        coords2 = nextMove2.ability.coords;
                    }

                    if (nextMove2.moveType == "move")
                    {
                        if (coords2.x == theBattleSquare.x && coords2.y == theBattleSquare.y)
                        {
                            validMoves.Add(nextMove);

                            //Make it use weightings


                        }
                    }

                    BoardState clonestate2 = simulateMove(clonestate, nextMove2);
                    List<NextMove> allMovesThird = getAllPossibleBotMovesAndAbilities(this, clonestate2d, this.color);

                    foreach (NextMove nextMove3 in allMovesThird)
                    {
                        coords coords3;
                        Piece piece3;

                        if (nextMove3.moveType == "move")
                        {
                            piece3 = nextMove3.move.p;
                            coords3 = nextMove3.move.coords;
                        }
                        else
                        {
                            piece3 = nextMove3.ability.piece;
                            coords3 = nextMove3.ability.coords;
                        }

                        if (nextMove3.moveType == "move")
                        {
                            if (coords3.x == theBattleSquare.x && coords3.y == theBattleSquare.y)
                            {
                                validMoves.Add(nextMove);

                                //Make it use weightings

                            }
                        }
                    }
                }
            }
        }

        if (validMoves.Count == 0)
        {
            System.Random rand0 = new System.Random();
            int rndIdx0 = rand0.Next(allMoves.Count);
            validMoves.Add(allMoves[rndIdx0]);
            gameData.helper.addBotMessage("Speedrunner Bot 2 didn't return a move, executing random move instead");
        }

        //Pick a random move from our list of tied moves
        System.Random rand = new System.Random();
        int rndIdx = rand.Next(validMoves.Count);

        NextMove move = validMoves[rndIdx];

        //Get the original piece, you can just copy paste this part (ill probably add this to botMaster.cs later)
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