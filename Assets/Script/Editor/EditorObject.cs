using System;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;


[CustomEditor(typeof(NewScriptableObjectScript), true)]
public class EditorObject : Editor
{
    public VisualTreeAsset visualTreeAsset; // Reference to the UXML file
    NewScriptableObjectScript newScriptableObjectScript;
    Button myButton;
    VisualElement root;

    private void OnEnable()
    {
        newScriptableObjectScript = (NewScriptableObjectScript)target;
    }

    public override VisualElement CreateInspectorGUI()
    {
        root = new VisualElement();
        BuildUI();
        return root;
    }
    public void BuildUI()
    {
        root.Clear();
        visualTreeAsset.CloneTree(root);
        for (int i = 0; i < newScriptableObjectScript.effect.Count; i++)
        {
            int index = i;
            Foldout foldout = new Foldout();
            foldout.text = newScriptableObjectScript.effect[i].GetType().Name;
            Button removeButton = new Button() { text = "Remove" };
            removeButton.RegisterCallback<ClickEvent>(evt => RemoveEffect(evt, index));
            foldout.Add(removeButton);
            
            root.Add(foldout);
        }
        myButton = root.Q<Button>("AddEffect");
        myButton.RegisterCallback<ClickEvent>(OnAddButtonClick);
        Button remButton = new Button() { text = "Add Effect1" };
        remButton.RegisterCallback<ClickEvent>(OnAddButtonClick1);
        root.Add(remButton);
    }

    private void OnAddButtonClick(ClickEvent evt)
    {
        newScriptableObjectScript.AddEffect();
        BuildUI();
    }
    private void OnAddButtonClick1(ClickEvent evt)
    {
        newScriptableObjectScript.AddEffect1();
        BuildUI();
    }

    private void RemoveEffect(ClickEvent evt, int i)
    {
        newScriptableObjectScript.effect.RemoveAt(i);
        BuildUI();
    }
}
