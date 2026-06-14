// using PythonCompiler.Ir;
//
// namespace PythonCompiler.Ast;
//
// //TODO: This could be used to generate our own ast from python's ast maybe. But at that point we might as well just add the parser & lexer?
// public class AstBuilder : AstVisitor
// {
//     public Ast.Module Module;
//     // public Ir.Module Module;
//     private Scope _scope;
//
//     public void BuildAst(Ast.Module module)
//     {
//         Module = module;
//         _scope = module.Scope;
//     }
//
//     public override void Visit(FunctionDef funcDef)
//     {
//         var mangledName = MangleFunctionName(funcDef.Name);
//         var func = new Function(Module, funcDef.Id, funcDef.Name, mangledName, funcDef.Body, funcDef.Args.Args, _scope);
//
//         Module.Functions.Add(func);
//         _scope.Functions[funcDef.Id] = func;
//     }
//
//     // NOTE: Name and count for mangling
//     private Dictionary<string, int> _functionNames = [];
//
//     public string MangleFunctionName(string definedName)
//     {
//         if (_functionNames.ContainsKey(definedName))
//         {
//             _functionNames[definedName]++;
//         }
//         else
//         {
//             _functionNames[definedName] = 0;
//         }
//
//         return $"{definedName}_{_functionNames[definedName]}";
//     }
//
//     public override void Visit(ClassDef classDef)
//     {
//     }
//
//     // NOTE: Name and count for mangling
//     private Dictionary<string, int> _classNames = [];
//
//     public string MangleClassName(string definedName)
//     {
//         if (_classNames.ContainsKey(definedName))
//         {
//             _classNames[definedName]++;
//         }
//         else
//         {
//             _classNames[definedName] = 0;
//         }
//
//         return $"{definedName}_{_classNames[definedName]}";
//     }
// }