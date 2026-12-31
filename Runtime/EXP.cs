using System;

namespace SaintsField
{
    [Flags]
    // ReSharper disable once InconsistentNaming
    public enum EXP
    {
        None = 0,

        NoInitSign = 1 << 1,
        NoAutoResignToValue = 1 << 2,
        NoAutoResignToNull = 1 << 3,
        NoResignButton = 1 << 4,
        [Obsolete("Mismatch messages have been removed. Omit NoMessage.")]
        NoMessage = 1 << 5,
        [Obsolete("The SaintsField picker is always enabled. Omit NoPicker.")]
        NoPicker = 1 << 6,
        [Obsolete("The SaintsField picker replaces Unity's picker. Omit KeepOriginalPicker.")]
        KeepOriginalPicker = 1 << 7,
        ForceReOrder = 1 << 8,

        NoAutoResign = NoAutoResignToValue | NoAutoResignToNull,
        JustPicker = NoInitSign | NoAutoResign | NoResignButton,

        [Obsolete("Use NoAutoResign instead.")]
        Silent = NoAutoResign | (1 << 5),
        [Obsolete("Mismatch messages have been removed. Use NoAutoResign | NoResignButton.")]
        Message = NoAutoResign | NoResignButton,
    }

    public static class EXPExtensions
    {
        public static bool HasFlagFast(this EXP lhs, EXP rhs) => (lhs & rhs) != 0;
    }
}
