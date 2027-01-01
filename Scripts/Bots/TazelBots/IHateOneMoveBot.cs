using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using static BotHelperFunctions;

public class IHateOneMoveBot : BotTemplate
{
    int turn = 0;
    //The constructor, this function gets called when a new OneMoveBot is initialized
    //Ie. BotTemplate botWhite = new OneMoveBot(1);
    //1 is white, -1 is black
    public IHateOneMoveBot(int botColor)
    {
        //Initialize variables, do not change anything here but name
        color = botColor;
        pieces = new List<Piece>();
        name = "I Hate One Move Bot";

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

    override
    public NextMove nextMove()
    {
        turn += 1;
        List<NextMove> validMoves = new List<NextMove>();
        List<NextMove> allMoves = getAllPossibleBotMovesAndAbilities(this, this.currentBoardState, this.color);

        //Initialize for later
        double bestPoints = -10000;

        foreach (NextMove nextMove in allMoves)
        {
            BoardState cloneState = simulateMove(this.currentBoardState, nextMove);

            double bestOppPoints = -10000;
            BoardState oppMoveBoardState = this.currentBoardState;
            //The currentBoardState is just a placeholder so there is no errors.
            //It will always be a clonestate2

            List<NextMove> allMovesOpp = getAllPossibleBotMovesAndAbilities(this, cloneState, this.color * -1);
            //TODO: Weed out bad opponent moves.
            foreach (NextMove nextMoveOpp in allMovesOpp)
            {
                BoardState cloneState2 = simulateMove(cloneState, nextMoveOpp);
                //TODO: Weed out bad moves
                List<NextMove> allMovesSecond = getAllPossibleBotMovesAndAbilities(this, cloneState2, this.color);
                foreach (NextMove nextMoveSecond in allMovesSecond)
                {
                    List<float> pointsOnBoardOpp = getPointsOnBoardState(cloneState2, true);
                    float myPointsOpp = this.color == 1 ? pointsOnBoardOpp[0] : pointsOnBoardOpp[1];
                    float oppPointsOpp = this.color == -1 ? pointsOnBoardOpp[0] : pointsOnBoardOpp[1];

                    double totalPtsOpp = oppPointsOpp - myPointsOpp;

                    if (totalPtsOpp > bestOppPoints)
                    {
                        bestOppPoints = totalPtsOpp;
                        oppMoveBoardState = cloneState;
                    }
                }
            }

            List<float> pointsOnBoard = getPointsOnBoardState(oppMoveBoardState, true);
            float myPoints = this.color == 1 ? pointsOnBoard[0] : pointsOnBoard[1];
            float oppPoints = this.color == -1 ? pointsOnBoard[0] : pointsOnBoard[1];

            double totalPts = myPoints - oppPoints;

            if (totalPts >= bestPoints)
            {
                if (totalPts > bestPoints)
                {
                    validMoves.Clear();
                    bestPoints = totalPts;
                }
                validMoves.Add(nextMove);
            }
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