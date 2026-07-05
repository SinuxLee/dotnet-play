using System;
using System.Collections.Generic;
using System.Text;

namespace GridCore
{
    /// <summary>
    /// 二维网格坐标,值类型,用于棋盘类游戏中表示格子位置。
    /// 不用 Unity 的 Vector2Int 是为了让这套结构脱离引擎、可以纯逻辑层单测。
    /// </summary>
    [Serializable]
    public readonly struct GridPos : IEquatable<GridPos>
    {
        public readonly int X;
        public readonly int Y;

        public GridPos(int x, int y)
        {
            X = x;
            Y = y;
        }

        public static GridPos Zero => new GridPos(0, 0);

        public static GridPos operator +(GridPos a, GridPos b) => new GridPos(a.X + b.X, a.Y + b.Y);
        public static GridPos operator -(GridPos a, GridPos b) => new GridPos(a.X - b.X, a.Y - b.Y);
        public static bool operator ==(GridPos a, GridPos b) => a.X == b.X && a.Y == b.Y;
        public static bool operator !=(GridPos a, GridPos b) => !(a == b);

        public bool Equals(GridPos other) => X == other.X && Y == other.Y;
        public override bool Equals(object obj) => obj is GridPos other && Equals(other);
        public override int GetHashCode() => (X, Y).GetHashCode();
        public override string ToString() => $"({X}, {Y})";

        /// <summary>8 方向偏移,扫雷展开、八连通判定用</summary>
        public static readonly GridPos[] EightDirections =
        {
            new GridPos(-1, -1), new GridPos(0, -1), new GridPos(1, -1),
            new GridPos(-1,  0),                      new GridPos(1,  0),
            new GridPos(-1,  1), new GridPos(0,  1),  new GridPos(1,  1),
        };

        /// <summary>4 方向偏移,俄罗斯方块碰撞检测、四连通消除用</summary>
        public static readonly GridPos[] FourDirections =
        {
                                  new GridPos(-1, 0),
            new GridPos(0, -1),                      new GridPos(0, 1),
                                  new GridPos(1, 0),
        };
    }

    /// <summary>
    /// 通用二维数组容器。
    /// 注意:这是 struct,但内部持有的 T[] 是引用类型,Array2D 实例互相赋值时
    /// 底层数组是共享的(浅拷贝)。需要独立棋盘快照(悔棋 / AI 模拟分支)时用 Clone()。
    /// </summary>
    public readonly struct Array2D<T> : IEquatable<Array2D<T>>
    {
        private readonly T[] _data;
        public readonly int Width;
        public readonly int Height;

        public Array2D(int width, int height)
        {
            if (width <= 0 || height <= 0)
                throw new ArgumentOutOfRangeException(nameof(width), "宽高必须大于 0");

            Width = width;
            Height = height;
            _data = new T[width * height];
        }

        public Array2D(int width, int height, T defaultValue) : this(width, height)
        {
            for (var i = 0; i < _data.Length; i++)
                _data[i] = defaultValue;
        }

        public override string? ToString()
        {
            var sb = new StringBuilder();
            for (var i = 0; i < Height; i++)
            {
                for (var j = 0; j < Width; j++)
                    sb.AppendFormat($"{_data[i * Width + j]}\t");

                sb.AppendLine();
            }

            return sb.ToString();
        }

        public T this[int x, int y]
        {
            get { CheckBounds(x, y); return _data[y * Width + x]; }
            set { CheckBounds(x, y); _data[y * Width + x] = value; }
        }

        public T this[GridPos pos]
        {
            get => this[pos.X, pos.Y];
            set => this[pos.X, pos.Y] = value;
        }

        public bool InBounds(int x, int y) => x >= 0 && x < Width && y >= 0 && y < Height;
        public bool InBounds(GridPos pos) => InBounds(pos.X, pos.Y);

        /// <summary>越界返回 fallback,而不是抛异常。俄罗斯方块判断边界碰撞时很方便。</summary>
        public T GetOrDefault(int x, int y, T fallback = default)
            => InBounds(x, y) ? _data[y * Width + x] : fallback;

        public T GetOrDefault(GridPos pos, T fallback = default)
            => GetOrDefault(pos.X, pos.Y, fallback);

        public void Fill(T value)
        {
            for (var i = 0; i < _data.Length; i++)
                _data[i] = value;
        }

        /// <summary>深拷贝出一份完全独立的棋盘,用于悔棋栈 / AI 搜索分支等场景</summary>
        public Array2D<T> Clone()
        {
            var copy = new Array2D<T>(Width, Height);
            Array.Copy(_data, copy._data, _data.Length);
            return copy;
        }

        public IEnumerable<GridPos> AllPositions()
        {
            for (var y = 0; y < Height; y++)
                for (var x = 0; x < Width; x++)
                    yield return new GridPos(x, y);
        }

        public IEnumerable<GridPos> GetNeighbors(GridPos pos, bool eightDirections = false)
        {
            var dirs = eightDirections ? GridPos.EightDirections : GridPos.FourDirections;
            foreach (var d in dirs)
            {
                var n = pos + d;
                if (InBounds(n))
                    yield return n;
            }
        }

        public bool Equals(Array2D<T> other) => ReferenceEquals(_data, other._data);
        public override bool Equals(object obj) => obj is Array2D<T> other && Equals(other);
        public override int GetHashCode() => _data?.GetHashCode() ?? 0;

        private void CheckBounds(int x, int y)
        {
            if (!InBounds(x, y))
                throw new IndexOutOfRangeException($"坐标 ({x},{y}) 超出范围 (宽 {Width} 高 {Height})");
        }

        public static bool operator ==(Array2D<T> left, Array2D<T> right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(Array2D<T> left, Array2D<T> right)
        {
            return !(left == right);
        }
    }

    /// <summary>常用网格算法,作为扩展方法挂在 Array2D 上,保持 Array2D 本体精简</summary>
    public static class Array2DExtensions
    {
        /// <summary>
        /// 通用 Flood Fill(BFS)。扫雷展开空白区域、消除类游戏找同色连通块都用得上。
        /// matchPredicate 决定某个格子是否"属于这片连通区域"。
        /// </summary>
        public static List<GridPos> FloodFill<T>(
            this Array2D<T> grid,
            GridPos start,
            Func<T, bool> matchPredicate,
            bool eightDirections = false)
        {
            var result = new List<GridPos>();
            if (!grid.InBounds(start) || !matchPredicate(grid[start]))
                return result;

            var visited = new HashSet<GridPos>();
            var queue = new Queue<GridPos>();
            queue.Enqueue(start);
            visited.Add(start);

            while (queue.Count > 0)
            {
                var current = queue.Dequeue();
                result.Add(current);

                foreach (var n in grid.GetNeighbors(current, eightDirections))
                {
                    if (visited.Contains(n)) continue;
                    if (!matchPredicate(grid[n])) continue;

                    visited.Add(n);
                    queue.Enqueue(n);
                }
            }

            return result;
        }
    }
}