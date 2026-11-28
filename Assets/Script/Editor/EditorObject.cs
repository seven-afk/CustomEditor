using NUnit.Framework.Internal;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

[CustomEditor(typeof(NewScriptableObjectScript), true)]
public class EditorObject : Editor
{
    private NewScriptableObjectScript newScriptableObjectScript;
    private VisualElement root;

    private void OnEnable()
    {
        newScriptableObjectScript = (NewScriptableObjectScript)target;
        Undo.undoRedoPerformed += OnUndoRedo;
    }

    private void OnDisable()
    {
        Undo.undoRedoPerformed -= OnUndoRedo;
    }

    private void OnUndoRedo()
    {
        if (root != null)
        {
            BuildUI();
        }
    }

    public override VisualElement CreateInspectorGUI()
    {
        root = new VisualElement();
        BuildUI();
        return root;
    }

    private void BuildUI()
    {
        serializedObject.Update();
        root.Clear();

        SerializedProperty effectList = serializedObject.FindProperty("effect");

        Button addButton = new Button() { text = "Add Effect ▾" };
        addButton.clicked += () => ShowAddMenu(addButton);
        root.Add(addButton);

        for (int i = 0; i < effectList.arraySize; i++)
        {
            SerializedProperty element = effectList.GetArrayElementAtIndex(i);
            int index = i;

            PropertyField field = new PropertyField(element, newScriptableObjectScript.effect[i].GetType().Name);
            Button removeButton = new Button() { text = "Remove", name = "remove-button" };
            removeButton.RegisterCallback<ClickEvent>(evt => RemoveEffect(index));

            EventCallback<GeometryChangedEvent> onReady = null;
            onReady = evt =>
            {
                Foldout foldout = field.Q<Foldout>(); // le premier foldout = celui de l'élément
                if (foldout == null)
                {
                    return; // pas encore construit, on attend le prochain événement
                }

                if (foldout.Q<Button>("remove-button") == null)
                {
                    foldout.Add(removeButton);
                }
                field.UnregisterCallback(onReady);
            };
            field.RegisterCallback(onReady);

            root.Add(field);
        }

        root.Bind(serializedObject);

        // Reconstruit si la taille de la liste change ailleurs (autre script, inspecteur Debug...)
        // On suit seulement la taille, sinon chaque frappe dans un champ reconstruirait tout
        VisualElement tracker = new VisualElement();
        root.Add(tracker);
        tracker.TrackPropertyValue(serializedObject.FindProperty("effect.Array.size"), prop => BuildUI());
    }

    private void ShowAddMenu(Button button)
    {
        GenericMenu menu = new GenericMenu();

        foreach (System.Type type in TypeCache.GetTypesDerivedFrom<EffectBase>())
        {
            bool alreadyInList = false;
            foreach (EffectBase effect in newScriptableObjectScript.effect)
            {
                if (effect != null && effect.GetType() == type)
                {
                    alreadyInList = true;
                    break;
                }
            }
            if (type.IsAbstract || alreadyInList)
            {
                continue;
            }

            System.Type captured = type;
            menu.AddItem(new GUIContent(type.Name), false, () => AddEffectOfType(captured));
        }

        menu.DropDown(button.worldBound); // s'ouvre sous le bouton
    }

    private void AddEffectOfType(System.Type type)
    {
        serializedObject.Update();
        SerializedProperty effectList = serializedObject.FindProperty("effect");
        effectList.arraySize++;
        SerializedProperty newElement = effectList.GetArrayElementAtIndex(effectList.arraySize - 1);
        newElement.managedReferenceValue = System.Activator.CreateInstance(type);
        serializedObject.ApplyModifiedProperties();
        BuildUI();
    }

    private void RemoveEffect(int index)
    {
        serializedObject.Update();
        SerializedProperty effectList = serializedObject.FindProperty("effect");
        effectList.DeleteArrayElementAtIndex(index);
        serializedObject.ApplyModifiedProperties(); // gère l'Undo et le SetDirty tout seul
        BuildUI();
    }
}