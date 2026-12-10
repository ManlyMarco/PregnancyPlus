using System;

namespace KK_PregnancyPlus
{
    //Forces meshes to be readable at runtime even if they are marked `isReadable = false`. Call Apply() before reading, Undo() after.
    //Uses KKAPI's shared Mesh.canAccess detour (only one NativeDetour can exist per method, so plugins must not bring their own).
    public class NativeDetourMesh
    {
        private IDisposable readableScope;

        internal void Apply()
        {
            if (readableScope == null) readableScope = KKAPI.Utilities.MeshUtils.ForceReadable();
        }

        internal void Undo()
        {
            readableScope?.Dispose();
            readableScope = null;
        }

        internal void Dispose() => Undo();
    }
}
