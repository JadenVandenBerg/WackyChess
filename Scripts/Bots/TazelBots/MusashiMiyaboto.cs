using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using static BotHelperFunctions;
using System.Text.RegularExpressions;
using System;
using System.Diagnostics;
using System.Net.NetworkInformation;

public class MusashiMiyaboto : BotTemplate
{
    Piece mainPiece;
    List<coords> squares = new List<coords>();
    List<NextMove> possibleMainPieces = new List<NextMove>();
    List<double> battleSquarePoints = new List<double>();
    List<int> battleSquareNums = new List<int>();
    List<NextMove> lowestPointMove = new List<NextMove>();
    List<bool> squareRequiresCapture = new List<bool>();
    List<float> leastPoints = new List<float>();
    int turn = 0;

    //The constructor, this function gets called when a new OneMoveBot is initialized
    //Ie. BotTemplate botWhite = new OneMoveBot(1);
    //1 is white, -1 is black
    public MusashiMiyaboto(int botColor)
    {
        //Initialize variables, do not change anything here but name
        color = botColor;
        pieces = new List<Piece>();
        name = "Musashi Miyaboto";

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

    public bool inCheck(BoardState bs, int color)
    {
        List<NextMove> allMoves = getAllPossibleBotMovesAndAbilities(this, bs, color * -1);
        bool check = false;
        coords kingPos;
        Piece king = isolatedGetKing(bs, color);
        if (king is not null)
        {
            kingPos = king.position;
            foreach (NextMove nextmove in allMoves)
            {
                if (nextmove.moveType == "move")
                {
                    if (nextmove.move.coords.x == kingPos.x && nextmove.move.coords.y == kingPos.y)
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
            }
        }
        return check;
    }

    public void populateBattleSquares()
    {
        squares.Clear();
        battleSquarePoints.Clear();
        battleSquareNums.Clear();
        lowestPointMove.Clear();
        squareRequiresCapture.Clear();

        List<NextMove> allMoves = getAllPossibleBotMovesAndAbilities(this, this.currentBoardState, this.color);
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

            bool foundInstance = false;
            for (int i = 0; i < squares.Count; i++)
            {
                if (coords0.x == squares[i].x && coords0.y == squares[i].x)
                {
                    battleSquarePoints[i] -= piece0.points;
                    foundInstance = true;
                    battleSquareNums[i] += 1;
                    if (leastPoints[i] > piece0.points)
                    {
                        leastPoints[i] = piece0.points;
                        lowestPointMove[i] = move;
                    }
                    break;
                }
            }
            if (foundInstance == false)
            {
                squares.Add(coords0);
                battleSquarePoints.Add(-piece0.points);
                battleSquareNums.Add(1);
                leastPoints.Add(piece0.points);
                lowestPointMove.Add(move);
                squareRequiresCapture.Add(false);
            }
        }
        List<Piece> allPiecesOpp = BotHelperFunctions.getPiecesOnBoardState(this.currentBoardState, this.color * -1);

        foreach (Piece oppPiece in allPiecesOpp)
        {
            for (int i = 0; i < squares.Count; i++)
            {
                if (squares[i].x == oppPiece.position.x && squares[i].y == oppPiece.position.y)
                {
                    squareRequiresCapture[i] = true;
                }
            }
        }

        for (int i = 0; i < squares.Count; i++)
        {
            List<NextMove> allMovesOpp = new List<NextMove>();
            if (squareRequiresCapture[i]) //Thats a bool
            {
                allMovesOpp = getAllPossibleBotMovesAndAbilities(this, simulateMove(this.currentBoardState, lowestPointMove[i]), this.color * -1);
            }
            else
            {
                allMovesOpp = getAllPossibleBotMovesAndAbilities(this, this.currentBoardState, this.color * -1);
            }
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
                if (coords0.x == squares[i].x && coords0.y == squares[i].x)
                {
                    battleSquarePoints[i] += piece0.points;
                    battleSquareNums[i] -= 1;
                    break;
                }
            }
        }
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

        if (HelperFunctions.checkState(piece, PieceState.Crook) || HelperFunctions.checkState(piece, PieceState.Dematerialized) || piece.collateralType == 1) //Change to piece states and such do the same for protect function
        {
            invinsible = true;
        }

        //Check if the piece is infinite and make sure there is no piece on its starting square.

        if (!invinsible)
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
                    cull = true;
                }
                if (coords.x == badCoords.x && coords.y == badCoords.y && cull == false)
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
                            cull = true;
                        }
                    }
                    else if (badPiece.baseType != "King")
                    {
                        skipSim = true;
                        for (int i = 0; i < squares.Count; i++)
                        {
                            if (coords.x == squares[i].x && coords.y == squares[i].y)
                            {
                                //Record all these pieces as possible main pieces.
                                if (battleSquareNums[i] <= 0)
                                {
                                    cull = true;
                                }
                                else if (battleSquarePoints[i] <= 0)
                                {
                                    cull = true;
                                }
                            }
                        }
                    }
                }
            }

            if (cull == false && skipSim == false)
            {
                BoardState clonestate = simulateMove(bs, nextMove);
                List<NextMove> allMovesOpp2 = getAllPossibleBotMovesAndAbilities(this, bs, this.color * -1);

                foreach (NextMove oppMove in allMovesOpp2)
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

                    if (badCoords.x == coords.x && badCoords.y == coords.y)
                    {
                        cull = true;
                    }
                }
            }
        }

        return !cull;
    }

    public List<NextMove> findMovesNearMainPiece(BoardState bs)
    {
        List<NextMove> allMoves = getAllPossibleBotMovesAndAbilities(this, bs, this.color);
        List<NextMove> listToReturn = new List<NextMove>();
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

            int distanceToMainPieceX = mainPiece.position.x - piece.position.x;
            int distanceToMainPieceY = mainPiece.position.y - piece.position.y;
            if (distanceToMainPieceX < 2 && distanceToMainPieceX > -2 && distanceToMainPieceY < 2 && distanceToMainPieceY > -2)
            {
                listToReturn.Add(nextMove);
            }
        }
        return listToReturn;
    }

    public List<Piece> findPiecesNearPiece(BoardState bs, Piece piece)
    {
        List<Piece> allPieces = BotHelperFunctions.getPiecesOnBoardState(bs, this.color);
        List<Piece> listToReturn = new List<Piece>();
        foreach (Piece pieceInList in allPieces)
        {
            int distanceToMainPieceX = piece.position.x - pieceInList.position.x;
            int distanceToMainPieceY = piece.position.y - pieceInList.position.y;
            if (distanceToMainPieceX < 2 && distanceToMainPieceX > -2 && distanceToMainPieceY < 2 && distanceToMainPieceY > -2)
            {
                listToReturn.Add(pieceInList);
            }
        }
        return listToReturn;
    }

    override
    public NextMove nextMove()
    {
        turn += 1;
        //Initialize for later
        List<NextMove> validMoves = new List<NextMove>();
        List<NextMove> allMoves = getAllPossibleBotMovesAndAbilities(this, this.currentBoardState, this.color);
        List<NextMove> tierZeroMove = new List<NextMove>();
        List<float> pieceScoresT0 = new List<float>();
        List<NextMove> tierProtMove = new List<NextMove>();
        List<float> pieceScoresTProt = new List<float>();
        populateBattleSquares();
        //int bestPiece = 0;
        //int secondBestPiece = 0;
        //bool hasSoloPiece = false;
        //Get enemy king's position
        Piece oppKing = filterPieces("King", this.opponentPieces)[0];
        coords oppKingPos = oppKing.position;

        List<Piece> allMaPieces = BotHelperFunctions.getPiecesOnBoardState(this.currentBoardState, this.color);
        bool hasMainPiece = false;

        if (turn != 1)
        {
            foreach (Piece piecy in allMaPieces)
            {
                if (piecy.position.x == mainPiece.position.x && piecy.position.y == mainPiece.position.y && piecy.name == mainPiece.name) { hasMainPiece = true; }

            }
        }

        if (hasMainPiece == false)
        {
            List<Piece> eligiblePieces = new List<Piece>();
            if (possibleMainPieces.Count > 0)
            {
                bool battleCanBeWon = false;
                for (int i = 0; i < squares.Count; i++)
                {
                    coords broski;

                    if (possibleMainPieces[0].moveType == "move")
                    {
                        broski = possibleMainPieces[0].move.coords;
                    }
                    else
                    {
                        broski = possibleMainPieces[0].ability.coords;
                    }
                    if (squares[i].x == broski.x && squares[i].y == broski.y)
                    {
                        if (battleSquareNums[i] > 0 && battleSquarePoints[i] > 0)
                        {
                            battleCanBeWon = true;
                        }
                        break;
                    }
                }
                if (battleCanBeWon == true)
                {
                    float lowestPoints = 1000;
                    foreach (NextMove nextMove in possibleMainPieces)
                    {
                        Piece possiblePiece;
                        coords possibleCoords;
                        string possibleMoveType = nextMove.moveType;

                        if (possibleMoveType == "move")
                        {
                            Move mv = nextMove.move;

                            possiblePiece = mv.p;
                            possibleCoords = mv.coords;

                        }
                        else
                        {
                            PieceAbility pa = nextMove.ability;

                            possiblePiece = pa.piece;
                            possibleCoords = pa.coords;
                        }
                        //Add a check to see if it is a battle that can be won.
                        if (possiblePiece.points < lowestPoints)
                        {
                            if (possiblePiece.baseType != "Pawn")
                            {
                                validMoves.Clear();
                                validMoves.Add(nextMove);
                                lowestPoints = possiblePiece.points;
                                mainPiece = possiblePiece;
                            }
                            else
                            {
                                validMoves.Clear();
                                validMoves.Add(nextMove);
                                lowestPoints = possiblePiece.points;
                                List<Piece> morePossiblePieces = findPiecesNearPiece(this.currentBoardState, possiblePiece);
                                System.Random random = new System.Random();
                                int rndNum = random.Next(morePossiblePieces.Count);
                                mainPiece = morePossiblePieces[rndNum];
                            }
                        }
                    }
                }
                else
                {
                    foreach (Piece piece3000 in allMaPieces)
                    {
                        if (piece3000.baseType != "Pawn")
                        {
                            eligiblePieces.Add(piece3000);
                        }
                    }

                    System.Random random = new System.Random();
                    int rndNum = random.Next(eligiblePieces.Count);
                    mainPiece = eligiblePieces[rndNum];
                }
            }
            else
            {
                foreach (Piece piece3000 in allMaPieces)
                {
                    if (piece3000.baseType != "Pawn")
                    {
                        eligiblePieces.Add(piece3000);
                    }
                }

                System.Random random = new System.Random();
                int rndNum = random.Next(eligiblePieces.Count);
                mainPiece = eligiblePieces[rndNum];
            }
        }

        List<NextMove> moves = findMovesNearMainPiece(this.currentBoardState);
        //moreMoves = nextFunc();
        float mostPts = -1000;
        foreach (NextMove nextMove in moves)
        {
            Piece piece5;
            coords coords5;
            string moveType5 = nextMove.moveType;

            if (moveType5 == "move")
            {
                Move mv = nextMove.move;

                piece5 = mv.p;
                coords5 = mv.coords;

            }
            else
            {
                PieceAbility pa = nextMove.ability;

                piece5 = pa.piece;
                coords5 = pa.coords;
            }

            if (checkForSafeMove(this.currentBoardState, nextMove))
            {
                BoardState cloneState = simulateMove(this.currentBoardState, nextMove);

                List<float> pointsOnBoard = getPointsOnBoardState(cloneState, true);
                float botPoints = this.color == 1 ? pointsOnBoard[0] : pointsOnBoard[1];
                float oppPoints = this.color == -1 ? pointsOnBoard[0] : pointsOnBoard[1];

                float totalPts = botPoints - oppPoints;
                if (totalPts > mostPts)
                {
                    mostPts = totalPts;
                    validMoves.Clear();
                    validMoves.Add(nextMove);
                }

                /*List<NextMove> allMovesOpp = getAllPossibleBotMovesAndAbilities(this, cloneState, this.color);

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
                    //If the move captures a piece calculate points on board then subtract the captured pieces pts (no simulating).
                    // Edge case with exploding pieces.
                    // Cull the move if my king can be attacked after.

                }*/
            }
        }

        //Idk how this even happend bro just do a random move
        if (validMoves.Count == 0)
        {
            System.Random rand0 = new System.Random();
            int rndIdx0 = rand0.Next(allMoves.Count);
            validMoves.Add(allMoves[rndIdx0]);
            gameData.helper.addBotMessage("Musashi Miyaboto didn't return a move, executing random move instead");
        }

        //Pick a random move from our list of tied moves
        System.Random rand = new System.Random();
        int rndIdx = rand.Next(validMoves.Count);

        NextMove move = validMoves[rndIdx];

        Piece piece;
        coords coords;
        string moveType = move.moveType;

        if (moveType == "move")
        {
            Move mv = move.move;

            piece = mv.p;
            coords = mv.coords;

        }
        else
        {
            PieceAbility pa = move.ability;

            piece = pa.piece;
            coords = pa.coords;
        }

        foreach (NextMove nextMove in allMoves)
        {
            Piece piece2;
            coords coords2;
            string moveType2 = nextMove.moveType;

            if (moveType2 == "move")
            {
                Move mv = nextMove.move;

                piece2 = mv.p;
                coords2 = mv.coords;

            }
            else
            {
                PieceAbility pa = nextMove.ability;

                piece2 = pa.piece;
                coords2 = pa.coords;
            }

            if (coords.x == coords2.x && coords.y == coords2.y)
            {
                possibleMainPieces.Add(nextMove);
            }
        }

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
