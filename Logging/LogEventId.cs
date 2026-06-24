using System;
using System.Collections.Generic;
using System.Text;

namespace AllVerge.SystemPrimitives.Logging
{
	public struct LogEventId
	{
		public uint Id
		{
			get;
		}

		public string Name
		{
			get;
		}

		public static implicit operator LogEventId(uint i)
		{
			return new LogEventId(i);
		}

		public static implicit operator LogEventId((uint id, String name) logEventId)
		{
			return new LogEventId(logEventId.id, logEventId.name);
		}

		public static bool operator ==(LogEventId left, LogEventId right)
		{
			return left.Equals(right);
		}

		public static bool operator !=(LogEventId left, LogEventId right)
		{
			return !left.Equals(right);
		}

		public LogEventId(uint id, string name = null)
		{
			Id = id;
			Name = name;
		}

		public override string ToString()
		{
			return Name ?? Id.ToString();
		}

		public bool Equals(LogEventId other)
		{
			return Id == other.Id;
		}

		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return false;
			}
			object obj2;
			if ((obj2 = obj) is LogEventId)
			{
				LogEventId other = (LogEventId)obj2;
				return Equals(other);
			}
			return false;
		}

		public override int GetHashCode()
		{
			return Id.GetHashCode();
		}
	}
}
