using System;
using System.Collections.Generic;
using System.Text;

namespace AllVerge.SystemPrimitives.Collections.Generic
{
    internal class LambdaEqualityComparer<T> : IEqualityComparer<T>
    {
        private readonly Func<T, T, bool> _lambdaComparer;
        private readonly Func<T, int> _lambdaHash;

        public LambdaEqualityComparer(Func<T, T, bool> lambdaComparer) :
            this(lambdaComparer, o => 0)
        {
        }

        public LambdaEqualityComparer(Func<T, T, bool> lambdaComparer, Func<T, int> lambdaHash)
        {
            if (lambdaComparer == null)
                throw new ArgumentNullException("lambdaComparer");
            if (lambdaHash == null)
                throw new ArgumentNullException("lambdaHash");

            _lambdaComparer = lambdaComparer;
            _lambdaHash = lambdaHash;
        }

        public bool Equals(T x, T y)
        {
            return _lambdaComparer(x, y);
        }

        public int GetHashCode(T obj)
        {
            return _lambdaHash(obj);
        }
    }

    public class EqualityComparer<T> : System.Collections.Generic.EqualityComparer<T>
    {
        private EqualityComparer() : base() { }

        public static IEqualityComparer<T> Create(Func<T, T, bool> lambdaComparer)
        {
            return new LambdaEqualityComparer<T>(lambdaComparer);
        }

        public static IEqualityComparer<T> Create(Func<T, T, bool> lambdaComparer, Func<T, int> lambdaHash)
        {
            return new LambdaEqualityComparer<T>(lambdaComparer, lambdaHash);
        }

        public override bool Equals(T x, T y)
        {
            throw new NotImplementedException();
        }

        public override int GetHashCode(T obj)
        {
            throw new NotImplementedException();
        }
    }
}
