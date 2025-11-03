using Microsoft.FSharp.Collections;
using Microsoft.FSharp.Core;
using Prism.Commands;
using Quarto.Core;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace Quarto.App
{
    public class RootViewModel : INotifyPropertyChanged
    {
        public GameEngine.GameEngine Engine { get; }
        public RootViewModel()
        {
            Engine = new GameEngine.GameEngine();
            PutPieceCommand = new DelegateCommand<CellViewModel>(cell =>
            {
                Engine.PutCurrentPiece(cell.Location);
                OnPropertyChanged(nameof(AvailablePieces));
                OnPropertyChanged(nameof(NextPiece));
                OnPropertyChanged(nameof(BoardState));
                OnPropertyChanged(nameof(CurrentPlayer));
                OnPropertyChanged(nameof(GameEndedVisibility));
                OnPropertyChanged(nameof(IsGameOn));
                OnPropertyChanged(nameof(IsPicking));
                OnPropertyChanged(nameof(IsPutting));
            });

            PickPieceCommand = new DelegateCommand<Tuple<Types.Shape, Types.Size, Types.Fill, Types.Color>>(
                (piece) => {
                                Engine.PickNextPiece(piece);
     
                                OnPropertyChanged(nameof(NextPiece));
                                OnPropertyChanged(nameof(AvailablePieces));
                                OnPropertyChanged(nameof(BoardState));
                                OnPropertyChanged(nameof(CurrentPlayer));
                                OnPropertyChanged(nameof(IsPicking));
                                OnPropertyChanged(nameof(IsPutting));

                });

            RestartCommand = new DelegateCommand(() =>
            {
                Engine.Restart();
                OnPropertyChanged(nameof(NextPiece));
                OnPropertyChanged(nameof(AvailablePieces));
                OnPropertyChanged(nameof(BoardState));
                OnPropertyChanged(nameof(CurrentPlayer));
                OnPropertyChanged(nameof(GameEndedVisibility));
                OnPropertyChanged(nameof(IsGameOn));
                OnPropertyChanged(nameof(IsPicking));
                OnPropertyChanged(nameof(IsPutting));
            });

          
        }

        public object[] AvailablePieces => BoardOperations.OffTheBoardPieces(Engine.GetCurrentState().BoardState).ToArray();
        public object NextPiece => Engine.GetCurrentState().NextPiece;
        public ICommand PickPieceCommand { get; }
        public ICommand PutPieceCommand { get; }
        public ICommand RestartCommand { get; }

        public IEnumerable<CellViewModel> GetCells(object[,] board)
        {
            var winningLine = BoardOperations.TryFindWinningLine(Engine.GetCurrentState().BoardState);
            for (int row = 0; row < board.GetLength(0); row++) {
                for (int col = 0; col < board.GetLength(1); col++) {
                    yield return new CellViewModel
                    {
                        Content = board[col, row],
                        Location = new Tuple<int, int>(col, row),
                        IsWinnerElement = FSharpOption<FSharpList<Tuple<int, int>>>.get_IsSome(winningLine) &&
                                            winningLine.Value.Contains(new Tuple<int, int>(col, row))
                    };
                }
            }
        }
        public Types.Player CurrentPlayer => Engine.GetCurrentState().CurrentPlayer;
        public object[] BoardState => GetCells(Engine.GetCurrentState().BoardState).ToArray();
        public Visibility GameEndedVisibility => HasGameEnded ? Visibility.Visible : Visibility.Hidden;
        public bool IsGameOn => !HasGameEnded;
        public bool IsPicking => IsGameOn && FSharpOption<Tuple<Types.Shape, Types.Size, Types.Fill, Types.Color>>.get_IsNone(Engine.GetCurrentState().NextPiece);
        public bool IsPutting => IsGameOn && FSharpOption<Tuple<Types.Shape, Types.Size, Types.Fill, Types.Color>>.get_IsSome(Engine.GetCurrentState().NextPiece);

        public bool HasGameEnded => FSharpOption<FSharpList<Tuple<int, int>>>.get_IsSome(BoardOperations.TryFindWinningLine(Engine.GetCurrentState().BoardState));
        public event PropertyChangedEventHandler PropertyChanged;

        private void OnPropertyChanged(string prop)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
        }
    }
}
