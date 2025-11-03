namespace Quarto.Core

module GameEngine =

    open Types;
    type GameChange = delegate of unit -> GameState
    type GameEngine() = 
        
        let mutable CurrentGameState = GameOperations.InitGame () 
    
        member private this.ProgressGame (op : GameOperator) =
               match (CurrentGameState |> GameOperations.ValidateGameOp op) with
               | Some op -> 
                            CurrentGameState <- CurrentGameState |> GameOperations.PerformGameOp op
               | _ -> ()
    
        member this.Restart() = this.ProgressGame Restart        
        member this.PickNextPiece (piece : Piece) = this.ProgressGame (Pick piece)
        member this.PutCurrentPiece (loc : Location) = this.ProgressGame (Put loc)    
        member this.GetCurrentState() : GameState = CurrentGameState


    
    