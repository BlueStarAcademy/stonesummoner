using System;
using System.Collections.Generic;

namespace StoneSummoner.Board
{
    public enum StoneColor
    {
        Black,
        White
    }

    public readonly struct Point : IEquatable<Point>
    {
        public readonly int X;
        public readonly int Y;
        public Point(int x, int y) { X = x; Y = y; }
        public bool Equals(Point other) => X == other.X && Y == other.Y;
        public override bool Equals(object obj) => obj is Point p && Equals(p);
        public override int GetHashCode() => (X * 397) ^ Y;
        public override string ToString() => $"({X},{Y})";
    }

    public readonly struct PlayOutcome
    {
        public readonly bool Ok;
        public readonly string Reason;
        public readonly StoneColor Color;
        public readonly Point Point;
        public readonly List<Point> Captured;
        public readonly int CapturedCount;

        public PlayOutcome(bool ok, string reason = null, StoneColor color = default, Point point = default, List<Point> captured = null)
        {
            Ok = ok;
            Reason = reason;
            Color = color;
            Point = point;
            Captured = captured ?? new List<Point>();
            CapturedCount = Captured.Count;
        }
    }

    /// <summary>Combat Go board: liberties, capture, no-suicide, simple ko.</summary>
    public sealed class Board
    {
        static readonly Point[] Dirs =
        {
            new Point(1, 0), new Point(-1, 0), new Point(0, 1), new Point(0, -1)
        };

        public int Size { get; }
        StoneColor?[,] grid;
        Point? koPoint;

        public Board(int size = 5)
        {
            if (size < 5 || size > 19) throw new ArgumentOutOfRangeException(nameof(size));
            Size = size;
            grid = new StoneColor?[size, size];
        }

        public StoneColor? At(Point p) => InBounds(p) ? grid[p.Y, p.X] : null;
        public Point? GetKoPoint() => koPoint;
        public bool InBounds(Point p) => p.X >= 0 && p.Y >= 0 && p.X < Size && p.Y < Size;

        public void Clear()
        {
            grid = new StoneColor?[Size, Size];
            koPoint = null;
        }

        public Board Clone()
        {
            var b = new Board(Size);
            for (var y = 0; y < Size; y++)
            for (var x = 0; x < Size; x++)
                b.grid[y, x] = grid[y, x];
            b.koPoint = koPoint;
            return b;
        }

        List<Point> Neighbors(Point p)
        {
            var list = new List<Point>(4);
            foreach (var d in Dirs)
            {
                var q = new Point(p.X + d.X, p.Y + d.Y);
                if (InBounds(q)) list.Add(q);
            }
            return list;
        }

        public List<Point> Group(Point start)
        {
            var color = At(start);
            if (color == null) return new List<Point>();
            var seen = new HashSet<Point>();
            var outList = new List<Point>();
            var stack = new Stack<Point>();
            stack.Push(start);
            while (stack.Count > 0)
            {
                var p = stack.Pop();
                if (!seen.Add(p)) continue;
                if (At(p) != color) continue;
                outList.Add(p);
                foreach (var n in Neighbors(p)) stack.Push(n);
            }
            return outList;
        }

        public List<Point> LibertiesOfGroup(List<Point> group)
        {
            var libs = new Dictionary<Point, bool>();
            foreach (var p in group)
            foreach (var n in Neighbors(p))
                if (At(n) == null) libs[n] = true;
            return new List<Point>(libs.Keys);
        }

        void RemoveGroup(List<Point> group)
        {
            foreach (var p in group) grid[p.Y, p.X] = null;
        }

        public static StoneColor Opponent(StoneColor color) =>
            color == StoneColor.Black ? StoneColor.White : StoneColor.Black;

        public PlayOutcome Play(StoneColor color, Point point)
        {
            if (!InBounds(point)) return new PlayOutcome(false, "out_of_bounds");
            if (At(point) != null) return new PlayOutcome(false, "occupied");
            if (koPoint.HasValue && koPoint.Value.Equals(point)) return new PlayOutcome(false, "ko");

            var snapshot = (StoneColor?[,])grid.Clone();
            var prevKo = koPoint;
            grid[point.Y, point.X] = color;

            var opp = Opponent(color);
            var captured = new List<Point>();
            var capturedGroups = new List<List<Point>>();
            foreach (var n in Neighbors(point))
            {
                if (At(n) != opp) continue;
                var g = Group(n);
                if (LibertiesOfGroup(g).Count == 0) capturedGroups.Add(g);
            }

            var capSet = new HashSet<Point>();
            foreach (var g in capturedGroups)
            {
                foreach (var p in g)
                {
                    if (capSet.Add(p)) captured.Add(p);
                }
                RemoveGroup(g);
            }

            var own = Group(point);
            if (LibertiesOfGroup(own).Count == 0)
            {
                grid = snapshot;
                koPoint = prevKo;
                return new PlayOutcome(false, "suicide");
            }

            koPoint = captured.Count == 1 && own.Count == 1 ? captured[0] : (Point?)null;
            return new PlayOutcome(true, null, color, point, captured);
        }

        public List<Point> EmptyPoints()
        {
            var pts = new List<Point>();
            for (var y = 0; y < Size; y++)
            for (var x = 0; x < Size; x++)
                if (grid[y, x] == null) pts.Add(new Point(x, y));
            return pts;
        }

        public List<Point> LegalMoves(StoneColor color)
        {
            var moves = new List<Point>();
            foreach (var p in EmptyPoints())
            {
                var trial = Clone();
                if (trial.Play(color, p).Ok) moves.Add(p);
            }
            return moves;
        }
    }
}
