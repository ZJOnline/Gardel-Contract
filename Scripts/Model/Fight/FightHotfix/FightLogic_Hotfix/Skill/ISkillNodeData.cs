using System.Collections.Generic;

public class ISkillNodeData
{
    public List<ISkillNodeData> children = new List<ISkillNodeData>();

    
    private ISkillNodeData _parent;
    public void SetParent(ISkillNodeData parent)
    {
        _parent = parent;
    }

    public ISkillNodeData GetParent()
    {
        return _parent;
    }

    public void AddChild(ISkillNodeData data)
    {
        data.SetParent(this);
        children.Add(data);
    }

    public void RemoveChild(ISkillNodeData data)
    {
        children.Remove(data);
    }

    public ISkillNodeData GetChild(int index)
    {
        return children[index];
    }

    public T GetChild<T>(int index) where T :ISkillNodeData
    {
        return GetChild(index) as T;
    }

    public void SetChild(int index, ISkillNodeData data)
    {
        data.SetParent(this);
        children[index] = data;
    }

    public int GetChildIndex(ISkillNodeData data)
    {
        return children.IndexOf(data);
    }

    public int GetChildrenCount()
    {
        return children.Count;
    }
}
