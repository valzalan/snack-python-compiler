# Language feature support

**Contents**
1. [Lexical analysis](#1-lexical-analysis)
2. [Types](#2-types)
3. [Object model](#3-object-model)
4. [Expressions](#4-expressions)
5. [Statements](#5-statements)
6. [Builtin functions](#6-builtin-functions)
7. [Builtin type methods](#7-builtin-type-methods)


## 1. Lexical analysis

| Feature                            | Status | Notes                                    |
|------------------------------------| - |------------------------------------------|
| Integer literals (decimal, `0b`, `0o`, `0x`) | ✅ | Signed 64 bit max                        |
| Underscores in numeric literals (`1_000`) | ✅ |                                          |
| Float literals                     | ✅ |                                          |
| Imaginary literals (`1j`)          | ⬜ | `complex` type unsupported               |
| String literals (single/double quoted) | ✅ | Unicode supported                        |
| Triple-quoted strings              | ✅ |                                          |
| Implicit string literal joining    | ✅ |                                          |
| Raw strings (`r"…"`)               | ⬜ |                                          |
| Byte-string literals (`b"…"`)      | ⬜ | `bytes` type unsupported                 |
| Formatted string literals          | ⬜ |                                          |
| Escape sequences                   | ⬜ |                                          |
| Implicit line joining inside brackets | ✅ |                                          |
| Explicit line joining (`\`)        | 🟡 | String literals are not concatenated yet |
| Comments                           | ✅ |                                          |

## 2. Types

| Type         | Status | Notes                                                      |
|--------------| -- |------------------------------------------------------------|
| `int`        | ✅ | Signed 64-bit only                                         |
| `float`      | ✅ |                                                            |
| `complex`    | ⬜ |                                                            |
| `bool`       | ✅ |                                                            |
| `str`        | ✅ | UTF-8 unicode<br/>Formatting, escaping not supported (`f""`, `t""`, `%`) |
| `list`       | ✅ | No capacity tracking, reallocates on every append          |
| `tuple`      | ✅ |                                                            |
| `range`      | ✅ |                                                            |
| `dict`       | ✅ |                                                            |
| `set`        | ✅ | Binary operator implementations are missing                |
| `frozenset`  | ⬜ |                                                            |
| `bytes`      | ⬜ |                                                            |
| `bytearray`  | ⬜ |                                                            |
| `memoryview` | ⬜ |                                                            |

## 3. Object model

Work is in progress on dunder methods. Once that is complete,
this section will be used to track the individual implementation of them.

## 4. Expressions

| Expression                                                      | Status | Notes                                                                                         |
|-----------------------------------------------------------------| - |-----------------------------------------------------------------------------------------------|
| Unary `-` `+` `~` `not`                                         | ✅ |                                                                                               |
| Binary `+` `-` `*` `/` `//` `%` `**` `<<` `>>` `&` `^` `\|` `@` | 🟡 | `@` matrix multiply not supported                                                             |
| Comparisons `<` `<=` `==` `!=` `>=` `>`                         | ✅ | TODO CHECK + REWORD: compound types are not really supported yet (list, set, dict, tuple etc) |
| Chained comparisons (`a < b < c`)                               | ⬜ |                                                                                               |
| Boolean `and` / `or`                                            | ✅ |                                                                                               |
| Identity `is` / `is not`                                        | ✅ | Small numbers are not interned, so `1 is 1` is `False`                                        |
| Membership `in` / `not in`                                      | 🟡 | `range` implementation missing                                                                |
| Assignment expression `:=`                                      | ⬜ |                                                                                               |
| Conditional expression `x if c else y`                          | ⬜ |                                                                                               |
| `lambda`                                                        | ⬜ |                                                                                               |
| Unpacking `a, b = x`                                            | 🟡 | Starred element `a, b*, c = x` not supported                                                  |
| Call `f(a, b=1, *args, **kwargs)`                               | ✅ |                                                                                               |
| Attribute access `obj.attr`                                     | ✅ |                                                                                               |
| Subscription `obj[k]`                                           | ✅ | Tuple subscript `x[a, b]` not supported                                                       |
| Slicing `obj[a:b:c]`                                            | ✅ |                                                                                               |
| Comprehensions (list, dict, set)                                | ✅ |                                                                                               |
| Generator expression                                            | ⬜ |                                                                                               |
| `await`                                                         | ⬜ |                                                                                               |
| `yield` / `yield from`                                          | ⬜ |                                                                                               |

## 5. Statements

| Statement                                                                             | Status | Notes                                     |
|---------------------------------------------------------------------------------------| --- |-------------------------------------------|
| Assignment `=`                                                                        | ✅ |                                           |
| Starred assignment `a, *b = …`                                                        | ⬜ |                                           |
| Slice assignment `a[i:j] = …`                                                         | ⬜ |                                           |
| Augmented assignment `+=` `-=` `*=` `/=` `%=` `**=` `&=` `\|=` `^=` `//=` `<<=` `>>=` | 🟡 | `@=` Matrix multiply not supported        |
| Annotated assignment `x: int = 1`                                                     | ⬜ | Not handled in the parser, causes a crash |
| `pass`                                                                                | ✅ |                                           |
| `del`                                                                                 | ⬜ |                                           |
| `assert`                                                                              | ⬜ |                                           |
| `return`                                                                              | ✅ |                                           |
| `raise` / `raise … from`                                                              | ⬜ |                                           |
| `break` / `continue`                                                                  | ✅ |                                           |
| `import x` / `as`                                                                     | ✅ |                                           |
| `from x import y` / `as`                                                              | ⬜ |                                           |
| `global` / `nonlocal`                                                                 | ✅ |                                           |
| `type` alias                                                                          | ⬜ |                                           |
| `if` / `elif` / `else`                                                                | ✅ |                                           |
| `while` (+ `else`)                                                                    | ✅ |                                           |
| `for` (+ `else`)                                                                      | ✅ |                                           |
| `try` / `except` / `else` / `finally`                                                 | ⬜ |                                           |
| `with`                                                                                | ⬜ |                                           |
| `match` / `case`                                                                      | ⬜ |                                           |
| `def` (defaults, `*args`, `**kwargs`, closures)                                       | ✅ |                                           |
| `class` (bases, metaclass, `__slots__`)                                               | 🟡 | No metaclass, no `__slots__`              |
| Decorators `@expr`                                                                    | ⬜ |                                           |
| `async def` / `async for` / `async with`                                              | ⬜ |                                           |


## 6. Builtin functions

- Argument checks are not complete, some could be returning wrong values silently.

Count: ✅ 24 / 🟡 7 / ⬜ 40

| Function       | Status | Notes                                                                 |
|----------------| -- |-----------------------------------------------------------------------|
| `abs`          | ✅ |                                                                       |
| `aiter`        | ⬜ |                                                                       |
| `all`          | ✅ |                                                                       |
| `anext`        | ⬜ |                                                                       |
| `any`          | ✅ |                                                                       |
| `ascii`        | ⬜ |                                                                       |
| `bin`          | ⬜ |                                                                       |
| `bool`         | ✅ |                                                                       |
| `breakpoint`   | ⬜ |                                                                       |
| `bytearray`    | ⬜ |                                                                       |
| `bytes`        | ⬜ |                                                                       |
| `callable`     | ⬜ |                                                                       |
| `chr`          | ⬜ |                                                                       |
| `classmethod`  | ⬜ |                                                                       |
| `compile`      | ⬜ |                                                                       |
| `complex`      | ⬜ |                                                                       |
| `delattr`      | ⬜ |                                                                       |
| `dict`         | ✅ |                                                                       |
| `dir`          | ⬜ |                                                                       |
| `divmod`       | ⬜ |                                                                       |
| `enumerate`    | ⬜ |                                                                       |
| `eval`         | ⬜ |                                                                       |
| `exec`         | ⬜ |                                                                       |
| `filter`       | ⬜ |                                                                       |
| `float`        | ✅ |                                                                       |
| `format`       | ⬜ |                                                                       |
| `frozenset`    | ⬜ |                                                                       |
| `getattr`      | ✅ |                                                                       |
| `globals`      | ✅ |                                                                       |
| `hasattr`      | ✅ |                                                                       |
| `hash`         | 🟡 | Tuples are not hashable yet                                           |
| `help`         | ⬜ |                                                                       |
| `hex`          | ⬜ |                                                                       |
| `id`           | ✅ |                                                                       |
| `input`        | 🟡 | Windows implementation missing                                        |
| `int`          | ✅ |                                                                       |
| `isinstance`   | ✅ |                                                                       |
| `issubclass`   | 🟡 |                                                                       |
| `iter`         | 🟡 | `sentinel` argument not supported                                     |
| `len`          | 🟡 | `range` implementation missing                                        |
| `list`         | ✅ |                                                                       |
| `locals`       | ⬜ |                                                                       |
| `map`          | ⬜ |                                                                       |
| `max`          | ⬜ |                                                                       |
| `memoryview`   | ⬜ |                                                                       |
| `min`          | ⬜ |                                                                       |
| `next`         | ✅ |                                                                       |
| `object`       | ⬜ |                                                                       |
| `oct`          | ⬜ |                                                                       |
| `open`         | ⬜ |                                                                       |
| `ord`          | ✅ |                                                                       |
| `pow`          | ✅ |                                                                       |
| `print`        | 🟡 | No `sep`/`end`/`file`/`flush` kwargs                                  |
| `property`     | ⬜ |                                                                       |
| `range`        | ✅ |                                                                       |
| `repr`         | ⬜ |                                                                       |
| `reversed`     | ⬜ |                                                                       |
| `round`        | ⬜ |                                                                       |
| `set`          | ✅ |                                                                       |
| `setattr`      | ✅ |                                                                       |
| `slice`        | ✅ |                                                                       |
| `sorted`       | ⬜ |                                                                       |
| `staticmethod` | ⬜ |                                                                       |
| `str`          | ⬜ |                                                                       |
| `sum`          | ✅ |                                                                       |
| `super`        | 🟡 | Desugared into two arg form, nested class context is not working yet. |
| `tuple`        | ✅ |                                                                       |
| `type`         | ✅ |                                                                       |
| `vars`         | ⬜ |                                                                       |
| `zip`          | ✅ |                                                                       |
| `__import__`   | ⬜ |                                                                       |


## 7. Builtin type methods

### `int`

Count: ✅ 0 / 🟡 0 / ⬜ 6

| Method                                                     | Status | Notes |
|------------------------------------------------------------| - | --- |
| `int.as_integer_ratio()`                                   | ⬜ | |
| `int.bit_count()`                                          | ⬜ | |
| `int.bit_length()`                                         | ⬜ | |
| `int.conjugate()`                                          | ⬜ | |
| `int.is_integer()`                                         | ⬜ | |
| `int.to_bytes(length=1, byteorder='big', *, signed=False)` | ⬜ | |

### `float`

Count: ✅ 0 / 🟡 0 / ⬜ 3

| Method                  | Status | Notes |
|-------------------------| --- | --- |
| `float.fromhex(string)` | ⬜ | |
| `float.hex()`           | ⬜ | |
| `float.is_integer()`    | ⬜ | |

### `dict`

Count: ✅ 3 / 🟡 1 / ⬜ 7

| Method                                | Status | Notes                                              |
|---------------------------------------| --- |----------------------------------------------------|
| `dict.clear()`                        | ✅ |                                                    |
| `dict.copy()`                         | ✅ |                                                    |
| `dict.fromkeys(iterable, value=None)` | ⬜ |                                                    |
| `dict.get(key, default=None, /)`      | ✅ |                                                    |
| `dict.items()`                        | ⬜ |                                                    |
| `dict.keys()`                         | ⬜ |                                                    |
| `dict.pop(key, default, /)`           | 🟡 | Two argument form only (explicit default required) |
| `dict.popitem()`                      | ⬜ |                                                    |
| `dict.setdefault(key, default=None)`  | ⬜ |                                                    |
| `dict.update(other)`                  | ⬜ |                                                    |
| `dict.values()`                       | ⬜ |                                                    |

### `list`

Count: ✅ 8 / 🟡 2 / ⬜ 1

| Method                               | Status | Notes                                 |
|--------------------------------------| --- |---------------------------------------|
| `list.append(value, /)`              | ✅ |                                       |
| `list.clear()`                       | ✅ |                                       |
| `list.copy()`                        | ✅ |                                       |
| `list.count(value, /)`               | ✅ |                                       |
| `list.extend(iterable, /)`           | 🟡 | Does not handle a.extend(a) correctly |
| `list.index(value[, start[, stop]])` | 🟡 | Clamping is not correct in some cases |
| `list.insert(index, value, /)`       | ✅ |                                       |
| `list.pop(index=-1, /)`              | ✅ |                                       |
| `list.remove(value, /)`              | ✅ |                                       |
| `list.reverse()`                     | ✅ |                                       |
| `list.sort(key=None, reverse=False)` | ⬜ |                                       |

### `set`

Count: ✅ 7 / 🟡 0 / ⬜ 10

| Method                                   | Status | Notes |
|------------------------------------------| --- | --- |
| `set.add(elem, /)`                       | ✅ | |
| `set.clear()`                            | ✅ | |
| `set.copy()`                             | ✅ | |
| `set.difference(*others)`                | ⬜ | |
| `set.difference_update(*others)`         | ⬜ | |
| `set.discard(elem, /)`                   | ✅ | |
| `set.intersection(*others)`              | ⬜ | |
| `set.intersection_update(*others)`       | ⬜ | |
| `set.isdisjoint(other)`                  | ⬜ | |
| `set.issubset(other)`                    | ⬜ | |
| `set.issuperset(other)`                  | ⬜ | |
| `set.pop()`                              | ✅ | |
| `set.remove(elem, /)`                    | ✅ | |
| `set.symmetric_difference(other)`        | ⬜ | |
| `set.symmetric_difference_update(other)` | ⬜ | |
| `set.union(*others)`                     | ⬜ | |
| `set.update(*others)`                    | ✅ | |

### `str`

Count: ✅ 6 / 🟡 0 / ⬜ 40

| Method                                          | Status | Notes |
|-------------------------------------------------| --- | --- |
| `str.capitalize()`                              | ⬜ | |
| `str.casefold()`                                | ⬜ | |
| `str.center(width, fillchar=' ')`               | ⬜ | |
| `str.count(sub[, start[, end]])`                | ⬜ | |
| `str.encode(encoding='utf-8', errors='strict')` | ⬜ | |
| `str.endswith(suffix[, start[, end]])`          | ⬜ | |
| `str.expandtabs(tabsize=8)`                     | ⬜ | |
| `str.find(sub[, start[, end]])`                 | ⬜ | |
| `str.format(*args, **kwargs)`                   | ⬜ | |
| `str.format_map(mapping)`                       | ⬜ | |
| `str.index(sub[, start[, end]])`                | ⬜ | |
| `str.isalnum()`                                 | ⬜ | |
| `str.isalpha()`                                 | ⬜ | |
| `str.isascii()`                                 | ⬜ | |
| `str.isdecimal()`                               | ⬜ | |
| `str.isdigit()`                                 | ⬜ | |
| `str.isidentifier()`                            | ⬜ | |
| `str.islower()`                                 | ⬜ | |
| `str.isnumeric()`                               | ⬜ | |
| `str.isprintable()`                             | ⬜ | |
| `str.isspace()`                                 | ✅ | |
| `str.istitle()`                                 | ⬜ | |
| `str.isupper()`                                 | ⬜ | |
| `str.join(iterable, /)`                         | ✅ | |
| `str.ljust(width, fillchar=' ')`                | ⬜ | |
| `str.lower()`                                   | ⬜ | |
| `str.lstrip(chars=None, /)`                     | ⬜ | |
| `str.maketrans(x[, y[, z]])`                    | ⬜ | |
| `str.partition(sep, /)`                         | ⬜ | |
| `str.removeprefix(prefix, /)`                   | ⬜ | |
| `str.removesuffix(suffix, /)`                   | ⬜ | |
| `str.replace(old, new, /, count=-1)`            | ✅ | |
| `str.rfind(sub[, start[, end]])`                | ⬜ | |
| `str.rjust(width, fillchar=' ')`                | ⬜ | |
| `str.rpartition(sep, /)`                        | ⬜ | |
| `str.rsplit(sep=None, maxsplit=-1)`             | ⬜ | |
| `str.rstrip(chars=None, /)`                     | ⬜ | |
| `str.split(sep=None, maxsplit=-1)`              | ✅ | |
| `str.splitlines(keepends=False)`                | ⬜ | |
| `str.startswith(prefix[, start[, end]])`        | ✅ | |
| `str.strip(chars=None, /)`                      | ✅ | |
| `str.swapcase()`                                | ⬜ | |
| `str.title()`                                   | ⬜ | |
| `str.translate(table, /)`                       | ⬜ | |
| `str.upper()`                                   | ⬜ | |
| `str.zfill(width, /)`                           | ⬜ | |

### `tuple`

Count: ✅ 1 / 🟡 1 / ⬜ 0

| Method                                | Status | Notes                                 |
|---------------------------------------| --- |---------------------------------------|
| `tuple.count(value, /)`               | ✅ |                                       |
| `tuple.index(value[, start[, stop]])` | 🟡 | Clamping is not correct in some cases |