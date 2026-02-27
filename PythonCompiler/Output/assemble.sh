nasm -f macho64 Include/print.nasm &&
nasm -f macho64 Output/program.nasm &&
gcc -c Runtime/runtime.c -o Include/runtime.o &&
gcc -c Runtime/map.c -o Include/map.o &&
gcc -c Runtime/linked_list.c -o Include/linked_list.o &&
g++ -c Runtime/cpp_test.cpp -o Include/cpp_test.o &&
gcc -ggdb -O0 -arch x86_64 -o Output/program Output/program.o Include/print.o Include/runtime.o Include/map.o Include/linked_list.o Include/cpp_test.o