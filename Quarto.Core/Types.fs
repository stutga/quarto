namespace Quarto.Core

module Types =

    type Shape = Circle | Square
    type Size = Big | Small
    type Fill = Solid | Hollow
    type Color = Red | Blue

    type Player = PlayerOne | PlayerTwo

    type Piece = Shape *  Size * Fill * Color
    type Board = Piece option [,]

    type GameState = { BoardState : Board; 
                        NextPiece : Piece option; 
                        CurrentPlayer : Player}

    [<Measure>] type Row
    [<Measure>] type Column

    type RowCoordinate = int<Row>
    type ColumnCoordinate = int<Column>

    let BoardDimension = 4

    type Location = RowCoordinate * ColumnCoordinate

    type GameOperator = 
        | Pick of Piece
        | Put of Location
        | Restart    

        
    
