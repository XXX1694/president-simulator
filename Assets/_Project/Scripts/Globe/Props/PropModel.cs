using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace PresidentSimulator.Globe
{
    public sealed class PropModel
    {
        private const int VectorBytes = 12;
        private const int ColorBytes = 4;
        private static readonly byte[] Signature = { (byte)'P', (byte)'S', (byte)'M', (byte)'2' };

        private readonly List<PropModelPart> _parts;

        private PropModel(List<PropModelPart> parts)
        {
            _parts = parts;
        }

        public IReadOnlyList<PropModelPart> Parts => _parts;
        public PropModelPart Body => _parts[0];

        public PropModelPart Find(string name)
        {
            foreach (var part in _parts)
            {
                if (part.Name == name)
                    return part;
            }

            return null;
        }

        public static PropModel Read(TextAsset asset) => asset != null ? Read(asset.bytes) : null;

        public static PropModel Read(byte[] data)
        {
            if (!Signed(data))
                throw new FormatException("Not a prop model");

            var offset = Signature.Length;
            var count = ReadInt(data, ref offset);
            var variants = ReadInt(data, ref offset);
            if (count <= 0 || variants <= 0)
                throw new FormatException("Empty prop model");

            var parts = new List<PropModelPart>(count);
            for (var i = 0; i < count; i++)
                parts.Add(ReadPart(data, ref offset, variants));
            return new PropModel(parts);
        }

        private static bool Signed(byte[] data)
        {
            if (data == null || data.Length < Signature.Length)
                return false;

            for (var i = 0; i < Signature.Length; i++)
            {
                if (data[i] != Signature[i])
                    return false;
            }

            return true;
        }

        private static PropModelPart ReadPart(byte[] data, ref int offset, int variants)
        {
            var nameLength = ReadInt(data, ref offset);
            var name = Encoding.UTF8.GetString(data, offset, nameLength);
            offset += nameLength;
            var pivot = ReadVectors(data, ref offset, 1)[0];
            var vertices = ReadInt(data, ref offset);
            var positions = ReadVectors(data, ref offset, vertices);
            var normals = ReadVectors(data, ref offset, vertices);
            var colors = new Color32[variants][];
            for (var variant = 0; variant < variants; variant++)
                colors[variant] = ReadColors(data, ref offset, vertices);

            var indexCount = ReadInt(data, ref offset);
            var indices = new int[indexCount];
            Buffer.BlockCopy(data, offset, indices, 0, indexCount * sizeof(int));
            offset += indexCount * sizeof(int);
            return new PropModelPart(name, pivot, positions, normals, colors, indices);
        }

        private static int ReadInt(byte[] data, ref int offset)
        {
            var value = BitConverter.ToInt32(data, offset);
            offset += sizeof(int);
            return value;
        }

        private static Vector3[] ReadVectors(byte[] data, ref int offset, int count)
        {
            var floats = new float[count * 3];
            Buffer.BlockCopy(data, offset, floats, 0, count * VectorBytes);
            offset += count * VectorBytes;
            var vectors = new Vector3[count];
            for (var i = 0; i < count; i++)
                vectors[i] = new Vector3(floats[i * 3], floats[i * 3 + 1], floats[i * 3 + 2]);
            return vectors;
        }

        private static Color32[] ReadColors(byte[] data, ref int offset, int count)
        {
            var colors = new Color32[count];
            for (var i = 0; i < count; i++)
            {
                var at = offset + i * ColorBytes;
                colors[i] = new Color32(data[at], data[at + 1], data[at + 2], data[at + 3]);
            }

            offset += count * ColorBytes;
            return colors;
        }
    }
}
