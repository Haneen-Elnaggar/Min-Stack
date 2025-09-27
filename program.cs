public class MinStack {
    private Stack <int> mainStack;
    private Stack <int> minStack;

    public MinStack() {
        mainStack = new Stack <int>();
        minStack  = new Stack <int>();
    }
    
    public void Push(int val) {
        mainStack.Push(val);
        int newMin;
        if(minStack.Count == 0){
            newMin = val;
        }
        else{
           newMin=  Math.Min(val, minStack.Peek());

        }
        minStack.Push(newMin);
    }
    
    public void Pop() {
        mainStack.Pop();
        minStack.Pop();
    }
    
    public int Top() {
        return mainStack.Peek();
    }
    
    public int GetMin() {
        return minStack.Peek();
    }
}
