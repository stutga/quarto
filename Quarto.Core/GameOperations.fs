namespace Quarto.Core

module GameOperations =
    open Types
    open BoardOperations

    let InitGame () = { BoardState = InitBoard();
                     NextPiece = None;
                     CurrentPlayer = PlayerOne }

    let NextPlayer p = 
        match p with
        | PlayerOne -> PlayerTwo
        | PlayerTwo -> PlayerOne

    let ValidateGameOp (gameOp:GameOperator) (game : GameState)= 
        let isGameEnded = TryFindWinningLine game.BoardState |> Option.isSome        
        match (gameOp) with
            | Pick p -> if isGameEnded = false &&
                           game.NextPiece |> Option.isNone
                        then Some gameOp 
                        else None

            | Put loc -> if  isGameEnded = false &&
                             game.NextPiece |> Option.isSome &&
                             game.BoardState |> GetPieceAtLocation loc |> Option.isNone &&
                             game.BoardState |> OffTheBoardPieces |> List.contains (game.NextPiece |> Option.get)
                         then Some gameOp 
                         else None

            | Restart -> Some Restart

    let PerformGameOp (gameOp:GameOperator) (game : GameState)=           
        match (gameOp) with
            | Pick piece -> { game with NextPiece = Some piece; 
                                        CurrentPlayer = game.CurrentPlayer |> NextPlayer}
            | Put location -> 
                               let newBoard = game.BoardState
                               Array2D.set newBoard ((int)(fst location)) ((int)(snd location)) (Some (game.NextPiece |> Option.get))
                               { game with BoardState = newBoard; 
                                           NextPiece = None; } 
            | Restart -> InitGame ()
