namespace Quarto.Core.Tests

open System
open Microsoft.VisualStudio.TestTools.UnitTesting
open Quarto.Core
open Types;

[<TestClass>]
type BoardOperationsTests () =
    

    [<TestMethod>]
    member this.``Initialized board is empty`` () =
        let initBoard = BoardOperations.InitBoard
        Assert.AreEqual ((initBoard() |> Array2D.length1), 4)
        Assert.AreEqual ((initBoard() |> Array2D.length2), 4)
        Assert.AreEqual ( initBoard() |> Seq.cast<Piece option> |> Seq.choose id |> Seq.length, 0 )
    
    [<TestMethod>]
    member this.``Pieces off board are determined correctly`` () =
        let allPieces = BoardOperations.AllPieces 
        Assert.AreEqual (allPieces |> List.filter (fun (shape,  size, fill, color) -> shape = Square) |> Seq.length, 8)
        Assert.AreEqual (allPieces |> List.filter (fun (shape,  size, fill, color) -> shape = Circle) |> Seq.length, 8)
        Assert.AreEqual (allPieces |> List.filter (fun (shape,  size, fill, color) -> size = Small) |> Seq.length, 8)
        Assert.AreEqual (allPieces |> List.filter (fun (shape,  size, fill, color) -> size = Big) |> Seq.length, 8)
        Assert.AreEqual (allPieces |> List.filter (fun (shape,  size, fill, color) -> fill = Hollow) |> Seq.length, 8)
        Assert.AreEqual (allPieces |> List.filter (fun (shape,  size, fill, color) -> fill = Solid) |> Seq.length, 8)
        Assert.AreEqual (allPieces |> List.filter (fun (shape,  size, fill, color) -> color = Red) |> Seq.length, 8)
        Assert.AreEqual (allPieces |> List.filter (fun (shape,  size, fill, color) -> color = Blue) |> Seq.length, 8)
        Assert.AreEqual (allPieces |> Seq.length, 16)

   
