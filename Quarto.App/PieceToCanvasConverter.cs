using Microsoft.FSharp.Core;
using Quarto.Core;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Shapes;

namespace Quarto.App
{
    public class PieceToCanvasConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var pieceOption = value as FSharpOption<Tuple<Types.Shape, Types.Size, Types.Fill, Types.Color>>;
            var cellVM = value as CellViewModel;
            var isWinningPiece = false;
            if (cellVM != null)
            {
                pieceOption = cellVM.Content as FSharpOption<Tuple<Types.Shape, Types.Size, Types.Fill, Types.Color>>;
                isWinningPiece = cellVM.IsWinnerElement;
            }

            var hasValue = FSharpOption<Tuple<Types.Shape, Types.Size, Types.Fill, Types.Color>>.get_IsSome(pieceOption);
         
            var piece =
                hasValue 
                ? pieceOption.Value
                : value as Tuple<Types.Shape, Types.Size, Types.Fill, Types.Color>;
          
            var canvas = new Canvas();

            if (piece != null)
            {
                var (shape, size, fill, color) = piece;
                var colorBrush = color.IsRed ? Brushes.PaleVioletRed : Brushes.CornflowerBlue;
                var widthAndHeight = size.IsBig ? 40 : 20;
                canvas.RenderTransform = new TranslateTransform(-widthAndHeight/2, -widthAndHeight/2);

                if (isWinningPiece)
                    colorBrush = color.IsRed? Brushes.Red: Brushes.Blue;

                if (shape.IsCircle)
                {
                    var ellipse = new Ellipse();
                    ellipse.Width = widthAndHeight;
                    ellipse.Height = widthAndHeight;
                    ellipse.Fill = colorBrush;
                    if (fill.IsHollow)
                    {
                        ellipse.Fill = Brushes.Transparent;
                    }
                    ellipse.StrokeThickness = 5;
                    ellipse.Stroke = colorBrush;
                    canvas.Children.Add(ellipse);                   
                }
                else
                {
                    var rect = new Rectangle();
                    rect.Width = widthAndHeight;
                    rect.Height = widthAndHeight;
                    rect.Fill = colorBrush;
                    if (fill.IsHollow)
                    {
                        rect.Fill = Brushes.Transparent;
                    }
                    rect.StrokeThickness = 5;
                    rect.Stroke = colorBrush;
                    canvas.Children.Add(rect);
                }
            }
            return canvas;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
