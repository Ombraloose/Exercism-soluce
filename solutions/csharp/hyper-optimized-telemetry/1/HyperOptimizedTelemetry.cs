public static class TelemetryBuffer
{
    public static byte[] ToBuffer(long reading)
    {
        byte[] buffer = new byte[9];
    byte[] octets;

    if (reading > uint.MaxValue)
    {
        buffer[0] = (byte)(256 - 8);
        octets = BitConverter.GetBytes(reading);
    }
    else if (reading > int.MaxValue)
    {
        buffer[0] = 4;
        octets = BitConverter.GetBytes((uint)reading);
    }
    else if (reading > ushort.MaxValue)
    {
        buffer[0] = (byte)(256 - 4);
        octets = BitConverter.GetBytes((int)reading);
    }
    else if (reading >= 0)
    {
        buffer[0] = 2;
        octets = BitConverter.GetBytes((ushort)reading);
    }
    else if (reading >= short.MinValue)
    {
        buffer[0] = (byte)(256 - 2);
        octets = BitConverter.GetBytes((short)reading);
    }
    else if (reading >= int.MinValue)
    {
        buffer[0] = (byte)(256 - 4);
        octets = BitConverter.GetBytes((int)reading);
    }
    else
    {
        buffer[0] = (byte)(256 - 8);
        octets = BitConverter.GetBytes(reading);
    }

    octets.CopyTo(buffer, 1);
    return buffer;
    }

    public static long FromBuffer(byte[] buffer)
    {
        byte prefixe = buffer[0];
        if (prefixe == 256 - 8) {
            return BitConverter.ToInt64(buffer, 1);
        }else if (prefixe == 4) {
            return BitConverter.ToUInt32(buffer, 1);
        }else if (prefixe == 256 - 4){
            return BitConverter.ToInt32(buffer, 1);
        }else if (prefixe == 2) {
            return BitConverter.ToUInt16(buffer , 1);
        }else if (prefixe == 256 - 2) {
            return BitConverter.ToInt16(buffer, 1);
        }else if (prefixe == 256 - 4) {
            return BitConverter.ToInt32(buffer , 1);
        }else {
            return 0;
        }
    }
}
