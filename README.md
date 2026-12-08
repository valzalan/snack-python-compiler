## Summary

TBD is an ahead-of-time compiler for python, targeting x86-64. It uses a custom backend and IR and lowers to nasm assembly.
After assembling with nasm, it links the program with a runtime written in C with gcc into a standalone native executable.
It uses no external runtime dependency. There are no optimization passes at the moment and everything goes through the most naive path possible.
There is also no GC yet, and no standard library.

## Status
The supported language features are still growing, but it's already usable for small scripts without standard lib imports.
Some major areas that are still missing are: exceptions, try-catch, async, lambdas, pattern matching, formatted strings (tstrings, fstrings).
Modules and import support is also relatively new, only the simplest happy path is working for user defined modules.
Arbitrarily large integers are also not supported yet.
You can find a detailed list of supported and unsupported features here: [SUPPORTED_FEATURES.md](SUPPORTED_FEATURES.md)

## Goals
The primary goal of this project is aimed at solving the distribution problem of python by generating proper, standalone binaries from python code.
This means that TBD aims to be a drop-in replacement for cpython.
The secondary goal is of course improving performance. Although, currently it is slower than cpython, I think there could be gains to get
with optimization passes at the ast level later. This won't be a focus until we get to feature parity.

## Installing & prerequisites:
You can find a downloadable binary in the releases page: TODO ADD LINK  
You will need to have NASM and GCC installed.  
NASM: https://www.nasm.us/pub/nasm/releasebuilds/  
GCC: https://gcc.gnu.org/install/binaries.html

## Usage
  The cli is very minimal. There's no explicit option flags as of yet, just one input path and a second optional output name: 
- "PythonCompiler <input-path> [output-name]" will produce a binary inside a directory called "Build" that the compiler creates in the same folder where the input file is. It will have the same name as the input file (eg.: program.py -> program.exe), unless "output-name" is given. If it is given, it will be "<output-name>.exe"

## Roadmap
- Finish type tag to type object migration
- Dunder support
- Proper import machinery
- Exceptions
- String formatting
- Arbitrarily large integers
- Important standard library modules
- Pattern matching
- Lambdas
- GC
- Async

## How is this different
I think most of the countless other compiler projects for python got stuck
because they chased the performance side too much. Given how dynamic python is, they all ended up supporting either
only a subset of python or became a separate language because of it. I think the distribution problem of python is 
worth the time on it's own. I do think there are plenty of opportunities
for optimizations, but (sensible) feature parity is the priority for this project.
As far as I know the only other project that is similar to this and which didn't go down the subset or different language route is Nuitka.
The difference to Nuitka is that it lowers directly to machine code,
without an intermediate c transpilation phase. Which I think actually matters a lot.

## Remaining challenges
Most of the dynamic parts of python are already working. Everything is a boxed value with 
a type pointer, monkey patching is working for classes, and globals are fully dynamic, so you can even do this:

```python
globals()["dynamic_var"] = "I am alive!"
print(dynamic_var)
```

There are a couple of challenging parts that remain to be solved though:
- dynamic code execution (eval(), exec())
  - The simpler cases where the argument can be evaluated at compile time I think is not difficult to support.
  - The other cases will need some other solution:
    - Writing a JIT and optionally linking it in the program when eval is used is an option.
    - Optionally linking in the compiler itself and compiling the argument at runtime might be another, although weird option.
- dynamic imports
  - This will probably work somewhat similar to how dynamic lib loading works in other languages (eg.: dlls). I don't think this is technically challenging, but every loadable module will have to be compiled to some kind of dll like library format beforehand.
- C extensions
  - This will be difficult because they are compiled against cpython internals.

## Supported platforms
It's being developed on macOS, Windows support is new, but working.

## Contributions
We're not planning on allowing any contributions for the moment.

## Contact
You can send a message to valzalan@gmail.com

## Licence
This project uses a source-available licence: Sustainable Use License Version 1.0
You can find the exact licence text in LICENCE.txt file in this repository and online here: https://spdx.org/licenses/SUL-1.0.html
