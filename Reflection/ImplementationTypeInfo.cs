using System;
using System.Collections.Generic;
using System.Text;

namespace AllVerge.SystemPrimitives.Reflection
{
    public interface IImplementationTypeInfo<TAbstract, out T> where T: TAbstract
    {
        Type ImplementationType { get; }
    }

    public abstract class ImplementationTypeInfo<TAbstract>
    {
        public Type AbstractType => typeof(TAbstract);

        public abstract Type ImplementationType { get; }

        public static ImplementationTypeInfo<TAbstract> GetImplementationTypeInfo<T>() 
            where T : TAbstract
        {
            return new TypeRelationInfo<TAbstract, T>();
        }

        private class TypeRelationInfo<TA, T> : 
            ImplementationTypeInfo<TA>, IImplementationTypeInfo<TA, T> where T: TA
        {

            public TypeRelationInfo() { }

            public override Type ImplementationType => typeof(T);
        }
    }
}
