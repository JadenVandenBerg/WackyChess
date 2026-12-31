using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using static BotHelperFunctions;
using System;

public class BattleSquare
{
    public coords square;
    public double points;
    public int numPieces;
    public NextMove move;
    public float leastPoints;
}

public class Hit
{
    public Piece piece;
    public double points;
}

public class BattleBot : BotTemplate
{
    int turn = 0;
    const int checkWeight = 25;
    const int battleSquareWeight = 5;
    const double layer2CaptureDampener = 0.75;
    //const string debugMap = "disabled";
    List<BattleSquare> battleSquares = new List<BattleSquare>();
    List<Piece> endageredPieces = new List<Piece>();
    double endageredTotal = 0;
    coords theBattleSquare = new coords(0, 0);
    //List<>

    //The constructor, this function gets called when a new OneMoveBot is initialized
    //Ie. BotTemplate botWhite = new OneMoveBot(1);
    //1 is white, -1 is black

    //Sits one turn away from mate for some reason.
    //Battle bot's current weaknesses, aggro bot weaknesses (edgecases, doesn't see pins)
    //Basically no defense, e.g. move to take pieces.
    //I think the battleSquare math is off.
    //Check if the piece is pinned, if it is do something about it
    //Check if the opponent is going to kill a piece or check me within two turns, if they are do something about it.

    //Defense
    //Battle squares
    // Defusers
    // Better checkmating
    //Won't kill king cuz its not safe!?

    public BattleBot(int botColor)
    {
        //Initialize variables, do not change anything here but name
        color = botColor;
        pieces = new List<Piece>();
        name = "Battle Bot";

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

    public bool checkForSafeMove(BoardState bs, NextMove nextMove)
    {
        Piece oppKing = filterPieces("King", this.opponentPieces)[0];
        coords oppKingPos = oppKing.position;
        List<NextMove> allMovesOpp = getAllPossibleBotMovesAndAbilities(this, bs, this.color * -1);
        List<Piece> allPiecesOpp = BotHelperFunctions.getPiecesOnBoardState(bs, this.color * -1);
        Piece piece;
        coords coords;
        string moveType = nextMove.moveType;
        bool cull = false;
        bool skipSim = false;
        bool invinsible = false;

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

        if (HelperFunctions.checkState(piece, PieceState.Medusa))
        {
            foreach (Piece oppPiece in allPiecesOpp)
            {
                if (coords.x == oppPiece.position.x && coords.y == oppPiece.position.y)
                {
                    invinsible = true;
                }
            }
        }

        if (HelperFunctions.checkState(piece, PieceState.CaptureTheFlag))
        {
            if (this.color == 1)
            {
                if (coords.y < 3)
                {
                    invinsible = true;
                }
            }
            else
            {
                if (coords.y > 6)
                {
                    invinsible = true;
                }
            }
        }

        if (HelperFunctions.checkState(piece, PieceState.Crook) || HelperFunctions.checkState(piece, PieceState.Dematerialized)) //Change to piece states and such do the same for protect function
        // || piece.collateralType == 1
        {
            invinsible = true;
        }

        //Infinite Pieces
        if (piece.lives == -1)
        {
            if (piece.position.x != piece.startSquare.x || piece.position.y != piece.startSquare.y)
            {
                invinsible = true;
            }
        }

        if (invinsible == false)
        {
            foreach (Piece oppPiece in allPiecesOpp)
            {
                if (oppPiece.baseType == "Pawn")
                {
                    coords[] attacks = oppPiece.attacks;
                    foreach (coords attack in attacks)
                    {
                        if (attack.x == coords.x && attack.y == coords.y)
                        {
                            cull = true;
                        }
                    }
                }
            }

            if (cull == false)
            {
                foreach (NextMove oppMove in allMovesOpp)
                {
                    Piece badPiece;
                    coords badCoords;
                    string moveTypeOpp = oppMove.moveType;

                    if (moveTypeOpp == "move")
                    {
                        Move mv = oppMove.move;

                        badPiece = mv.p;
                        badCoords = mv.coords;
                    }
                    else
                    {
                        PieceAbility pa = oppMove.ability;

                        badPiece = pa.piece;
                        badCoords = pa.coords;
                    }

                    if (badPiece is null)
                    {
                        //gameData.helper.addBotMessage("Crash dodged");
                        cull = true;
                    }
                    if (coords.x == badCoords.x && coords.y == badCoords.y && cull == false)
                    {
                        if (coords.x != badPiece.position.x || coords.y != badPiece.position.y)
                        {
                            if (badPiece.baseType == "King" && HelperFunctions.checkState(badPiece, PieceState.Delayed) == false)
                            {
                                BoardState cloneStateOppKing;
                                if (moveTypeOpp == "move")
                                {
                                    cloneStateOppKing = simulatePieceMove(this, this.currentBoardState, badPiece, badCoords);
                                }
                                else
                                {
                                    cloneStateOppKing = simulatePieceAbility(this, this.currentBoardState, oppMove.ability);
                                }

                                bool pieceProtected = false;
                                List<NextMove> allMoves3rd = getAllPossibleBotMovesAndAbilities(this, bs, this.color * 1);
                                foreach (NextMove simMove in allMoves3rd)
                                {
                                    Piece simPiece;
                                    coords simCoords;
                                    string moveTypeSim = simMove.moveType;

                                    if (moveTypeSim == "move")
                                    {
                                        Move mv = simMove.move;

                                        simPiece = mv.p;
                                        simCoords = mv.coords;
                                    }
                                    else
                                    {
                                        PieceAbility pa = simMove.ability;

                                        simPiece = pa.piece;
                                        simCoords = pa.coords;
                                    }

                                    if (simCoords.x == oppKingPos.x && simCoords.y == oppKingPos.y)
                                    {
                                        pieceProtected = true;
                                    }
                                }

                                if (pieceProtected == false)
                                {
                                    //gameData.helper.addBotMessage("Caught something without simulating (king)");
                                    cull = true;
                                }
                            }
                            else if (badPiece.baseType != "King")
                            {
                                skipSim = true;
                                for (int i = 0; i < battleSquares.Count; i++)
                                {
                                    if (coords.x == battleSquares[i].square.x && coords.y == battleSquares[i].square.y)
                                    {
                                        //Maybef only accept the zeros here if the
                                        //Bot is winning and willing to trade
                                        if (battleSquares[i].numPieces <= 0)
                                        {
                                            cull = true;
                                        }
                                        else if (battleSquares[i].points <= 0)
                                        {
                                            cull = true;
                                        }
                                    }
                                }
                                //gameData.helper.addBotMessage("Caught something without simulating");
                                cull = true;
                                //gameData.helper.addBotMessage("Caught something without simulating");
                            }
                        }
                    }
                }
            }

            if (cull == false && skipSim == false)
            {
                BoardState clonestate = simulateMove(bs, nextMove);
                List<NextMove> allMovesOpp2 = getAllPossibleBotMovesAndAbilities(this, clonestate, this.color * -1);

                foreach (NextMove oppMove in allMovesOpp2)
                {
                    //simulateMove
                    Piece badPiece;
                    coords badCoords;
                    string moveTypeOpp = oppMove.moveType;

                    if (moveTypeOpp == "move")
                    {
                        Move mv = oppMove.move;

                        badPiece = mv.p;
                        badCoords = mv.coords;
                    }
                    else
                    {
                        PieceAbility pa = oppMove.ability;

                        badPiece = pa.piece;
                        badCoords = pa.coords;
                    }
                    if (badCoords.x == coords.x && badCoords.y == coords.y)
                    {
                        cull = true;
                    }
                }
            }
        }

        return !cull;
    }

    override
    public NextMove nextMove()
    {
        turn += 1;
        List<NextMove> validMoves = new List<NextMove>();
        List<NextMove> allMoves = getAllPossibleBotMovesAndAbilities(this, this.currentBoardState, this.color);
        int squaresWon = populateBattleSquares(this.currentBoardState);
        List<Piece> allPiecesOpp = BotHelperFunctions.getPiecesOnBoardState(this.currentBoardState, this.color * -1);

        List<float> pointsOnBoard = getPointsOnBoardState(this.currentBoardState, true);
        float botPoints = this.color == 1 ? pointsOnBoard[0] : pointsOnBoard[1];
        float oppPoints = this.color == -1 ? pointsOnBoard[0] : pointsOnBoard[1];
        float overallPts = botPoints - oppPoints;

        /*if (debugMap == "number")
        {
            foreach (BattleSquare battleSquare in battleSquares)
            {
                if (battleSquare.numPieces == 0)
                {
                    HelperFunctions.highlightSquare(HelperFunctions.findSquare(battleSquare.square.x, battleSquare.square.y), Color.yellow);
                }
                else if (battleSquare.numPieces * this.color > 0)
                {
                    HelperFunctions.highlightSquare(HelperFunctions.findSquare(battleSquare.square.x, battleSquare.square.y), Color.white);
                }
                else
                {
                    HelperFunctions.highlightSquare(HelperFunctions.findSquare(battleSquare.square.x, battleSquare.square.y), Color.black);
                }
            }
        }
        else if (debugMap == "points")
        {
            foreach (BattleSquare battleSquare in battleSquares)
            {
                if (battleSquare.points == 0)
                {
                    HelperFunctions.highlightSquare(HelperFunctions.findSquare(battleSquare.square.x, battleSquare.square.y), Color.yellow);
                }
                else if (battleSquare.points * this.color > 0)
                {
                    HelperFunctions.highlightSquare(HelperFunctions.findSquare(battleSquare.square.x, battleSquare.square.y), Color.black);
                }
                else
                {
                    HelperFunctions.highlightSquare(HelperFunctions.findSquare(battleSquare.square.x, battleSquare.square.y), Color.white);
                }
            }
        }*/

        /*if (theBattleSquare.x == 0) //If there is no battlesquare
        {
            System.Random randPiece = new System.Random();
            int index = randPiece.Next(allPiecesOpp.Count);
            theBattleSquare = allPiecesOpp[index].position;

        }*/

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

        HelperFunctions.highlightSquare(HelperFunctions.findSquare(theBattleSquare.x, theBattleSquare.y), Color.orange);

        bool onlyDaKing = true;
        endageredTotal = 0;

        if (validMoves.Count == 0)
        {
            //Setup
            List<coords> dangerSquares = new List<coords>();
            List<Hit> hitlist = new List<Hit>();
            //bool inCheck = false;
            List<NextMove> allMovesOpp = getAllPossibleBotMovesAndAbilities(this, this.currentBoardState, this.color * -1);
            List<Piece> allPieces = BotHelperFunctions.getPiecesOnBoardState(this.currentBoardState, this.color);

            foreach (NextMove oppMove in allMovesOpp)
            {
                coords oppCoords;
                Piece oppPiece;

                if (oppMove.moveType == "move")
                {
                    oppPiece = oppMove.move.p;
                    oppCoords = oppMove.move.coords;
                    if (oppPiece.baseType != "King")
                    {
                        onlyDaKing = false;
                    }
                }
                else
                {
                    oppPiece = oppMove.ability.piece;
                    oppCoords = oppMove.ability.coords;
                    if (oppPiece.baseType != "King")
                    {
                        onlyDaKing = false;
                    }
                }
                //Add defuser support
                if (oppPiece.collateralType == 0)
                {
                    foreach (Piece piece in allPieces)
                    {
                        if (oppCoords.x == piece.position.x && oppCoords.y == piece.position.y)
                        {
                            dangerSquares.Add(piece.position);
                            dangerSquares.Add(new coords(piece.position.x + 1, piece.position.y));
                            dangerSquares.Add(new coords(piece.position.x - 1, piece.position.y));
                            dangerSquares.Add(new coords(piece.position.x + 1, piece.position.y + 1));
                            dangerSquares.Add(new coords(piece.position.x + 1, piece.position.y - 1));
                            dangerSquares.Add(new coords(piece.position.x, piece.position.y + 1));
                            dangerSquares.Add(new coords(piece.position.x, piece.position.y - 1));
                            dangerSquares.Add(new coords(piece.position.x - 1, piece.position.y + 1));
                            dangerSquares.Add(new coords(piece.position.x - 1, piece.position.y - 1));
                        }
                    }
                }
            }

            foreach (NextMove oppMove in allMovesOpp)
            {
                coords oppCoords;
                Piece oppPiece;

                if (oppMove.moveType == "move")
                {
                    oppPiece = oppMove.move.p;
                    oppCoords = oppMove.move.coords;
                }
                else
                {
                    oppPiece = oppMove.ability.piece;
                    oppCoords = oppMove.ability.coords;
                }

                foreach (Piece piece in allPieces)
                {
                    if (piece.collateralType == 1)
                    {
                        if (oppCoords.x == piece.position.x && oppCoords.y == piece.position.y)
                        {
                            dangerSquares.Add(piece.position);
                            dangerSquares.Add(new coords(piece.position.x + 1, piece.position.y));
                            dangerSquares.Add(new coords(piece.position.x - 1, piece.position.y));
                            dangerSquares.Add(new coords(piece.position.x + 1, piece.position.y + 1));
                            dangerSquares.Add(new coords(piece.position.x + 1, piece.position.y - 1));
                            dangerSquares.Add(new coords(piece.position.x, piece.position.y + 1));
                            dangerSquares.Add(new coords(piece.position.x, piece.position.y - 1));
                            dangerSquares.Add(new coords(piece.position.x - 1, piece.position.y + 1));
                            dangerSquares.Add(new coords(piece.position.x - 1, piece.position.y - 1));
                        }
                    }
                }

                foreach (Piece piece in allPieces)
                {
                    bool endagered = false;

                    if (endagered == false)
                    {
                        if (oppCoords.x == piece.position.x && oppCoords.y == piece.position.y)
                        {
                            /*for (int i = 0; i < battleSquares.Count; i++)
                            {
                                if (battleSquares[i].square.x == piece.position.x && battleSquares[i].square.y == piece.position.y)
                                {
                                    if ((battleSquares[i].points > 0 && battleSquares[i].numPieces > 0) == false)
                                    {
                                        endageredPieces.Add(piece);
                                        endagered = true;
                                    }
                                    break;
                                }
                            }*/
                            endageredPieces.Add(piece);
                            endageredTotal += piece.points;
                            endagered = true;
                            /*if (piece.baseType == "King")
                            {
                                inCheck = true;
                            }*/
                        }
                    }

                    if (endagered == false)
                    {
                        DelayedQueue delayedQueue = this.currentBoardState.delayedQueue;
                        foreach (PieceMove item in delayedQueue._items)
                        {
                            if (item.coords.x == piece.position.x && item.coords.y == piece.position.y && item.piece.color == this.color * -1)
                            {
                                endageredPieces.Add(piece);
                                endageredTotal += piece.points;
                                endagered = true;
                                /*if (piece.baseType == "King")
                                {
                                    inCheck = true;
                                }*/
                            }
                        }
                    }

                    if (endagered == false)
                    {
                        foreach (coords square in dangerSquares)
                        {
                            if (square.x == piece.position.x && square.y == piece.position.y)
                            {
                                endageredPieces.Add(piece);
                                endageredTotal += piece.points;
                                endagered = true;
                                /*if (piece.baseType == "King")
                                {
                                    inCheck = true;
                                }*/
                            }
                        }
                    }

                    BoardState oppCloneState = simulateMove(this.currentBoardState, oppMove);
                    List<Piece> allPieces2 = BotHelperFunctions.getPiecesOnBoardState(oppCloneState, this.color);
                    if (endagered == false)
                    {
                        bool chilling = false;
                        foreach (Piece piece2 in allPieces2)
                        {
                            if (piece2.name == piece.name)
                            {
                                chilling = true;
                            }
                        }
                        if (chilling == false)
                        {
                            endageredPieces.Add(piece);
                            endageredTotal += piece.points;
                            /*if (piece.baseType == "King")
                            {
                                inCheck = true;
                            }*/
                        }
                    }

                    List<NextMove> allMovesOppPrep = getAllPossibleBotMovesAndAbilities(this, this.currentBoardState, this.color * -1);

                    foreach (NextMove nextMoveOppPrep in allMovesOppPrep)
                    {

                        coords oppCoordsD2;
                        Piece oppPieceD2;

                        if (nextMoveOppPrep.moveType == "move")
                        {
                            oppPieceD2 = nextMoveOppPrep.move.p;
                            oppCoordsD2 = nextMoveOppPrep.move.coords;
                        }
                        else
                        {
                            oppPieceD2 = nextMoveOppPrep.ability.piece;
                            oppCoordsD2 = nextMoveOppPrep.ability.coords;
                        }

                        foreach (Piece myPiecePrep in allPieces2)
                        {
                            coords pos = myPiecePrep.position;
                            if (oppCoordsD2.x == pos.x && oppCoordsD2.y == pos.y)
                            {
                                Hit hit = new Hit();
                                hit.piece = oppPieceD2;
                                hit.points = myPiecePrep.points;
                                hitlist.Add(hit);
                            }
                            //Add explosive support
                            //Make the bot check the hitlist while evaluating its move.
                        }
                    }
                }
            }

            double bestMove = -1000;
            foreach (NextMove nextMove in allMoves)
            {
                Piece myPiece;
                coords myCoords;

                if (nextMove.moveType == "move")
                {
                    Move mv = nextMove.move;

                    myPiece = mv.p;
                    myCoords = mv.coords;
                }
                else
                {
                    PieceAbility pa = nextMove.ability;

                    myPiece = pa.piece;
                    myCoords = pa.coords;
                }

                double movePoints = 0;
                bool moveSafe = true;

                if (checkForSafeMove(this.currentBoardState, nextMove) == false)
                {
                    if (myPiece.points > 0)
                    {
                        movePoints -= myPiece.points * 5;
                    }
                    movePoints -= 1;
                    moveSafe = false;
                    if (myPiece.baseType == "King") { continue; }
                }

                //If the piece is in danger
                bool isEndageredPiece = false;

                foreach (Piece endageredPiece in endageredPieces)
                {
                    if (endageredPiece.name == myPiece.name && endageredPiece.position.x == myPiece.position.x && endageredPiece.position.y == myPiece.position.y)
                    {
                        isEndageredPiece = true;
                        break;
                    }
                }

                if (HelperFunctions.checkState(myPiece, PieceState.Delayed))
                {
                    bool moveAlreadyMade = false;
                    DelayedQueue delayedQueue = this.currentBoardState.delayedQueue;
                    foreach (PieceMove item in delayedQueue._items)
                    {
                        if (item.coords.x == myCoords.x && item.coords.y == myCoords.y && item.piece.color == myPiece.color && item.piece.name == myPiece.name)
                        {
                            moveAlreadyMade = true;
                            break;
                        }
                    }

                    if (moveAlreadyMade == true)
                    {
                        continue;
                    }
                }

                if (HelperFunctions.checkState(myPiece, PieceState.Fragile) && myPiece.baseType == "King")
                {
                    movePoints -= 100;
                }

                if (isEndageredPiece == true && moveSafe == true)
                {
                    movePoints += myPiece.points * 10;
                }

                foreach (Piece oppPiece in allPiecesOpp)
                {
                    if (oppPiece.position.x == myCoords.x && oppPiece.position.y == myCoords.y)
                    {
                        movePoints += oppPiece.points * 5; //This serves to double points for capping rn
                    }
                    foreach (Hit hit in hitlist)
                    {
                        if (oppPiece.name == hit.piece.name)
                        {
                            if (oppPiece.position.x == hit.piece.position.x && oppPiece.position.y == hit.piece.position.y)
                            {
                                movePoints += hit.points;
                            }
                        }
                    }
                }

                if (HelperFunctions.checkState(myPiece, PieceState.Dematerialized) && nextMove.moveType != "move")
                {
                    movePoints -= 2;
                }

                if (onlyDaKing == true)
                {
                    //Laddermate
                }

                for (int i = 0; i < battleSquares.Count; i++)
                {
                    if (battleSquares[i].square.x == myCoords.x && battleSquares[i].square.y == myCoords.y)
                    {
                        if (battleSquares[i].points > 0 && battleSquares[i].numPieces > 0)
                        {
                            for (int k = -1; k < 2; k++)
                            {
                                for (int j = -1; j < 2; j++)
                                {
                                    if (oppKingPosPre.x + k == myCoords.x && oppKingPosPre.y + j == myCoords.y)
                                    {
                                        movePoints += checkWeight * battleSquareWeight;
                                    }
                                }
                            }
                            if (theBattleSquare.x == myCoords.x && theBattleSquare.y == myCoords.y)
                            {
                                theBattleSquare = new coords(0, 0);
                            }
                            movePoints += battleSquareWeight - 2; //Tweak this
                            //gameData.helper.addBotMessage("Battle squares move runs");
                        }
                    }
                }


                BoardState cloneState = simulateMove(this.currentBoardState, nextMove);
                List<float> pointsOnBoard2 = getPointsOnBoardState(cloneState, true);
                float botPoints2 = this.color == 1 ? pointsOnBoard[0] : pointsOnBoard[1];
                float oppPoints2 = this.color == -1 ? pointsOnBoard[0] : pointsOnBoard[1];
                float overallPts2 = botPoints2 - oppPoints2;

                movePoints += overallPts2 - overallPts;

                List<NextMove> allMovesSecond = getAllPossibleBotMovesAndAbilities(this, cloneState, this.color);
                List<NextMove> allMovesOpp2 = getAllPossibleBotMovesAndAbilities(this, cloneState, this.color * -1);
                List<Piece> allPiecesSecond = BotHelperFunctions.getPiecesOnBoardState(cloneState, this.color);
                Piece oppKing = filterPieces("King", this.opponentPieces)[0];
                coords oppKingPos = oppKing.position;

                if (isolatedGetKing(cloneState, this.color * -1) is null)
                {
                    movePoints += 10000;
                }

                if (myCoords.x == oppKingPos.x && myCoords.y == oppKingPos.y)
                {
                    movePoints += checkWeight * 2;
                }

                double endageredTotal2 = 0;
                bool inCheck2 = false;
                dangerSquares.Clear();
                foreach (NextMove nextMoveOpp in allMovesOpp2)
                {
                    coords oppCoords;
                    Piece oppPiece;

                    if (nextMoveOpp.moveType == "move")
                    {
                        oppPiece = nextMoveOpp.move.p;
                        oppCoords = nextMoveOpp.move.coords;
                    }
                    else
                    {
                        oppPiece = nextMoveOpp.ability.piece;
                        oppCoords = nextMoveOpp.ability.coords;
                    }


                    if (oppPiece.collateralType == 0)
                    {
                        foreach (Piece pieceSecond in allPiecesSecond)
                        {
                            if (oppCoords.x == pieceSecond.position.x && oppCoords.y == pieceSecond.position.y)
                            {
                                dangerSquares.Add(pieceSecond.position);
                                dangerSquares.Add(new coords(pieceSecond.position.x + 1, pieceSecond.position.y));
                                dangerSquares.Add(new coords(pieceSecond.position.x - 1, pieceSecond.position.y));
                                dangerSquares.Add(new coords(pieceSecond.position.x + 1, pieceSecond.position.y + 1));
                                dangerSquares.Add(new coords(pieceSecond.position.x + 1, pieceSecond.position.y - 1));
                                dangerSquares.Add(new coords(pieceSecond.position.x, pieceSecond.position.y + 1));
                                dangerSquares.Add(new coords(pieceSecond.position.x, pieceSecond.position.y - 1));
                                dangerSquares.Add(new coords(pieceSecond.position.x - 1, pieceSecond.position.y + 1));
                                dangerSquares.Add(new coords(pieceSecond.position.x - 1, pieceSecond.position.y - 1));
                            }
                        }
                    }
                }

                foreach (NextMove nextMoveOpp in allMovesOpp2)
                {
                    Piece oppPiece;
                    coords oppCoords;

                    if (nextMoveOpp.moveType == "move")
                    {
                        Move mv = nextMoveOpp.move;

                        oppPiece = mv.p;
                        oppCoords = mv.coords;
                    }
                    else
                    {
                        PieceAbility pa = nextMoveOpp.ability;

                        oppPiece = pa.piece;
                        oppCoords = pa.coords;
                    }

                    foreach (Piece pieceSecond in allPiecesSecond)
                    {
                        if (pieceSecond.collateralType == 1)
                        {
                            if (oppCoords.x == pieceSecond.position.x && oppCoords.y == pieceSecond.position.y)
                            {
                                dangerSquares.Add(pieceSecond.position);
                                dangerSquares.Add(new coords(pieceSecond.position.x + 1, pieceSecond.position.y));
                                dangerSquares.Add(new coords(pieceSecond.position.x - 1, pieceSecond.position.y));
                                dangerSquares.Add(new coords(pieceSecond.position.x + 1, pieceSecond.position.y + 1));
                                dangerSquares.Add(new coords(pieceSecond.position.x + 1, pieceSecond.position.y - 1));
                                dangerSquares.Add(new coords(pieceSecond.position.x, pieceSecond.position.y + 1));
                                dangerSquares.Add(new coords(pieceSecond.position.x, pieceSecond.position.y - 1));
                                dangerSquares.Add(new coords(pieceSecond.position.x - 1, pieceSecond.position.y + 1));
                                dangerSquares.Add(new coords(pieceSecond.position.x - 1, pieceSecond.position.y - 1));
                            }
                        }
                    }

                    foreach (Piece pieceSecond in allPiecesSecond)
                    {
                        bool endagered = false;
                        if (oppCoords.x == pieceSecond.position.x && oppCoords.y == pieceSecond.position.y)
                        {
                            /*for (int i = 0; i < battleSquares.Count; i++)
                            {
                                if (battleSquares[i].square.x == piece.position.x && battleSquares[i].square.y == piece.position.y)
                                {
                                    if ((battleSquares[i].points > 0 && battleSquares[i].numPieces > 0) == false)
                                    {
                                        endageredPieces.Add(piece);
                                        endagered = true;
                                    }
                                    break;
                                }
                            }*/
                            endageredPieces.Add(pieceSecond);
                            endageredTotal2 += pieceSecond.points;
                            endagered = true;
                            if (pieceSecond.baseType == "King")
                            {
                                inCheck2 = true;
                            }
                        }

                        if (endagered == false)
                        {
                            DelayedQueue delayedQueue = cloneState.delayedQueue;
                            foreach (PieceMove item in delayedQueue._items)
                            {
                                if (item.coords.x == pieceSecond.position.x && item.coords.y == pieceSecond.position.y && item.piece.color == this.color * -1)
                                {
                                    endageredPieces.Add(pieceSecond);
                                    endageredTotal2 += pieceSecond.points;
                                    endagered = true;
                                    if (pieceSecond.baseType == "King")
                                    {
                                        inCheck2 = true;
                                    }
                                }
                            }
                        }

                        if (endagered == false)
                        {
                            foreach (coords square in dangerSquares)
                            {
                                if (square.x == pieceSecond.position.x && square.y == pieceSecond.position.y)
                                {
                                    endageredPieces.Add(pieceSecond);
                                    endageredTotal2 += pieceSecond.points;
                                    endagered = true;
                                    if (pieceSecond.baseType == "King")
                                    {
                                        inCheck2 = true;
                                    }
                                }
                            }
                        }
                    }
                }

                if (inCheck2 == true)
                {
                    movePoints -= 10000000;
                }

                movePoints += endageredTotal2 - endageredTotal;

                //if (moveSafe == true)
                {
                    foreach (NextMove nextMoveSecond in allMovesSecond)
                    {
                        Piece myPiece2;
                        coords myCoords2;

                        if (nextMoveSecond.moveType == "move")
                        {
                            Move mv = nextMoveSecond.move;

                            myPiece2 = mv.p;
                            myCoords2 = mv.coords;
                        }
                        else
                        {
                            PieceAbility pa = nextMoveSecond.ability;

                            myPiece2 = pa.piece;
                            myCoords2 = pa.coords;
                        }


                        if (moveSafe == true)
                        {
                            foreach (Piece oppPiece in allPiecesOpp)
                            {
                                if (oppPiece.position.x == myCoords2.x && oppPiece.position.y == myCoords2.y)
                                {
                                    movePoints += oppPiece.points * layer2CaptureDampener;
                                }
                                foreach (Hit hit in hitlist)
                                {
                                    if (hit.piece.name == oppPiece.name)
                                    {
                                        if (hit.piece.position.x == oppPiece.position.x && hit.piece.position.y == oppPiece.position.y)
                                        {
                                            movePoints += hit.points * layer2CaptureDampener;
                                        }
                                    }
                                }
                            }

                            if (myCoords2.x == oppKingPos.x && myCoords2.y == oppKingPos.y)
                            {
                                movePoints += checkWeight;
                            }

                            if (myCoords2.x == theBattleSquare.x && myCoords2.y == theBattleSquare.y)
                            {
                                movePoints += battleSquareWeight;
                            }
                        }

                        BoardState cloneState2 = simulateMove(cloneState, nextMoveSecond);
                        List<NextMove> allMovesThird = getAllPossibleBotMovesAndAbilities(this, cloneState2, this.color);
                        BoardState savedBs = this.currentBoardState;
                        this.currentBoardState = cloneState2;

                        foreach (NextMove nextMoveThird in allMovesThird)
                        {
                            Piece piece;
                            coords coords;
                            string moveType = nextMoveThird.moveType;

                            if (moveType == "move")
                            {
                                Move mv = nextMoveThird.move;

                                piece = mv.p;
                                coords = mv.coords;
                            }
                            else
                            {
                                PieceAbility pa = nextMoveThird.ability;

                                piece = pa.piece;
                                coords = pa.coords;
                            }

                            if (moveSafe == true)
                            {
                                /*if (isolatedGetKing(cloneState2, this.color * -1) is null)
                                {
                                    movePoints += 10000;
                                }*/

                                if (coords.x == theBattleSquare.x && coords.y == theBattleSquare.y)
                                {
                                    movePoints += battleSquareWeight - 1;
                                }
                            }
                        }

                        this.currentBoardState = savedBs;
                    }
                }
                int newNumSquaresWon = populateBattleSquares(cloneState);
                movePoints += newNumSquaresWon - squaresWon; //This could be the problem

                if (movePoints >= bestMove)
                {
                    if (movePoints > bestMove)
                    {
                        validMoves.Clear();
                    }
                    bestMove = movePoints;
                    validMoves.Add(nextMove);
                    //gameData.helper.addBotMessage("Move weighted at " + bestMove + " points!");
                }
            }
        }

        if (validMoves.Count == 0)
        {
            System.Random rand0 = new System.Random();
            int rndIdx0 = rand0.Next(allMoves.Count);
            validMoves.Add(allMoves[rndIdx0]);
            gameData.helper.addBotMessage("Battle Bot didn't return a move, executing random move instead");
        }

        //Pick a random move from our list of tied moves
        System.Random rand = new System.Random();
        int rndIdx = rand.Next(validMoves.Count);

        NextMove move = validMoves[rndIdx];
        //gameData.helper.addBotMessage("Safe is " + checkForSafeMove(this.currentBoardState, move));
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