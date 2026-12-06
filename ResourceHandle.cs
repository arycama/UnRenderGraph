using System;
using System.Diagnostics;

[DebuggerDisplay("{index}")]
public readonly struct ResourceHandle : IEquatable<ResourceHandle>
{
	public readonly int index;
	public readonly bool isPersistent;
	public readonly ResourceHandleType type;
	public readonly int propertyId;

	public ResourceHandle(int index, ResourceHandleType type, int propertyId, bool isPersistent)
	{
		this.index = index;
		this.type = type;
		this.propertyId = propertyId;
		this.isPersistent = isPersistent;
	}

	public override bool Equals(object obj) => obj is ResourceHandle handle && Equals(handle);

	public readonly bool Equals(ResourceHandle other) => index == other.index && type == other.type && isPersistent == other.isPersistent;

	public override int GetHashCode() => HashCode.Combine(index, type, isPersistent);

	public static bool operator ==(ResourceHandle left, ResourceHandle right) => left.Equals(right);

	public static bool operator !=(ResourceHandle left, ResourceHandle right) => !(left == right);

	public static implicit operator int(ResourceHandle handle) => handle.index;
}
