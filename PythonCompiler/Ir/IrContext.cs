using PythonCompiler.Codegen.Assembly;

namespace PythonCompiler.Ir;

public class IrContext
{
    private int _generatedLocalLabelCounter;
    public string GetNewLocalLabelName()
    {
        return $".L{_generatedLocalLabelCounter++}";
    }

    public Label GetNewLocalLabel()
    {
        return new Label(GetNewLocalLabelName());
    }

    public void EnterLoop(BasicBlock loopEnd, BasicBlock nextLoop)
    {
        _prevLoopEndBlock = LoopEndBlock;
        LoopEndBlock = loopEnd;
        _prevNextLoopBlock = NextLoopBlock;
        NextLoopBlock = nextLoop;
    }

    public void LeaveLoop()
    {
        LoopEndBlock = _prevLoopEndBlock;
        NextLoopBlock = _prevNextLoopBlock;
    }

    private BasicBlock _prevLoopEndBlock;
    public BasicBlock LoopEndBlock;
    
    private BasicBlock _prevNextLoopBlock;
    public BasicBlock NextLoopBlock;
    
    public IRegister CurrentClass;
}