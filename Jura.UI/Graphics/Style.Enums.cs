using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Jura.UI.Graphics;

public enum Direction
{
    Horizontal, Vertical
}

public enum Anchor
{
    UpperLeft,
    UpperCenter,
    UpperRight,
    MiddleLeft,
    MiddleCenter,
    MiddleRight,
    LowerLeft,
    LowerCenter,
    LowerRight
}

public enum Alignment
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

public enum WrapMode
{
    None,
    Wrap,
    WrapReverse
}

public enum Justify
{
    FlexStart,
    Center,
    FlexEnd,
    SpaceBetween,
    SpaceAround,
    SpaceEvenly
}

public enum Overflow
{
    Visible,
    Hidden
}

public enum Position
{
    Relative,
    Absolute
}

public enum TextOverflow
{
    Clip,
    Ellipsis
}

public enum FontStyle
{
    Normal,
    Bold,
    Italic,
    BoldAndItalic
}

public enum OverflowClipBox
{
    PaddingBox,
    ContentBox
}

public enum TextAnchor
{
    UpperLeft,
    UpperCenter,
    UpperRight,
    MiddleLeft,
    MiddleCenter,
    MiddleRight,
    LowerLeft,
    LowerCenter,
    LowerRight
}

public enum CursorStyle
{
    Default,
    Pointer,
    IBeam,
    MoveHorizontal,
    MoveVertical,
    Eyedropper,
    Grab
}
