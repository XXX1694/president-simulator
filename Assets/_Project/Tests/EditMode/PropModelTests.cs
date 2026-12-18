using System;
using System.IO;
using System.Text;
using NUnit.Framework;
using PresidentSimulator.Globe;
using UnityEngine;

namespace PresidentSimulator.Tests
{
    public sealed class PropModelTests
    {
        [Test]
        public void Read_KeepsPartsPivotsAndVariants()
        {
            var model = PropModel.Read(Sample());

            Assert.That(model.Parts.Count, Is.EqualTo(2));
            Assert.That(model.Body.Name, Is.EqualTo("body"));
            var turret = model.Find("turret");
            Assert.That(turret, Is.Not.Null);
            Assert.That(turret.Pivot, Is.EqualTo(new Vector3(0f, 0.5f, 0.1f)));
            Assert.That(model.Body.Variants, Is.EqualTo(2));
            Assert.That(model.Body.Colors(1)[0], Is.EqualTo(new Color32(0, 0, 255, 0)));
            Assert.That(model.Body.Colors(9)[0], Is.EqualTo(new Color32(0, 0, 255, 0)));
            Assert.That(model.Body.Indices.Count, Is.EqualTo(3));
            Assert.That(model.Body.Bounds.max.y, Is.EqualTo(1f).Within(1e-6f));
        }

        [Test]
        public void ToMesh_ScalesVertices()
        {
            var mesh = PropModel.Read(Sample()).Body.ToMesh("Body", 0, 0.5f);

            Assert.That(mesh.vertexCount, Is.EqualTo(3));
            Assert.That(mesh.bounds.max.y, Is.EqualTo(0.5f).Within(1e-6f));
            Assert.That(mesh.colors32[0], Is.EqualTo(new Color32(255, 0, 0, 0)));
            UnityEngine.Object.DestroyImmediate(mesh);
        }

        [Test]
        public void Read_RejectsForeignData()
        {
            Assert.Throws<FormatException>(() => PropModel.Read(Encoding.ASCII.GetBytes("glTF0000")));
            Assert.That(PropModel.Read((TextAsset)null), Is.Null);
        }

        [Test]
        public void Append_PlacesModelWithTransform()
        {
            var part = PropModel.Read(Sample()).Body;
            var builder = new MeshBuilder();

            builder.Append(part, 0, Matrix4x4.TRS(new Vector3(2f, 0f, 0f), Quaternion.identity, new Vector3(1f, 3f, 1f)));
            var mesh = builder.Build("City");

            Assert.That(mesh.vertexCount, Is.EqualTo(3));
            Assert.That(mesh.bounds.max.y, Is.EqualTo(3f).Within(1e-5f));
            Assert.That(mesh.bounds.min.x, Is.EqualTo(2f).Within(1e-5f));
            UnityEngine.Object.DestroyImmediate(mesh);
        }

        private static byte[] Sample()
        {
            using var stream = new MemoryStream();
            using var writer = new BinaryWriter(stream);
            writer.Write(Encoding.ASCII.GetBytes("PSM2"));
            writer.Write(2);
            writer.Write(2);
            Part(writer, "body", Vector3.zero);
            Part(writer, "turret", new Vector3(0f, 0.5f, 0.1f));
            writer.Flush();
            return stream.ToArray();
        }

        private static void Part(BinaryWriter writer, string name, Vector3 pivot)
        {
            var bytes = Encoding.UTF8.GetBytes(name);
            writer.Write(bytes.Length);
            writer.Write(bytes);
            Vector(writer, pivot);
            writer.Write(3);
            Vector(writer, new Vector3(0f, 0f, 0f));
            Vector(writer, new Vector3(0f, 1f, 0f));
            Vector(writer, new Vector3(1f, 0f, 0f));
            for (var i = 0; i < 3; i++)
                Vector(writer, Vector3.back);
            for (var i = 0; i < 3; i++)
                writer.Write(new byte[] { 255, 0, 0, 0 });
            for (var i = 0; i < 3; i++)
                writer.Write(new byte[] { 0, 0, 255, 0 });
            writer.Write(3);
            writer.Write(0);
            writer.Write(1);
            writer.Write(2);
        }

        private static void Vector(BinaryWriter writer, Vector3 value)
        {
            writer.Write(value.x);
            writer.Write(value.y);
            writer.Write(value.z);
        }
    }
}
