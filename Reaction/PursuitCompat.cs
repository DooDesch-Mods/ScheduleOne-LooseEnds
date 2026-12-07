using System;
using DooDesch.Compat;
using Il2CppScheduleOne.PlayerScripts;

namespace LooseEnds.Reaction
{
    /// <summary>
    /// Pursuit level access that binds on both game versions. The EPursuitLevel enum is nested in PlayerCrimeData
    /// on 0.4.7 and a top-level type in ScheduleOne.Law on 0.4.8, so no code may name it directly: a method that
    /// does fails to JIT on the other version. Levels travel as ints; the values are identical in both enums.
    /// </summary>
    internal static class PursuitCompat
    {
        internal const int None = 0;
        internal const int Investigating = 1;

        private static readonly string[] Names = { "None", "Investigating", "Arresting", "NonLethal", "Lethal" };

        /// <summary>Current pursuit level of <paramref name="cd"/> as an int, None when it cannot be read.</summary>
        internal static int Get(PlayerCrimeData cd)
        {
            if (cd == null) return None;
            return GameCompat.Get<int>(cd, "CurrentPursuitLevel");
        }

        internal static string Name(int level) => level >= 0 && level < Names.Length ? Names[level] : level.ToString();

        internal static string NameOf(PlayerCrimeData cd) => Name(Get(cd));

        /// <summary>Calls SetPursuitLevel with the enum type the running game declares. False and a logged warning
        /// when the method cannot be found.</summary>
        internal static bool Set(PlayerCrimeData cd, int level)
        {
            if (cd == null) return false;
            var mi = GameCompat.FindMethod(cd.GetType(), new[] { "SetPursuitLevel" }, 1);
            if (mi == null)
            {
                Core.Log?.Warning("[Pursuit] SetPursuitLevel not found on PlayerCrimeData; level not set.");
                return false;
            }
            var enumType = mi.GetParameters()[0].ParameterType;
            mi.Invoke(cd, new[] { Enum.ToObject(enumType, level) });
            return true;
        }
    }
}
