using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Jura.UI.Graphics;

public enum AlignItems
{
    Auto,
    FlexStart,
    Center,
    FlexEnd,
    Stretch
}

public enum Display
{
    Flex,
    None
}

public enum FlexDirection
{
    Column,
    ColumnReverse,
    Row,
    RowReverse
}

public enum JustifyContent
{
    FlexStart,
    Center,
    FlexEnd,
    SpaceBetween,
    SpaceAround,
    SpaceEvenly
}

public enum Anchor
{
    TopLeft,
    TopCenter,
    TopRight,
    MiddleLeft,
    MiddleCenter,
    MiddleRight,
    BottomLeft,
    BottomCenter,
    BottomRight
}

[Flags]
public enum Axes
{
    None = 0,
    X = 1,
    Y = 1 << 1,
    Both = X | Y
}