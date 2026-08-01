namespace PythonCompiler.Ast;

//TODO: This is kind of unnecessary now, but keep, maybe
// public abstract class AstVisitor
// {
//     public void VisitNodes(List<Node> nodes)
//     {
//         foreach (var node in nodes)
//         {
//             VisitNode(node);
//         }
//     }
//
//     public void VisitNode(Node node)
//     {
//         switch (node)
//         {
//             case Assign assign:
//                 Visit(assign);
//                 break;
//             case AugAssign augAssign:
//                 Visit(augAssign);
//                 break;
//             case Break breakNode:
//                 Visit(breakNode);
//                 break;
//             case Call call:
//                 Visit(call);
//                 break;
//             case ClassDef classDef:
//                 Visit(classDef);
//                 break;
//             case Continue continueNode:
//                 Visit(continueNode);
//                 break;
//             case For forNode:
//                 Visit(forNode);
//                 break;
//             case FunctionDef functionDef:
//                 Visit(functionDef);
//                 break;
//             case Global global:
//                 Visit(global);
//                 break;
//             case If ifNode:
//                 Visit(ifNode);
//                 break;
//             case Nonlocal nonlocal:
//                 Visit(nonlocal);
//                 break;
//             case Return ret:
//                 Visit(ret);
//                 break;
//             case While whileNode:
//                 Visit(whileNode);
//                 break;
//             case Expr expr:
//                 Visit(expr);
//                 break;
//         }
//     }
//
//     public virtual void Visit(Assign assign) { }
//     public virtual void Visit(AugAssign augAssign) { }
//     public virtual void Visit(If ifNode) { }
//     public virtual void Visit(For forNode) { }
//     public virtual void Visit(While whileNode) { }
//     public virtual void Visit(Break breakNode) { }
//     public virtual void Visit(Continue continueNode) { }
//     public virtual void Visit(Call call) { }
//     public virtual void Visit(Return ret) { }
//     public virtual void Visit(FunctionDef funcDef) { }
//     public virtual void Visit(ClassDef classDef) { }
//     public virtual void Visit(Global global) { }
//     public virtual void Visit(Nonlocal nonlocal) { }
//     public virtual void Visit(Expr expr) { }
// }