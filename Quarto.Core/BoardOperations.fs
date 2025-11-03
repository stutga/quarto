namespace Quarto.Core


module BoardOperations =
    open Quarto.Core.Types

    let InitBoard () : Board = Array2D.create BoardDimension BoardDimension None

    let AllPieces : Piece list =  
        let allColors (shape,size,fill) = [Red; Blue] |> List.map (fun color -> (shape,size,fill,color))
        let allFills (shape,size) = [Solid; Hollow] |> List.map (fun fill -> allColors (shape, size, fill)) |> List.concat
        let allSizes (shape) = [Big; Small] |> List.map (fun size -> allFills (shape, size)) |> List.concat
        let allShapes = [Circle; Square] |> List.map (fun shape -> allSizes (shape)) |> List.concat
        allShapes
    
    let OffTheBoardPieces (board:Board) = AllPieces |> List.except (board |> Seq.cast<Piece option> |> Seq.choose id)
 
    let GetPieceAtLocation location (board:Board) = board.[((int) (fst location)), ((int) (snd location))]

    let TryFindWinningLine (board:Board) = 
        let GetLocationsOfRow row = [0..BoardDimension-1] |> List.map (fun col -> (row*1<Row>, col*1<Column>))
        let GetLocationsOfColumn col = [0..BoardDimension-1] |> List.map (fun row -> (row*1<Row>, col*1<Column>)) 
        let GetLocationsOfPriDiagonal = [0..BoardDimension-1] |> List.map (fun rowcol -> (rowcol*1<Row>, rowcol*1<Column>))
        let GetLocationsOfSecDiagonal = [0..BoardDimension-1] |> List.map (fun rowcol -> (rowcol*1<Row>, (BoardDimension - 1 - rowcol)*1<Column>))
        let LinesToVerify = 
            [
            [0..BoardDimension-1] |> List.map GetLocationsOfRow 
            [0..BoardDimension-1] |> List.map GetLocationsOfColumn
            [GetLocationsOfPriDiagonal]
            [GetLocationsOfSecDiagonal]] |> List.concat
        
        let GetMatchingProperties (refShape,  refSize, refFill, refColor) (currShape,  currSize, currFill, currColor) =
            (   (if (refShape = currShape) then refShape else None),
                (if (refSize = currSize) then refSize else None),
                (if (refFill = currFill) then refFill else None),
                (if (refColor = currColor) then refColor else None))
        
        let LineMatchesOnAnyProperty (pieces: Piece list) = 
            if (pieces.Length <> BoardDimension)
                then false
                else
                    let matchingProps = pieces 
                                        |> List.map (fun (refShape,  refSize, refFill, refColor) -> (Some(refShape),Some(refSize),Some(refFill),Some(refColor)))
                                        |> List.reduce GetMatchingProperties
                    match matchingProps with
                    | (None, None, None, None) -> false
                    | _ -> true

        let GetPiecesOnLine (board:Board) (locations:Location list)  = 
            locations |> List.map (fun loc -> board |> GetPieceAtLocation loc) 
                      |> List.choose id

        LinesToVerify |> List.tryFind (LineMatchesOnAnyProperty << (GetPiecesOnLine board))

