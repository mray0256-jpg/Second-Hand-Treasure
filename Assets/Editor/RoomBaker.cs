using UnityEngine;
using UnityEditor;


[CustomEditor(typeof(VoxelBaker))]
public class RoomBaker : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();
        VoxelBaker baker = (VoxelBaker)target;

        if (GUILayout.Button("Bake"))
        {
            RoomSO so = ScriptableObject.CreateInstance<RoomSO>();

            baker.Bake(so);

            string path = $"Assets/Scripts/Rooms/{baker.roomName}.asset";

            AssetDatabase.CreateAsset(so, path);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }
    }
}
