# System.Text.RegularExpressions.Generated

Project: PressToShape.App

## BareFileName_2 (class)

`internal sealed class BareFileName_2 : Regex`

Source: `generated/RegexGenerator.g.cs:914-1331` (generated)

Custom System.Text.RegularExpressions.Regex-derived type for the BareFileName method.

**Members**

- `internal BareFileName_2 Instance` _(generated)_ - Cached, thread-safe singleton instance.

## Quoted_0 (class)

`internal sealed class Quoted_0 : Regex`

Source: `generated/RegexGenerator.g.cs:252-609` (generated)

Custom System.Text.RegularExpressions.Regex-derived type for the Quoted method.

**Members**

- `internal Quoted_0 Instance` _(generated)_ - Cached, thread-safe singleton instance.

## SourcePath_4 (class)

`internal sealed class SourcePath_4 : Regex`

Source: `generated/RegexGenerator.g.cs:1665-2044` (generated)

Custom System.Text.RegularExpressions.Regex-derived type for the SourcePath method.

**Members**

- `internal SourcePath_4 Instance` _(generated)_ - Cached, thread-safe singleton instance.

## UnquotedPath_1 (class)

`internal sealed class UnquotedPath_1 : Regex`

Source: `generated/RegexGenerator.g.cs:612-911` (generated)

Custom System.Text.RegularExpressions.Regex-derived type for the UnquotedPath method.

**Members**

- `internal UnquotedPath_1 Instance` _(generated)_ - Cached, thread-safe singleton instance.

## UserExtension_3 (class)

`internal sealed class UserExtension_3 : Regex`

Source: `generated/RegexGenerator.g.cs:1334-1662` (generated)

Custom System.Text.RegularExpressions.Regex-derived type for the UserExtension method.

**Members**

- `internal UserExtension_3 Instance` _(generated)_ - Cached, thread-safe singleton instance.

## Utilities (class)

`internal static class Utilities`

Source: `generated/RegexGenerator.g.cs:2047-2157` (generated)

Helper methods used by generated System.Text.RegularExpressions.Regex-derived implementations.

**Members**

- `internal TimeSpan s_defaultTimeout` _(generated)_ - Default timeout value set in System.AppContext, or System.Text.RegularExpressions.Regex.InfiniteMatchTimeout if none was set.
- `internal bool s_hasTimeout` _(generated)_ - Whether System.Text.RegularExpressions.Generated.Utilities.s_defaultTimeout is non-infinite.
- `internal SearchValues<string> s_indexOfString_F044FD44C69DC4FD3C55DC7FE6B6BB335444471C2CB3CFBCAE25F652738677C8` _(generated)_ - Supports searching for the string "](images/".
- `internal TimeSpan s_defaultTimeout` _(generated)_ - Default timeout value set in System.AppContext, or System.Text.RegularExpressions.Regex.InfiniteMatchTimeout if none was set.
- `internal bool s_hasTimeout` _(generated)_ - Whether System.Text.RegularExpressions.Generated.Utilities.s_defaultTimeout is non-infinite.
- `internal int IndexOfNonAsciiOrAny_5420CC43D688294AE97678E14D80F1F39534D3648707BD948C978D28D3780A07(this ReadOnlySpan<char> span)` _(generated)_ - Finds the next index of any character that matches a character in the set [^"'-)<>\s].
- `internal void StackPop(int[] stack, ref int pos, out int arg0, out int arg1)` _(generated)_ - Pops 2 values from the backtracking stack.
- `internal void StackPush(ref int[] stack, ref int pos, int arg0, int arg1)` _(generated)_ - Pushes 2 values onto the backtracking stack.
- `internal void StackPush(ref int[] stack, ref int pos, int arg0, int arg1, int arg2)` _(generated)_ - Pushes 3 values onto the backtracking stack.
- `internal SearchValues<char> s_ascii_3E0000850300500000000000000000` _(generated)_ - Supports searching for characters in or not in "\t\n\v\f\r \"'()<>".
- `internal SearchValues<char> s_ascii_68FF03FEFFFF07FEFFFF07` _(generated)_ - Supports searching for characters in or not in "+-.0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz".
- `internal SearchValues<char> s_ascii_800000FEFFFF17FEFFFF47` _(generated)_ - Supports searching for characters in or not in "/ABCDEFGHIJKLMNOPQRSTUVWXYZ\\abcdefghijklmnopqrstuvwxyz~".
- `internal SearchValues<string> s_indexOfAnyStrings_OrdinalIgnoreCase_E1141885D8059D96C90E76A61DA697F61AAE310B3ABD667194855E3E8FD6B915` _(generated)_ - Supports searching for the specified strings.
