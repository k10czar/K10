using System;
using System.Runtime.CompilerServices;

public static class MaskExtensionsOLD
{
	const MethodImplOptions AggrInline = MethodImplOptions.AggressiveInlining;

	[MethodImpl( AggrInline )] public static bool AsMaskContains<T>( this T data, T mask ) where T : struct, IConvertible => ( data.ToInt32( null ) & mask.ToInt32( null ) ) == mask.ToInt32( null );
	[MethodImpl( AggrInline )] public static bool AsMaskContainsID<T>(this T mask, T elementID) where T : struct, IConvertible => mask.ToInt32(null).AsMaskContains(1 << elementID.ToInt32(null));

}