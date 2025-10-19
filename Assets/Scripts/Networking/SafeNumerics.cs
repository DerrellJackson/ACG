using Fusion;

[System.Serializable]
public struct SafeByte : INetworkStruct
{
    public byte Value;

    public static SafeByte operator ++(SafeByte self)
    {
        if (self.Value < byte.MaxValue) self.Value++;
        return self;
    }

    public static SafeByte operator --(SafeByte self)
    {
        if (byte.MinValue < self.Value) self.Value--;
        return self;
    }

    public static SafeByte operator +(SafeByte self, byte v)
    {
        if (byte.MaxValue - self.Value < v) self.Value += v;
        else self.Value = byte.MaxValue;
        return self;
    }

    public static SafeByte operator -(SafeByte self, byte v)
    {
        if (self.Value - byte.MinValue < v) self.Value -= v;
        else self.Value = byte.MinValue;
        return self;
    }

    public static implicit operator SafeByte(byte v) => new() { Value = v };
    public static implicit operator byte(SafeByte v) => v.Value;
}

[System.Serializable]
public struct SafeSByte : INetworkStruct
{
    public sbyte Value;

    public static SafeSByte operator ++(SafeSByte self)
    {
        if (self.Value < sbyte.MaxValue) self.Value++;
        return self;
    }

    public static SafeSByte operator --(SafeSByte self)
    {
        if (sbyte.MinValue < self.Value) self.Value--;
        return self;
    }

    public static SafeSByte operator +(SafeSByte self, sbyte v)
    {
        if (sbyte.MaxValue - self.Value < v) self.Value += v;
        else self.Value = sbyte.MaxValue;
        return self;
    }

    public static SafeSByte operator -(SafeSByte self, sbyte v)
    {
        if (self.Value - sbyte.MinValue < v) self.Value -= v;
        else self.Value = sbyte.MinValue;
        return self;
    }

    public static implicit operator SafeSByte(sbyte v) => new() { Value = v };
    public static implicit operator sbyte(SafeSByte v) => v.Value;
}

[System.Serializable]
public struct SafeUShort : INetworkStruct
{
    public ushort Value;

    public static SafeUShort operator ++(SafeUShort self)
    {
        if (self.Value < ushort.MaxValue) self.Value++;
        return self;
    }

    public static SafeUShort operator --(SafeUShort self)
    {
        if (ushort.MinValue < self.Value) self.Value--;
        return self;
    }

    public static SafeUShort operator +(SafeUShort self, ushort v)
    {
        if (ushort.MaxValue - self.Value < v) self.Value += v;
        else self.Value = ushort.MaxValue;
        return self;
    }

    public static SafeUShort operator -(SafeUShort self, ushort v)
    {
        if (self.Value - ushort.MinValue < v) self.Value -= v;
        else self.Value = ushort.MinValue;
        return self;
    }

    public static implicit operator SafeUShort(ushort v) => new() { Value = v };
    public static implicit operator ushort(SafeUShort v) => v.Value;
}