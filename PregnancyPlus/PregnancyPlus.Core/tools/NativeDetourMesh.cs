using System;
using MonoMod.RuntimeDetour;
using HarmonyLib;
using UnityEngine;

namespace KK_PregnancyPlus
{
    //Forces meshes to be readable at runtime even if they are marked `isReadable = false`. Call Apply() before reading, Undo() after.
    public class NativeDetourMesh
    {
#if KKS
        //KKS: KKAPI provides a single shared Mesh.canAccess detour for all plugins (only one NativeDetour can exist per method)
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
#else
        public NativeDetour nativeDetour;


        //Create the detour when constructor called
        public NativeDetourMesh()
        {
            CreateDetour();
        }


        /// <summary>
        /// Create a method detour to allow an unreadable mesh to be readable.  Otherwise the clothing can not be read or altered 
        ///     call .Apply to activate it
        /// </summary>
        internal NativeDetour CreateDetour()
        {              
            if (nativeDetour != null) nativeDetour.Dispose();

            nativeDetour = new NativeDetour(AccessTools.Property(typeof(Mesh), "canAccess").GetMethod, AccessTools.Method(typeof(NativeDetourMesh), "canAccess"));                                     
            return nativeDetour;
        }


        //Detour override method
        public bool canAccess()
        {
            return true;
        }


        /// <summary>
        /// When active, a mesh will act as if is is readable, even when it is marked as isReadable = false by making canAccess() return true
        ///   Only use this while the mesh is being read/altered by Preg+.  Then call Undo() to set it back to normal to prevent potential plugin conflicts
        ///   No idea why this works, since unreadable meshes should not exists in CPU memory in the first place.  Does this edit on V-RAM directly?
        /// </summary>
        internal void Apply()
        {
            nativeDetour?.Apply();                                      
        }


        internal void Undo()
        {
            nativeDetour?.Undo();                                      
        }


        internal void Dispose()
        {
            nativeDetour?.Dispose();                                      
        }
#endif
    }

}
