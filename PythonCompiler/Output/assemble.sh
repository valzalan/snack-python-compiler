nasm -f macho64 Include/print.nasm &&
nasm -f macho64 Include/panic.nasm &&
nasm -f macho64 Output/program.nasm &&
gcc -c Runtime/runtime.c -o Include/runtime.o &&
gcc -c Runtime/map.c -o Include/map.o &&
gcc -c Runtime/pyList.c -o Include/pyList.o &&
gcc -ggdb -O0 -arch x86_64 -o Output/program Output/program.o Include/print.o Include/panic.o Include/runtime.o Include/map.o Include/pyList.o