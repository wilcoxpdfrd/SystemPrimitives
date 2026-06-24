using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;

namespace AllVerge.SystemPrimitives
{
    public class Fixed : IFixed
    {
        Fixable fixable;
        bool? @fixed;
        private Action<bool?> onSetFixed;

        private Fixed(Fixable fixable, Action<bool?> onSetFixed)
        {
            this.fixable = fixable;
            this.@fixed = fixable == Fixable.AlwaysFixed ? new bool?(true) : new bool?();
            this.onSetFixed = onSetFixed;
        }

        public Fixable ConstructorParameter => this.fixable;

        public bool IsWriteable => CanWrite(this.@fixed);

        public bool IsReadOnly => !this.IsWriteable;

        public IDisposable GetNotFixedCriticalRegion()
        {
            return new NotFixedCriticalRegion(this);
        }

        public void SetFixed(bool? @fixed)
        {
            this.@fixed = @fixed;

            onSetFixed?.Invoke(this.@fixed);
        }

        public void OnRead()
        {
            if (this.fixable == Fixable.FixOnRead && !this.@fixed.HasValue)

                this.SetFixed(true);
        }

        public void OnDeserialized(StreamingContext streamingContext)
        {
            if (this.fixable == Fixable.FixOnDeserialized && !this.@fixed.HasValue)

                this.SetFixed(true);
        }

        public void ThrowIfNotWriteable(String typeName, string propertyName)
        {
            if (!this.IsWriteable)
            {
                throw new MemberAccessException(
                    ASPR.Format(ASPR.Object_Member_IsReadOnly, new Object[] { typeName, propertyName }));
            }
        }

        private static bool CanWrite(bool? @fixed)
        {
            return !@fixed.HasValue || !@fixed.Value;
        }

        public static Fixed Create(Fixable fixable)
        {
            return new Fixed(fixable, null);
        }

        public static Fixed Create(Fixable fixable, Action<bool?> onSetFixed)
        {
            return new Fixed(fixable, onSetFixed);
        }

        public static Fixable GetFixableConstructorParameter(params IFixable[] fixables)
        {
            if (fixables.Any(f => f.Fixed.ConstructorParameter == Fixable.NeverFixed))

                return Fixable.NeverFixed;

            if (fixables.Any(f => f.Fixed.ConstructorParameter == Fixable.FixOnRead))

                return Fixable.FixOnRead;

            return Fixable.AlwaysFixed;
        }

        public static Fixable GetFixableConstructorParameter(IEnumerable items)
        {
            if (items is IList && (items as IList).IsReadOnly)

                return Fixable.AlwaysFixed;

            return Fixable.FixOnRead;
        }

        private class NotFixedCriticalRegion : IDisposable
        {
            private bool isReadonly;
            private Fixed @fixed;

            public NotFixedCriticalRegion(Fixed @fixed)
            {
                this.@fixed = @fixed;
                this.isReadonly = this.@fixed.IsReadOnly;
                this.@fixed.SetFixed(false);
            }

            #region IDisposable Support
            private bool disposedValue = false; // To detect redundant calls

            protected virtual void Dispose(bool disposing)
            {
                if (!disposedValue)
                {
                    if (disposing)
                    {
                        this.@fixed.SetFixed(this.isReadonly);
                        this.@fixed = null;
                    }

                    disposedValue = true;
                }
            }

            public void Dispose()
            {
                Dispose(true);
            }
            #endregion
        }
    }
}
