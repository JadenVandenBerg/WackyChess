using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using static BotHelperFunctions;

public class DeepBotGalactic : BotTemplate
{
    int numberOfMoves = 3;
    int depth = 10;
    List<NextMove> allMyMoves = new List<NextMove>();
    List<BoardState> allMyBoardStates = new List<BoardState>();
    //The constructor, this function gets called when a new OneMoveBot is initialized
    //Ie. BotTemplate botWhite = new OneMoveBot(1);
    //1 is white, -1 is black
    public DeepBotGalactic(int botColor)
    {
        //Initialize variables, do not change anything here but name
        color = botColor;
        pieces = new List<Piece>();
        name = "Deep Bot Galactic";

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

    public List<NextMove> getMoves(BoardState bs)
    {
        List<NextMove> allMoves = getAllPossibleBotMovesAndAbilities(this, bs, this.color);
        List<NextMove> randomMoves = new List<NextMove>();

        System.Random rand = new System.Random();

        for (int i = 0; i < numberOfMoves; i++)
        {
            int rndIdx = rand.Next(allMoves.Count);
            randomMoves.Add(allMoves[rndIdx]);
            allMoves.Remove(allMoves[rndIdx]);
        }

        return randomMoves;
    }

    public List<BoardState> calculateLayer(BoardState boardState)
    {
        for (int i = 0; i < allMyMoves.Count; i++)
        {
            List<NextMove> randomMoves = getMoves(boardState);
            foreach (NextMove move in randomMoves)
            {

            }
        }
        return new List<BoardState>();
    }

    override
    public NextMove nextMove()
    {
        List<float> pointsOnBoard = getPointsOnBoardState(this.currentBoardState, true);
        float botPoints = this.color == 1 ? pointsOnBoard[0] : pointsOnBoard[1];
        float oppPoints = this.color == -1 ? pointsOnBoard[0] : pointsOnBoard[1];
        float overallPts = botPoints - oppPoints;

        List<NextMove> validMoves = new List<NextMove>();
        List<BoardState> cloneStates = new List<BoardState>();

        List<NextMove> randomMoves = getMoves(this.currentBoardState);
        foreach (NextMove move5 in randomMoves)
        {
            BoardState cloneState = simulateMove(this.currentBoardState, move5);
            for (int i = 0; i < depth; i++)
            {
                calculateLayer(cloneState);
            }
        }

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